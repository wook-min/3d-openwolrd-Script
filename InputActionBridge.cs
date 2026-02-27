using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// KeyBoardManager의 키 바인딩과 InputSystem의 액션맵 바인딩을 연결하는 컴포넌트
/// </summary>
public class InputActionBridge : MonoBehaviour
{
    [SerializeField] PlayerComponent hub;

    private static readonly Dictionary<KeyCode, string> keyPathMap = new()
{
    { KeyCode.LeftShift, "<Keyboard>/leftShift" },
    { KeyCode.RightShift, "<Keyboard>/rightShift" },
    { KeyCode.LeftControl, "<Keyboard>/leftCtrl" },
    { KeyCode.RightControl, "<Keyboard>/rightCtrl" },
    { KeyCode.LeftAlt, "<Keyboard>/leftAlt" },
    { KeyCode.RightAlt, "<Keyboard>/rightAlt" },
    { KeyCode.Space, "<Keyboard>/space" },
    { KeyCode.Tab, "<Keyboard>/tab" },
    { KeyCode.Escape, "<Keyboard>/escape" },
    { KeyCode.Return, "<Keyboard>/enter" },
    { KeyCode.Backspace, "<Keyboard>/backspace" },

    { KeyCode.Mouse0, "<Mouse>/leftButton" },
    { KeyCode.Mouse1, "<Mouse>/rightButton" },
    { KeyCode.Mouse2, "<Mouse>/middleButton" },
    { KeyCode.Mouse3, "<Mouse>/forwardButton" },
    { KeyCode.Mouse4, "<Mouse>/backButton" },
};

    private void Awake()
    {
        if (!NullCheck.TryGetInParent(gameObject, out hub)) return;
    }

    private void OnEnable()
    {
        KeyboardManager.Instance.OnTempKeyChanged += OnKeyChanged;
    }

    private void OnDisable()
    {
        KeyboardManager.Instance.OnTempKeyChanged -= OnKeyChanged;
    }

    private void OnKeyChanged(string id, KeyCode code, bool duplicate)
    {
        if (duplicate) return;

        string path = ConvertToPath(code);

        if (id == KeyboardManager.Up)
            OverrideMoveBinding("Up", path);
        else if (id == KeyboardManager.Down)
            OverrideMoveBinding("Down", path);
        else if (id == KeyboardManager.Left)
            OverrideMoveBinding("Left", path);
        else if (id == KeyboardManager.Right)
            OverrideMoveBinding("Right", path);
        else
        {
            InputAction action = hub.Controls.FindAction(id);
            if (action != null)
                action.ApplyBindingOverride(path);
        }

        Debug.Log($"Apply {id} to {path}");
    }

    private string ConvertToPath(KeyCode code)
    {
        if (keyPathMap.TryGetValue(code, out var path))
            return path;

        return $"<Keyboard>/{code.ToString().ToLower()}";
    }

    private void OverrideMoveBinding(string partName, string path)
    {
        var move = hub.Controls.FindAction("Move");

        for (int i = 0; i < move.bindings.Count; i++)
        {
            if (move.bindings[i].isPartOfComposite &&
                move.bindings[i].name == partName)
            {
                move.ApplyBindingOverride(i, path);
                break;
            }
        }
    }
}
