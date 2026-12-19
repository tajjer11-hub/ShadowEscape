using UnityEditor;
using UnityEngine;

// Applies Pixel Art import settings to every PNG in Assets/Art/Generated.
public class PixelArtImporter : AssetPostprocessor
{
    public const string Folder = "Assets/Art/Generated/";

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Folder)) return;
        Apply((TextureImporter)assetImporter, assetPath);
    }

    public static void Apply(TextureImporter ti, string path)
    {
        if (ti == null) return;

        TextureImporterSettings s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.textureType = TextureImporterType.Sprite;
        s.spriteMode = (int)SpriteImportMode.Single;
        s.spritePixelsPerUnit = 16f;
        s.filterMode = FilterMode.Point;
        s.mipmapEnabled = false;
        s.alphaIsTransparency = true;
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteAlignment = (int)SpriteAlignment.Center;
        ti.SetTextureSettings(s);

        ti.textureCompression = TextureImporterCompression.Uncompressed;
        if (path.EndsWith("_9s.png")) ti.spriteBorder = new Vector4(4, 4, 4, 4);
    }
}
