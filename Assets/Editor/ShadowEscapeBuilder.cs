using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu:  Shadow Escape > 1 - Build Everything
// Builds prefabs + all 5 scenes (MainMenu, Level01, Level02, Win, Lose) and the Build Settings.
public static class ShadowEscapeBuilder
{
    private const string Art = "Assets/Art/Generated/";
    private const string PrefabDir = "Assets/Prefabs/";
    private const string HeroIdle = "Assets/Art/Player/hero_idle.png";
    private const string HeroRun = "Assets/Art/Player/hero_run.png";

    private static Material lit;
    private static PhysicsMaterial2D noFriction;
    private static Material particleMat;
    private static Font font;

    private static GameObject pPlayer, pGhost, pKey, pDoor, pSpikes, pMoving, pTorch;

    // ------------------------------------------------------------------ level data
    private class LevelDef
    {
        public string scene, title, nextScene;
        public bool last;
        public bool dungeon;
        public float minX, maxX, spawnX, doorX;
        public float[][] ground, plats, spikes, ghosts, moving, keys;
    }

    private static LevelDef Level1()
    {
        return new LevelDef
        {
            scene = "Level01", title = "LEVEL 1 - THE HAUNTED HALL", nextScene = "Level02", last = false, dungeon = false,
            minX = -9f, maxX = 67f, spawnX = -5f, doorX = 63.5f,
            // x1, x2, top
            ground = new[] { new[] { -8f, 18f, 0f }, new[] { 21f, 38f, 0f }, new[] { 41f, 66f, 0f } },
            plats = new[] { new[] { 7f, 12f, 1.9f }, new[] { 23.5f, 27.5f, 2f }, new[] { 29.5f, 33.5f, 3.8f }, new[] { 44f, 48f, 1.9f }, new[] { 50f, 54f, 3.5f } },
            // x1, x2
            spikes = new[] { new[] { 13.5f, 16f }, new[] { 34f, 36.5f }, new[] { 55f, 57.5f } },
            // x1, y1, x2, y2, speed
            ghosts = new[] { new[] { 1f, 1f, 6f, 1f, 2f }, new[] { 28.5f, 1f, 33f, 1f, 2.5f }, new[] { 58.5f, 1f, 61.5f, 1f, 3f } },
            moving = new float[0][],
            keys = new[] { new[] { 9.5f, 3.1f }, new[] { 31.5f, 5f }, new[] { 52f, 4.7f } }
        };
    }

    private static LevelDef Level2()
    {
        return new LevelDef
        {
            scene = "Level02", title = "LEVEL 2 - THE SHADOW DUNGEON", nextScene = "Win", last = true, dungeon = true,
            minX = -9f, maxX = 88f, spawnX = -6f, doorX = 85.5f,
            ground = new[] { new[] { -8f, 10f, 0f }, new[] { 20f, 32f, 0f }, new[] { 35f, 47f, 0f }, new[] { 56f, 59.5f, 0f }, new[] { 63.5f, 70f, 0f }, new[] { 73f, 87f, 0f } },
            plats = new[] { new[] { 6f, 10f, 2f }, new[] { 22f, 25f, 2f }, new[] { 27f, 30f, 3.8f }, new[] { 63.5f, 68.5f, 4.4f } },
            spikes = new[] { new[] { 1.5f, 3.5f }, new[] { 37f, 39f }, new[] { 75f, 77.5f }, new[] { 80f, 82f } },
            ghosts = new[] { new[] { 26f, 0.8f, 26f, 3.2f, 2.2f }, new[] { 40.5f, 1f, 46f, 1f, 3.2f }, new[] { 64f, 1f, 69f, 1f, 3f }, new[] { 70.3f, 2f, 72.7f, 2f, 3f }, new[] { 82.5f, 3.5f, 82.5f, 1f, 3.5f } },
            // centerX, top, offsetX, offsetY, speed, wait
            moving = new[] { new[] { 13f, 0f, 4f, 0f, 2.2f, 0.3f }, new[] { 49.5f, 0f, 4f, 0f, 2.5f, 0.3f }, new[] { 61.5f, 0f, 0f, 4.4f, 1.6f, 1f } },
            keys = new[] { new[] { 8f, 3.2f }, new[] { 28.5f, 5f }, new[] { 66f, 5.6f } }
        };
    }

