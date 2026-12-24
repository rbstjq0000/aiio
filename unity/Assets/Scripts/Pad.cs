using UnityEngine;
using UnityEngine.InputSystem;

// 물건 만질 때 누르는 것 모음. 글쇠랑 패드를 같이 봄
public static class Pad
{
    static bool pad;
    static bool K(params Key[] ks) { var k = Keyboard.current; if (k == null) return false; foreach (var q in ks) if (k[q].wasPressedThisFrame) { pad = false; return true; } return false; }
    static bool G(bool b) { if (b) pad = true; return b; }

    public static bool Use => K(Key.E) || Gamepad.current != null && G(Gamepad.current.buttonWest.wasPressedThisFrame);
    public static bool Back => K(Key.Escape) || Gamepad.current != null && G(Gamepad.current.buttonEast.wasPressedThisFrame);
    public static bool Fire { get { var k = Keyboard.current; var g = Gamepad.current; return k != null && k.spaceKey.isPressed || g != null && g.buttonSouth.isPressed; } }

    public static Vector2 Move
    {
        get
        {
            var m = Vector2.zero; var k = Keyboard.current; var g = Gamepad.current;
            if (k != null) { if (k.dKey.isPressed || k.rightArrowKey.isPressed) m.x++; if (k.aKey.isPressed || k.leftArrowKey.isPressed) m.x--; if (k.wKey.isPressed || k.upArrowKey.isPressed) m.y++; if (k.sKey.isPressed || k.downArrowKey.isPressed) m.y--; if (m != Vector2.zero) pad = false; }
            if (g != null) { var s = g.leftStick.ReadValue() + g.dpad.ReadValue(); if (s.magnitude > .3f) { m += s; pad = true; } }
            return Vector2.ClampMagnitude(m, 1);
        }
    }

    // 화면에 적을 이름. 마지막에 만진 쪽으로
    public static string Name(string key) => !pad ? key : key == "E" ? "X" : key == "Esc" ? "B" : key == "Space" ? "A" : key == "A D" ? "스틱" : key;
}
