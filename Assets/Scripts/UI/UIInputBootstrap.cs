using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

// Put on the EventSystem object. Makes sure UI buttons work with the new Input System.
[DefaultExecutionOrder(-100)]
public class UIInputBootstrap : MonoBehaviour
{
    private void Awake()
    {
        InputSystemUIInputModule module = GetComponent<InputSystemUIInputModule>();
        if (module == null) module = gameObject.AddComponent<InputSystemUIInputModule>();
        if (module.actionsAsset == null) module.AssignDefaultActions();
    }
}