    // ------------------------------------------------------------------ entry points
    [MenuItem("Shadow Escape/1 - Build Everything")]
    public static void BuildAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        AssetDatabase.Refresh();
        FixTextures();
        Prepare();

        BackupOldLevel1();
        BuildPrefabs();

        BuildMainMenu();
        BuildLevel(Level1());
        BuildLevel(Level2());
        BuildEndScreen(true);
        BuildEndScreen(false);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level01.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level02.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Win.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Lose.unity", true)
        };

        PlayerSettings.productName = "Shadow Escape";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;

        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        EditorUtility.DisplayDialog("Shadow Escape", "Done! Everything is built.\nPress Play from the MainMenu scene.", "OK");
    }

    [MenuItem("Shadow Escape/2 - Build Windows Game")]
    public static void BuildGame()
    {
        BuildPlayerOptions o = new BuildPlayerOptions();
        o.scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        o.locationPathName = "Builds/ShadowEscape/ShadowEscape.exe";
        o.target = BuildTarget.StandaloneWindows64;
        o.options = BuildOptions.None;
        BuildReport report = BuildPipeline.BuildPlayer(o);
        if (report.summary.result == BuildResult.Succeeded)
        {
            EditorUtility.RevealInFinder("Builds/ShadowEscape/ShadowEscape.exe");
            Debug.Log("Build succeeded: " + report.summary.outputPath);
        }
        else Debug.LogError("Build failed: " + report.summary.result);
    }

    // ------------------------------------------------------------------ preparation
    private static void FixTextures()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/Generated" });
        foreach (string g in guids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            TextureImporter ti = AssetImporter.GetAtPath(p) as TextureImporter;
            if (ti == null) continue;
            PixelArtImporter.Apply(ti, p);
            ti.SaveAndReimport();
        }

        // Hero art: same scale as the rest of the world (16 pixels = 1 unit)
        foreach (string p in new[] { HeroIdle, HeroRun })
        {
            TextureImporter ti = AssetImporter.GetAtPath(p) as TextureImporter;
            if (ti == null) continue;
            ti.spritePixelsPerUnit = 16f;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }
    }

    private static void Prepare()
    {
        string litPath = AssetDatabase.GUIDToAssetPath("a97c105638bdf8b4a8650670310a4cd3");
        lit = string.IsNullOrEmpty(litPath) ? null : AssetDatabase.LoadAssetAtPath<Material>(litPath);

        EnsureFolder("Assets/Materials");
        string pm = "Assets/Materials/NoFriction.physicsMaterial2D";
        noFriction = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(pm);
        if (noFriction == null)
        {
            noFriction = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(noFriction, pm);
        }

        string mm = "Assets/Materials/ParticleSprite.mat";
        particleMat = AssetDatabase.LoadAssetAtPath<Material>(mm);
        if (particleMat == null)
        {
            particleMat = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(particleMat, mm);
        }

        font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/PressStart2P-Regular.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    private static void BackupOldLevel1()
    {
        string old = "Assets/Scenes/Level01_OLD_backup.unity";
        if (System.IO.File.Exists("Assets/Scenes/Level01.unity") && !System.IO.File.Exists(old))
            AssetDatabase.CopyAsset("Assets/Scenes/Level01.unity", old);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
        string name = System.IO.Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }

    // ------------------------------------------------------------------ helpers
    private static Sprite S(string name)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png");
        if (s == null) Debug.LogError("Missing sprite: " + Art + name + ".png");
        return s;
    }

    private static Sprite[] HeroFrames(string path)
    {
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(s => s.name).ToArray();
    }

    private static GameObject NewGO(string name, Transform parent = null, Vector3? pos = null)
    {
        GameObject go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        if (pos.HasValue) go.transform.localPosition = pos.Value;
        return go;
    }

    private static SpriteRenderer AddSR(GameObject go, Sprite sprite, int order, bool tiled = false, Vector2? size = null)
    {
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        if (lit != null) sr.sharedMaterial = lit;
        if (tiled)
        {
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size ?? Vector2.one;
        }
        return sr;
    }

    private static Light2D AddPointLight(GameObject go, Color c, float inner, float outer, float intensity)
    {
        Light2D l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.color = c;
        l.intensity = intensity;
        l.pointLightInnerRadius = inner;
        l.pointLightOuterRadius = outer;
        l.falloffIntensity = 0.6f;
        return l;
    }

    private static void AddGlobalLight(Color c, float intensity)
    {
        GameObject go = NewGO("Global Light 2D");
        Light2D l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Global;
        l.color = c;
        l.intensity = intensity;
    }

    private static GameObject SavePrefab(GameObject go, string name)
    {
        EnsureFolder(PrefabDir.TrimEnd('/'));
        string path = PrefabDir + name + ".prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject Inst(GameObject prefab, Transform parent, Vector3 pos)
    {
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        return go;
    }

    private static void ConfigureParticles(GameObject go, Color color, float rate, float size, Vector2 speed, Vector3 boxSize, float lifetime, float gravity, int order)
    {
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = lifetime;
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed.x, speed.y);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
        main.startColor = color;
        main.gravityModifier = gravity;
        main.maxParticles = 150;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var em = ps.emission;
        em.rateOverTime = rate;
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = boxSize;
        var col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = particleMat;
        r.sortingOrder = order;
    }

    // ------------------------------------------------------------------ prefabs
    private static void BuildPrefabs()
    {
        // Player
        {
            GameObject go = new GameObject("Player");
            go.tag = "Player";
            Sprite[] idle = HeroFrames(HeroIdle);
            AddSR(go, idle.Length > 0 ? idle[0] : null, 20);

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.7f, 1.4f);
            col.offset = new Vector2(0f, -0.05f);
            col.sharedMaterial = noFriction;

            Animator anim = go.AddComponent<Animator>();
            anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Player/HeroControl.controller");

            GameObject gc = NewGO("GroundCheck", go.transform, new Vector3(0f, -0.75f, 0f));
            PlayerMovement pm = go.AddComponent<PlayerMovement>();
            pm.groundCheck = gc.transform;
            pm.groundLayer = 1 << LayerMask.NameToLayer("Ground");
            pm.groundCheckRadius = 0.2f;
            go.AddComponent<PlayerHealth>();

            GameObject lg = NewGO("PlayerLight", go.transform, new Vector3(0f, 0.2f, 0f));
            AddPointLight(lg, new Color(1f, 0.85f, 0.6f), 0.5f, 7f, 1.1f);
            pPlayer = SavePrefab(go, "Player");
        }

        // Ghost
        {
            GameObject go = new GameObject("Ghost");
            go.tag = "Enemy";
            SpriteRenderer sr = AddSR(go, S("ghost_0"), 15);
            sr.color = new Color(1f, 1f, 1f, 0.92f);
            SpriteFrameAnimator fa = go.AddComponent<SpriteFrameAnimator>();
            fa.frames = new[] { S("ghost_0"), S("ghost_1") };
            fa.fps = 4f;
            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            CircleCollider2D cc = go.AddComponent<CircleCollider2D>();
            cc.isTrigger = true;
            cc.radius = 0.5f;
            cc.offset = new Vector2(0f, -0.05f);
            go.AddComponent<Hazard>();
            go.AddComponent<EnemyPatrol>();
            GameObject lg = NewGO("GhostLight", go.transform);
            AddPointLight(lg, new Color(0.5f, 0.9f, 1f), 0.2f, 3.2f, 0.9f);
            pGhost = SavePrefab(go, "Ghost");
        }

        // Key
        {
            GameObject go = new GameObject("Key");
            AddSR(go, S("key"), 10);
            CircleCollider2D cc = go.AddComponent<CircleCollider2D>();
            cc.isTrigger = true;
            cc.radius = 0.55f;
            go.AddComponent<KeyCollectible>();
            GameObject lg = NewGO("KeyLight", go.transform);
            AddPointLight(lg, new Color(1f, 0.85f, 0.3f), 0.2f, 3f, 1f);
            pKey = SavePrefab(go, "Key");
        }

        // Exit door
        {
            GameObject go = new GameObject("ExitDoor");
            AddSR(go, S("door_closed"), 5);
            BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(1.4f, 2.8f);
            ExitDoor d = go.AddComponent<ExitDoor>();
            d.closedSprite = S("door_closed");
            d.openSprite = S("door_open");
            GameObject fx = NewGO("OpenEffects", go.transform);
            AddPointLight(fx, new Color(1f, 0.95f, 0.7f), 0.5f, 6f, 1.4f);
            d.openEffects = fx;
            pDoor = SavePrefab(go, "ExitDoor");
        }

        // Spikes
        {
            GameObject go = new GameObject("Spikes");
            go.tag = "Hazard";
            AddSR(go, S("spikes"), 5, true, new Vector2(2f, 1f));
            BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(1.8f, 0.6f);
            bc.offset = new Vector2(0f, -0.15f);
            go.AddComponent<Hazard>();
            pSpikes = SavePrefab(go, "Spikes");
        }

        // Moving platform
        {
            GameObject go = new GameObject("MovingPlatform");
            go.layer = LayerMask.NameToLayer("Ground");
            AddSR(go, S("plat_move"), 1);
            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(3f, 0.7f);
            bc.offset = new Vector2(0f, 0.05f);
            go.AddComponent<MovingPlatform>();
            pMoving = SavePrefab(go, "MovingPlatform");
        }

        // Torch
        {
            GameObject go = new GameObject("Torch");
            AddSR(go, S("torch_0"), -45);
            SpriteFrameAnimator fa = go.AddComponent<SpriteFrameAnimator>();
            fa.frames = new[] { S("torch_0"), S("torch_1") };
            fa.fps = 8f;
            GameObject lg = NewGO("TorchLight", go.transform, new Vector3(0f, 0.6f, 0f));
            AddPointLight(lg, new Color(1f, 0.62f, 0.25f), 0.3f, 6.5f, 1.2f);
            lg.AddComponent<LightFlicker>();
            pTorch = SavePrefab(go, "Torch");
        }
    }

    // ------------------------------------------------------------------ shared scene pieces
    private static Camera MakeCamera(Color bg)
    {
        GameObject go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        Camera cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bg;
        go.transform.position = new Vector3(0f, 0f, -10f);
        go.AddComponent<AudioListener>();
        return cam;
    }

    private static void MakeWall(bool dungeon, float x1, float x2, float y1, float y2)
    {
        GameObject go = NewGO("WallBackground", null, new Vector3((x1 + x2) / 2f, (y1 + y2) / 2f, 0f));
        AddSR(go, S(dungeon ? "wall2_bg" : "wall_bg"), -100, true, new Vector2(x2 - x1, y2 - y1));
    }

    private static void MakeDust(Transform camT, Color color, float rate, Vector2 speed, float gravity)
    {
        GameObject go = NewGO("AmbientParticles", camT, new Vector3(0f, 0f, 5f));
        ConfigureParticles(go, color, rate, 0.12f, speed, new Vector3(24f, 14f, 1f), 9f, gravity, 30);
    }

    private static Text MakeText(Transform parent, string name, string str, int size, Color color, Vector2 anchor, Vector2 pos, Vector2 box, TextAnchor align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = box;
        Text t = go.AddComponent<Text>();
        t.font = font;
        t.text = str;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        Outline ol = go.AddComponent<Outline>();
        ol.effectColor = new Color(0.05f, 0.03f, 0.1f, 1f);
        ol.effectDistance = new Vector2(3f, -3f);
        return t;
    }

    private static Button MakeButton(Transform parent, string label, Vector2 anchor, Vector2 pos, Vector2 size, int fontSize = 24)
    {
        GameObject go = new GameObject("Button_" + label, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.AddComponent<Image>();
        img.sprite = S("ui_btn_9s");
        img.type = Image.Type.Sliced;
        Button b = go.AddComponent<Button>();
        b.targetGraphic = img;
        ColorBlock cb = b.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1f, 0.85f, 0.55f);
        cb.pressedColor = new Color(0.7f, 0.6f, 0.45f);
        cb.selectedColor = Color.white;
        cb.fadeDuration = 0.05f;
        b.colors = cb;

        Text t = MakeText(go.transform, "Label", label, fontSize, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, size, TextAnchor.MiddleCenter);
        RectTransform tr = t.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero; tr.pivot = new Vector2(0.5f, 0.5f);
        return b;
    }

    private static Image MakeImage(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    private static Canvas MakeCanvas()
    {
        GameObject go = new GameObject("Canvas");
        Canvas c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1280f, 720f);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<UIInputBootstrap>();
        return c;
    }

    private static void WireScene(Button b, string scene)
    {
        SceneButton sb = b.gameObject.AddComponent<SceneButton>();
        sb.sceneName = scene;
        UnityEventTools.AddPersistentListener(b.onClick, sb.LoadScene);
    }

    private static void Save(string name)
    {
        EnsureFolder("Assets/Scenes");
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/Scenes/" + name + ".unity");
    }

    private static readonly Color Gold = new Color(1f, 0.85f, 0.3f);
    private static readonly Color Lavender = new Color(0.78f, 0.7f, 1f);

    // ------------------------------------------------------------------ main menu
    private static void BuildMainMenu()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera cam = MakeCamera(new Color(0.06f, 0.05f, 0.1f));
        AddGlobalLight(new Color(0.55f, 0.5f, 0.85f), 0.6f);
        MakeWall(false, -20f, 20f, -10f, 10f);
        MakeDust(cam.transform, new Color(1f, 1f, 1f, 0.35f), 6f, new Vector2(0.1f, 0.3f), 0f);

        GameObject win = NewGO("Window", null, new Vector3(0f, 1.5f, 0f));
        AddSR(win, S("window"), -50);
        win.transform.localScale = new Vector3(2.5f, 2.5f, 1f);
        AddPointLight(NewGO("MoonLight", null, new Vector3(0f, 1.5f, 0f)), new Color(0.6f, 0.7f, 1f), 1f, 10f, 1.2f);

        Inst(pTorch, null, new Vector3(-7f, 0f, 0f));
        Inst(pTorch, null, new Vector3(7f, 0f, 0f));

        for (int i = 0; i < 3; i++)
        {
            GameObject g = Inst(pGhost, null, new Vector3(-9f + i * 3f, -3f + i * 2.4f, 0f));
            Object.DestroyImmediate(g.GetComponent<Hazard>());
            EnemyPatrol ep = g.GetComponent<EnemyPatrol>();
            ep.patrolOffset = new Vector2(18f - i * 2f, 0f);
            ep.speed = 1f + i * 0.4f;
        }

        Canvas canvas = MakeCanvas();
        Transform c = canvas.transform;
        Vector2 top = new Vector2(0.5f, 1f), mid = new Vector2(0.5f, 0.5f), bot = new Vector2(0.5f, 0f);
        MakeText(c, "Title", "SHADOW ESCAPE", 56, Lavender, top, new Vector2(0f, -70f), new Vector2(1200f, 80f), TextAnchor.UpperCenter);
        MakeText(c, "Subtitle", "ESCAPE THE HAUNTED MANSION", 18, Gold, top, new Vector2(0f, -160f), new Vector2(1000f, 30f), TextAnchor.UpperCenter);

        Button play = MakeButton(c, "PLAY", mid, new Vector2(0f, -60f), new Vector2(320f, 70f), 28);
        WireScene(play, "Level01");
        Button quit = MakeButton(c, "QUIT", mid, new Vector2(0f, -150f), new Vector2(320f, 70f), 28);
        SceneButton qb = quit.gameObject.AddComponent<SceneButton>();
        UnityEventTools.AddPersistentListener(quit.onClick, qb.QuitGame);

        MakeText(c, "Controls", "A/D OR ARROWS: MOVE    SPACE: JUMP    ESC: PAUSE", 14, new Color(0.8f, 0.8f, 0.9f), bot, new Vector2(0f, 30f), new Vector2(1200f, 24f), TextAnchor.LowerCenter);

        Save("MainMenu");
    }

    // ------------------------------------------------------------------ win / lose
    private static void BuildEndScreen(bool win)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera cam = MakeCamera(new Color(0.05f, 0.04f, 0.08f));
        AddGlobalLight(win ? new Color(0.9f, 0.85f, 0.7f) : new Color(0.55f, 0.3f, 0.4f), 0.7f);
        MakeWall(false, -20f, 20f, -10f, 10f);

        if (win)
        {
            MakeDust(cam.transform, new Color(1f, 0.85f, 0.3f, 0.8f), 14f, new Vector2(0.5f, 1.5f), 0f);
            GameObject hero = NewGO("Hero", null, new Vector3(0f, -0.6f, 0f));
            Sprite[] idle = HeroFrames(HeroIdle);
            AddSR(hero, idle.Length > 0 ? idle[0] : null, 20);
            SpriteFrameAnimator fa = hero.AddComponent<SpriteFrameAnimator>();
            fa.frames = idle;
            fa.fps = 6f;
            hero.transform.localScale = new Vector3(3f, 3f, 1f);
            AddPointLight(NewGO("HeroLight", null, new Vector3(0f, 0f, 0f)), new Color(1f, 0.9f, 0.6f), 1f, 9f, 1.2f);
            Inst(pTorch, null, new Vector3(-7f, 0f, 0f));
            Inst(pTorch, null, new Vector3(7f, 0f, 0f));
        }
        else
        {
            MakeDust(cam.transform, new Color(1f, 0.3f, 0.35f, 0.5f), 6f, new Vector2(0.3f, 0.8f), 0f);
            for (int i = 0; i < 4; i++)
            {
                GameObject g = Inst(pGhost, null, new Vector3(-9f + i * 2.5f, -2f + (i % 2) * 3.5f, 0f));
                Object.DestroyImmediate(g.GetComponent<Hazard>());
                g.transform.localScale = new Vector3(2f, 2f, 1f);
                EnemyPatrol ep = g.GetComponent<EnemyPatrol>();
                ep.patrolOffset = new Vector2(12f + i, 0f);
                ep.speed = 1.2f + i * 0.3f;
            }
        }

        Canvas canvas = MakeCanvas();
        Transform c = canvas.transform;
        Vector2 top = new Vector2(0.5f, 1f), mid = new Vector2(0.5f, 0.5f);
        if (win)
        {
            MakeText(c, "Title", "YOU ESCAPED!", 60, Gold, top, new Vector2(0f, -80f), new Vector2(1200f, 80f), TextAnchor.UpperCenter);
            MakeText(c, "Subtitle", "THE SHADOWS COULD NOT HOLD YOU", 18, Lavender, top, new Vector2(0f, -170f), new Vector2(1100f, 30f), TextAnchor.UpperCenter);
            Button again = MakeButton(c, "PLAY AGAIN", mid, new Vector2(-190f, -250f), new Vector2(340f, 70f), 22);
            WireScene(again, "Level01");
            Button menu = MakeButton(c, "MAIN MENU", mid, new Vector2(190f, -250f), new Vector2(340f, 70f), 22);
            WireScene(menu, "MainMenu");
            Save("Win");
        }
        else
        {
            MakeText(c, "Title", "YOU DIED", 60, new Color(0.95f, 0.25f, 0.3f), top, new Vector2(0f, -80f), new Vector2(1200f, 80f), TextAnchor.UpperCenter);
            MakeText(c, "Subtitle", "THE GHOSTS GOT YOU...", 18, Lavender, top, new Vector2(0f, -170f), new Vector2(1100f, 30f), TextAnchor.UpperCenter);
            Button retry = MakeButton(c, "RETRY", mid, new Vector2(-190f, -160f), new Vector2(340f, 70f), 24);
            SceneButton sb = retry.gameObject.AddComponent<SceneButton>();
            UnityEventTools.AddPersistentListener(retry.onClick, sb.RetryLastLevel);
            Button menu = MakeButton(c, "MAIN MENU", mid, new Vector2(190f, -160f), new Vector2(340f, 70f), 22);
            WireScene(menu, "MainMenu");
            Save("Lose");
        }
    }

    // ------------------------------------------------------------------ levels
    private static void BuildLevel(LevelDef L)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        int groundLayer = LayerMask.NameToLayer("Ground");

        Camera cam = MakeCamera(L.dungeon ? new Color(0.03f, 0.05f, 0.06f) : new Color(0.05f, 0.04f, 0.08f));
        CameraFollow cf = cam.gameObject.AddComponent<CameraFollow>();
        cf.minX = L.minX; cf.maxX = L.maxX; cf.minY = -3.5f; cf.maxY = 14f;

        if (L.dungeon) AddGlobalLight(new Color(0.4f, 0.55f, 0.7f), 0.42f);
        else AddGlobalLight(new Color(0.6f, 0.52f, 0.85f), 0.55f);

        MakeWall(L.dungeon, L.minX - 20f, L.maxX + 20f, -10f, 20f);
        MakeDust(cam.transform, L.dungeon ? new Color(1f, 0.55f, 0.3f, 0.7f) : new Color(1f, 1f, 1f, 0.35f), L.dungeon ? 10f : 6f,
                 new Vector2(0.1f, 0.35f), 0f);

        Transform env = NewGO("Environment").transform;
        Transform decor = NewGO("Decor").transform;
        Transform hazards = NewGO("Hazards").transform;
        Transform enemies = NewGO("Enemies").transform;
        Transform items = NewGO("Collectibles").transform;

        string top = L.dungeon ? "stone2_top" : "stone_top";
        string fill = L.dungeon ? "stone2_fill" : "stone_fill";

        // ground and platforms
        foreach (float[] g in L.ground) MakeSolid(env, g[0], g[1], g[2], 6f, top, fill, groundLayer, "Ground");
        foreach (float[] p in L.plats) MakeSolid(env, p[0], p[1], p[2], 1f, top, fill, groundLayer, "Platform");

        // pit shading between ground pieces
        for (int i = 0; i < L.ground.Length - 1; i++)
        {
            float a = L.ground[i][1], b = L.ground[i + 1][0];
            if (b - a < 0.5f) continue;
            GameObject pit = NewGO("PitShade", decor, new Vector3((a + b) / 2f, -4f, 0f));
            SpriteRenderer sr = AddSR(pit, S("px"), -40);
            sr.color = new Color(0f, 0f, 0f, 0.92f);
            pit.transform.localScale = new Vector3(b - a, 8f, 1f);
        }

        // decor
        for (float x = L.minX + 4f; x < L.maxX; x += 9f) Inst(pTorch, decor, new Vector3(x, 3.4f, 0f));
        int w = 0;
        for (float x = L.minX + 9f; x < L.maxX; x += 18f)
        {
            GameObject win = NewGO("Window", decor, new Vector3(x, 6f, 0f));
            AddSR(win, S("window"), -50);
            w++;
        }
        for (float x = L.minX + 2f; x < L.maxX; x += 11f)
        {
            GameObject ch = NewGO("Chain", decor, new Vector3(x, 8.5f + (x % 3f) * 0.3f, 0f));
            AddSR(ch, S("chain"), -48);
        }

        // hazards
        foreach (float[] s in L.spikes)
        {
            float width = s[1] - s[0];
            GameObject sp = Inst(pSpikes, hazards, new Vector3((s[0] + s[1]) / 2f, 0.5f, 0f));
            sp.GetComponent<SpriteRenderer>().size = new Vector2(width, 1f);
            sp.GetComponent<BoxCollider2D>().size = new Vector2(width - 0.2f, 0.6f);
        }

        // enemies
        foreach (float[] g in L.ghosts)
        {
            GameObject gh = Inst(pGhost, enemies, new Vector3(g[0], g[1], 0f));
            EnemyPatrol ep = gh.GetComponent<EnemyPatrol>();
            ep.patrolOffset = new Vector2(g[2] - g[0], g[3] - g[1]);
            ep.speed = g[4];
        }

        // moving platforms
        foreach (float[] m in L.moving)
        {
            GameObject mp = Inst(pMoving, env, new Vector3(m[0], m[1] - 0.4f, 0f));
            MovingPlatform mc = mp.GetComponent<MovingPlatform>();
            mc.moveOffset = new Vector2(m[2], m[3]);
            mc.speed = m[4];
            mc.waitTime = m[5];
        }

        // keys + door
        foreach (float[] k in L.keys) Inst(pKey, items, new Vector3(k[0], k[1], 0f));
        GameObject door = Inst(pDoor, items, new Vector3(L.doorX, 1.5f, 0f));
        ExitDoor ed = door.GetComponent<ExitDoor>();
        ed.nextSceneName = L.nextScene;
        ed.loadWinSceneWhenFinished = L.last;

        // player
        GameObject player = Inst(pPlayer, null, new Vector3(L.spawnX, 1f, 0f));
        player.GetComponent<PlayerHealth>().killY = -10f;
        cf.target = player.transform;

        // game manager
        GameObject gmGo = NewGO("GameManager");
        GameManager gm = gmGo.AddComponent<GameManager>();
        gm.requiredKeys = L.keys.Length;
        gm.winSceneName = "Win";
        gm.loseSceneName = "Lose";

        BuildHud(L.title);
        Save(L.scene);
    }

    private static void MakeSolid(Transform parent, float x1, float x2, float topY, float thick, string topSprite, string fillSprite, int layer, string name)
    {
        float width = x2 - x1;
        GameObject go = NewGO(name, parent, new Vector3((x1 + x2) / 2f, topY - thick / 2f, 0f));
        go.layer = layer;
        BoxCollider2D bc = go.AddComponent<BoxCollider2D>();
        bc.size = new Vector2(width, thick);

        GameObject t = NewGO("Top", go.transform, new Vector3(0f, thick / 2f - 0.5f, 0f));
        AddSR(t, S(topSprite), 0, true, new Vector2(width, 1f));
        if (thick > 1f)
        {
            GameObject f = NewGO("Fill", go.transform, new Vector3(0f, -0.5f, 0f));
            AddSR(f, S(fillSprite), -1, true, new Vector2(width, thick - 1f));
        }
    }

    private static void BuildHud(string levelTitle)
    {
        Canvas canvas = MakeCanvas();
        Transform c = canvas.transform;
        Vector2 tl = new Vector2(0f, 1f), tr = new Vector2(1f, 1f), tc = new Vector2(0.5f, 1f);

        // keys
        MakeImage(c, "KeyIcon", S("key"), tl, new Vector2(20f, -20f), new Vector2(48f, 48f));
        Text keyText = MakeText(c, "KeyCounter", "KEYS 0/3", 22, Color.white, tl, new Vector2(78f, -32f), new Vector2(300f, 30f), TextAnchor.UpperLeft);
        KeyCounterUI kc = canvas.gameObject.AddComponent<KeyCounterUI>();
        kc.counterText = keyText;

        // hearts
        Image[] hearts = new Image[3];
        for (int i = 0; i < 3; i++)
            hearts[i] = MakeImage(c, "Heart" + (i + 1), S("heart"), tl, new Vector2(20f + i * 46f, -78f), new Vector2(40f, 40f));
        HealthUI hu = canvas.gameObject.AddComponent<HealthUI>();
        hu.hearts = hearts;
        hu.fullHeart = S("heart");
        hu.emptyHeart = S("heart_empty");

        // message text
        Text msg = MakeText(c, "Message", "", 24, Gold, tc, new Vector2(0f, -120f), new Vector2(1200f, 40f), TextAnchor.UpperCenter);
        MessageUI mu = canvas.gameObject.AddComponent<MessageUI>();
        mu.text = msg;
        mu.introText = levelTitle;
        mu.introSeconds = 3f;

        // pause panel
        PauseMenu pm = canvas.gameObject.AddComponent<PauseMenu>();
        GameObject panel = new GameObject("PausePanel", typeof(RectTransform));
        panel.transform.SetParent(c, false);
        RectTransform prt = panel.GetComponent<RectTransform>();
        prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.offsetMin = Vector2.zero; prt.offsetMax = Vector2.zero;
        Image dim = panel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.65f);

        Vector2 mid = new Vector2(0.5f, 0.5f);
        MakeImage(panel.transform, "Box", S("ui_panel_9s"), mid, Vector2.zero, new Vector2(520f, 460f))
            .type = Image.Type.Sliced;
        // pivot-centered box
        RectTransform box = panel.transform.Find("Box").GetComponent<RectTransform>();
        box.anchoredPosition = Vector2.zero;
        MakeText(panel.transform, "PausedTitle", "PAUSED", 40, Lavender, mid, new Vector2(0f, 150f), new Vector2(500f, 50f), TextAnchor.MiddleCenter);
        Button resume = MakeButton(panel.transform, "RESUME", mid, new Vector2(0f, 60f), new Vector2(360f, 64f), 22);
        Button restart = MakeButton(panel.transform, "RESTART", mid, new Vector2(0f, -30f), new Vector2(360f, 64f), 22);
        Button menu = MakeButton(panel.transform, "MAIN MENU", mid, new Vector2(0f, -120f), new Vector2(360f, 64f), 22);
        UnityEventTools.AddPersistentListener(resume.onClick, pm.Resume);
        UnityEventTools.AddPersistentListener(restart.onClick, pm.Restart);
        UnityEventTools.AddPersistentListener(menu.onClick, pm.ToMainMenu);
        pm.panel = panel;
        panel.SetActive(false);

        // pause button (top right)
        Button pauseBtn = MakeButton(c, "II", tr, new Vector2(-20f, -20f), new Vector2(64f, 64f), 22);
        RectTransform prt2 = pauseBtn.GetComponent<RectTransform>();
        prt2.pivot = new Vector2(1f, 1f);
        UnityEventTools.AddPersistentListener(pauseBtn.onClick, pm.Toggle);
    }
}
