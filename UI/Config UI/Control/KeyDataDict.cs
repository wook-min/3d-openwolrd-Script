using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
public static class KeyDataDict
{
    public static Dictionary<KeyString, KeyBoardData> keyDict = new();
    public static bool isInit = false;

    public static IEnumerator Init()
    {
        var keyMap = Addressables.LoadAssetAsync<KeyDataPack>("KeyDataPack");
        yield return keyMap;

        keyDict.Clear();
        var pack = keyMap.Result;

        foreach (var data in pack.soData)
        {
            var clone = ScriptableObject.Instantiate(data);
            keyDict.Add(data.keyName, clone);
        }

        yield return null;

        isInit = true;
    }

    public static Sprite GetKey(KeyString key)
    {
        return keyDict[key].keySprite;
    }
}

public enum KeyString
{
    A,
    B,
    BACKQUOTE,
    BACKSLASH,
    BACKSPACE,
    C,
    CAPSLOCK,
    COMMA,
    D,
    DELETE,
    DOWN,
    E,
    EIGHT,
    END,
    ENTER,
    EQUALS,
    ESC,
    F,
    F1,
    F2,
    F3,
    F4,
    F5,
    F6,
    F7,
    F8,
    F9,
    F10,
    F11,
    F12,
    FIVE,
    FOUR,
    G,
    H,
    HOME,
    I,
    INSERT,
    J,
    K,
    L,
    LEFT,
    LEFTALT,
    LEFTBRACKET,
    LEFTCONTROL,
    LEFTSHIFT,
    M,
    MINUS,
    MOUSE0,
    MOUSE1,
    MOUSE2,
    N,
    NINE,
    O,
    ONE,
    P,
    PAGEDOWN,
    PAGEUP,
    PAUSE,
    PERIOD,
    PSC,
    Q,
    QUOTE,
    R,
    RIGHT,
    RIGHTALT,
    RIGHTBRACKET,
    RIGHTCONTROL,
    RIGHTSHIFT,
    S,
    SCL,
    SEMICOLON,
    SEVEN,
    SIX,
    SLASH,
    SPACE,
    T,
    TAB,
    THREE,
    TWO,
    U,
    UP,
    V,
    W,
    X,
    Y,
    Z,
    ZERO
}
