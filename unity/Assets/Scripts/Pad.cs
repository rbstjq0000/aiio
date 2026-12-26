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
    public static bool Click { get { var m = Mouse.current; return m != null && m.leftButton.wasPressedThisFrame || K(Key.Space) || Gamepad.current != null && G(Gamepad.current.buttonSouth.wasPressedThisFrame); } }
    public static bool Bag => K(Key.G) || Gamepad.current != null && G(Gamepad.current.dpad.down.wasPressedThisFrame);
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

    // 겨누고 치는 놀이. 마우스나 스틱으로 겨누고(미터), 왼쪽 단추나 A를 눌렀다 뗌
    public static Vector2 Aim(float dt)
    {
        var v = Vector2.zero; var m = Mouse.current; var g = Gamepad.current;
        if (m != null) { var d = m.delta.ReadValue(); if (d.sqrMagnitude > 1) pad = false; v += d * .00040f; }
        if (g != null) { var s = g.leftStick.ReadValue(); if (s.magnitude > .15f) { pad = true; v += s * .30f * dt; } }
        return v;
    }
    // 손가락으로 튕기거나 큐처럼 미는 것. 마우스는 민 만큼, 패드는 스틱이 움직인 만큼
    static Vector2 stick;
    public static Vector2 Stroke() { var v = Vector2.zero; var m = Mouse.current; var g = Gamepad.current; if (m != null) v += m.delta.ReadValue() * .00040f; if (g != null) { var s = g.leftStick.ReadValue(); v += (s - stick) * .075f; stick = s; } return v; }
    public static bool Undo { get { var m = Mouse.current; return m != null && m.rightButton.wasPressedThisFrame || Gamepad.current != null && G(Gamepad.current.leftShoulder.wasPressedThisFrame); } }
    public static bool Hit { get { var m = Mouse.current; return m != null && m.leftButton.isPressed || Fire; } }
    public static bool Tap => K(Key.Space) || Gamepad.current != null && G(Gamepad.current.buttonSouth.wasPressedThisFrame);
    public static bool Menu => K(Key.Tab) || Gamepad.current != null && G(Gamepad.current.startButton.wasPressedThisFrame);
    public static int Wheel { get { var m = Mouse.current; var g = Gamepad.current; float w = m == null ? 0 : m.scroll.ReadValue().y; if (w != 0) return w > 0 ? -1 : 1; if (G(g != null && g.leftShoulder.wasPressedThisFrame)) return -1; if (G(g != null && g.rightShoulder.wasPressedThisFrame)) return 1; return K(Key.Q) ? -1 : 0; } }

    // 딱지에 물 묻히기는 누르고 있는 것, 다시 접기는 한 번
    public static bool Sneak { get { var k = Keyboard.current; var g = Gamepad.current; return k != null && k.rKey.isPressed || g != null && g.buttonNorth.isPressed; } }
    public static bool Again => K(Key.Q) || Gamepad.current != null && G(Gamepad.current.buttonNorth.wasPressedThisFrame);

    // 달리기 단추. 누르고 있는 것이랑 막 누른 것
    public static bool Dash { get { var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current; return k != null && k.leftShiftKey.isPressed || m != null && m.rightButton.isPressed || g != null && g.buttonWest.isPressed; } }
    public static bool DashNow => K(Key.LeftShift) || Undo || Gamepad.current != null && G(Gamepad.current.buttonWest.wasPressedThisFrame);

    // 화면에 적을 이름. 마지막에 만진 쪽으로
    public static string Name(string key) => !pad ? key : key == "E" ? "X" : key == "Esc" ? "B" : key == "Space" ? "A" : key == "Tab" ? "START" : key == "Shift" ? "X" : key == "A D" || key == "W S" || key == "WASD" || key == "마우스" ? "스틱" : key == "왼쪽 단추" ? "A" : key == "오른쪽 단추" ? "LB" : key == "휠" ? "LB RB" : key == "R" || key == "Q" ? "Y" : key == "G" ? "↓" : key;
}
