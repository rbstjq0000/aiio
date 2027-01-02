using UnityEngine;
using UnityEngine.InputSystem;

// 물건 만질 때 누르는 것 모음. 글쇠랑 패드를 같이 봄
public static class Pad
{
    static bool pad;
    // 멈춤 창이 떠 있으면 아무것도 안 눌린 것처럼. look은 둘러보는 속도, hand는 손 속도(멈춤 창에서 맞춤)
    public static bool mute, flip; public static float look = 1, hand = 1; static Mouse M => Ms; static Keyboard B => Kb; static Gamepad P => Gm;
    // 글쇠를 직접 봐야 할 때도 Keyboard.current 말고 이걸로. 멈춤 창이 떠 있으면 비어 있음
    public static Mouse Ms => mute ? null : Mouse.current; public static Keyboard Kb => mute ? null : Keyboard.current; public static Gamepad Gm => mute ? null : Gamepad.current;
    // 누가 지금 마우스로 손을 움직이는 중인지, 누가 Esc를 기다리는 중인지. 물어볼 때마다 적어 둠
    static int used = -9, asked = -9; public static bool Busy { get { if (jab) { var m = M; if (m != null && m.leftButton.isPressed) jabT = Real.Now + .1f; else if (Real.Now > jabT) jab = false; } return jab || Time.frameCount - used < 2; } }
    static bool jab; static float jabT;      // 단추를 누른 채 손짓을 했으면 뗄 때까지(조금 더) 손 것. 던지고 남은 움직임에 시점이 확 돌아가던 것
    public static bool Asked => Time.frameCount - asked < 2;
    // 손을 쓰는 중에 잠깐 둘러보기. 그동안 손은 멈춤
    public static bool Peek { get { var m = M; var k = B; return m != null && m.middleButton.isPressed || k != null && k.leftAltKey.isPressed; } }
    // 마우스가 주는 값은 윈도우 포인터 속도를 안 거친 날것이라, 사람마다 바탕화면에서 쓰던 빠르기랑 다르게 느껴짐. 그래서 윈도우 설정을 읽어서 곱함. 손은 그 화살표의 8할
    static float win = -1; static float Win { get { if (win < 0) { win = 1; if (Boot.Test) win = 1.25f; else try { int v = 10; if (SystemParametersInfo(0x70, 0, ref v, 0)) win = v <= 2 ? v / 32f : v <= 10 ? (v - 2) / 8f : 1 + (v - 10) / 4f; } catch { } } return win; } }
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SystemParametersInfo(uint a, uint b, ref int c, uint d);
    static Vector2 Slide() { used = Time.frameCount; var m = M; if (m != null && m.leftButton.isPressed) { jab = true; jabT = Real.Now + .1f; } return m == null || Peek ? Vector2.zero : m.delta.ReadValue() * (.00040f * .8f * Win * hand) + Nolram; }
    // 깜짝 놀라서 손이 튐. 구경꾼이 손뼉으로 놀래켰을 때(DongJang.cs)
    static float nollaE, nollaS; static int nollaN; public static void Nolla(float sec) { nollaS = sec; nollaE = Real.Now + sec; nollaN = Random.Range(0, 1000); } static Vector2 Nolram { get { float u = (nollaE - Real.Now) / Mathf.Max(.01f, nollaS); if (u <= 0) return Vector2.zero; float t = Real.Now * 34 + nollaN; return new Vector2(Mathf.Sin(t), Mathf.Cos(t * 1.3f)) * (1.7f * u * Mathf.Min(.05f, Real.Dt)); } }
    // 둘러본 만큼(도). x는 오른쪽, y는 아래
    public static Vector2 Look(float dt) { var m = M; var v = LookStick(dt); if (m != null && (Cursor.lockState == CursorLockMode.Locked || Boot.Test)) { var q = m.delta.ReadValue(); v += new Vector2(q.x, -q.y * .85f) * (.052f * Win * look); } if (flip) v.y = -v.y; return v; }
    public static Vector2 LookStick(float dt) { var g = P; if (g == null) return Vector2.zero; var v = g.rightStick.ReadValue(); return new Vector2(v.x * 150, -v.y * 95) * (dt * look); }
    public static float Zoom { get { var m = M; return m == null || Busy ? 0 : Mathf.Clamp(m.scroll.ReadValue().y, -1, 1); } }
    static bool K(params Key[] ks) { var k = B; if (k == null) return false; foreach (var q in ks) if (k[q].wasPressedThisFrame) { pad = false; return true; } return false; }
    static bool G(bool b) { if (b) pad = true; return b; }

    public static bool Use => K(Key.E) || P != null && G(P.buttonWest.wasPressedThisFrame);
    public static bool geuman;      // 이야기가 이어질 차례라 만지던 걸 그만두게 할 때
    public static bool Back { get { asked = Time.frameCount; return geuman || K(Key.Escape) || P != null && G(P.buttonEast.wasPressedThisFrame); } }
    public static bool Click { get { var m = M; return m != null && m.leftButton.wasPressedThisFrame || K(Key.Space) || P != null && G(P.buttonSouth.wasPressedThisFrame); } }
    public static bool Noki => K(Key.Q);      // 든 것 내려놓기
    public static bool bagMak; public static bool Bag => !bagMak && (K(Key.G) || P != null && G(P.dpad.down.wasPressedThisFrame));
    // 옆에 있는 애한테 하는 짓. 톡이랑 꾹
    public static bool Jit => K(Key.F) || P != null && G(P.rightStickButton.wasPressedThisFrame); public static bool JitNul => B != null && B.fKey.isPressed || P != null && P.rightStickButton.isPressed;
    // 감정표현. 누르고 있는 동안 골라서 떼면 함
    public static bool Gam => K(Key.T) || P != null && G(P.leftTrigger.wasPressedThisFrame); public static bool GamNul => B != null && B.tKey.isPressed || P != null && P.leftTrigger.isPressed;
    public static bool Fire { get { var k = B; var g = P; return k != null && k.spaceKey.isPressed || g != null && g.buttonSouth.isPressed; } }

    public static Vector2 Move
    {
        get
        {
            var m = Vector2.zero; var k = B; var g = P;
            if (k != null) { if (k.dKey.isPressed || k.rightArrowKey.isPressed) m.x++; if (k.aKey.isPressed || k.leftArrowKey.isPressed) m.x--; if (k.wKey.isPressed || k.upArrowKey.isPressed) m.y++; if (k.sKey.isPressed || k.downArrowKey.isPressed) m.y--; if (m != Vector2.zero) pad = false; }
            if (g != null) { var s = g.leftStick.ReadValue() + g.dpad.ReadValue(); if (s.magnitude > .3f) { m += s; pad = true; } }
            return Vector2.ClampMagnitude(m, 1);
        }
    }

    // 겨누고 치는 놀이. 마우스나 스틱으로 겨누고(미터), 왼쪽 단추나 A를 눌렀다 뗌
    public static Vector2 Aim(float dt)
    {
        var v = Vector2.zero; var g = P;
        { var d = Slide(); if (d.sqrMagnitude > 1e-7f) pad = false; v += d; }
        if (g != null) { var s = g.leftStick.ReadValue(); if (s.magnitude > .15f) { pad = true; v += s * .30f * dt; } }
        return v;
    }
    // 손가락으로 튕기거나 큐처럼 미는 것. 마우스는 민 만큼, 패드는 스틱이 움직인 만큼
    static Vector2 stick;
    public static Vector2 Stroke() { var v = Slide(); var g = P; if (g != null) { var s = g.leftStick.ReadValue(); v += (s - stick) * .075f; stick = s; } return v; }
    public static bool Undo { get { var m = M; return m != null && m.rightButton.wasPressedThisFrame || P != null && G(P.leftShoulder.wasPressedThisFrame); } }
    public static bool Hit { get { var m = M; return m != null && m.leftButton.isPressed || Fire; } }
    public static bool Tap => K(Key.Space) || P != null && G(P.buttonSouth.wasPressedThisFrame);
    public static bool Menu => K(Key.Tab) || P != null && G(P.startButton.wasPressedThisFrame);
    public static int Wheel { get { var m = M; var g = P; float w = m == null ? 0 : m.scroll.ReadValue().y; if (w != 0) return w > 0 ? -1 : 1; if (G(g != null && g.leftShoulder.wasPressedThisFrame)) return -1; if (G(g != null && g.rightShoulder.wasPressedThisFrame)) return 1; return K(Key.Q) ? -1 : 0; } }

    // 딱지에 물 묻히기는 누르고 있는 것, 다시 접기는 한 번
    // 글쇠 하나. 패드에서는 Space가 A, R이 Y
    static UnityEngine.InputSystem.Controls.ButtonControl Gp(Key k) { var g = P; return g == null ? null : k == Key.Space ? g.buttonSouth : k == Key.R ? g.buttonNorth : null; }
    public static bool Nulleo(Key k) => B != null && B[k].isPressed || Gp(k)?.isPressed == true; public static bool Nulleot(Key k) => B != null && B[k].wasPressedThisFrame || Gp(k)?.wasPressedThisFrame == true;
    public static bool Sneak { get { var k = B; var g = P; return k != null && k.rKey.isPressed || g != null && g.buttonNorth.isPressed; } }
    public static bool Again => K(Key.Q) || P != null && G(P.buttonNorth.wasPressedThisFrame);

    // 달리기 단추. 누르고 있는 것이랑 막 누른 것
    public static bool Dash { get { var k = B; var m = M; var g = P; return k != null && k.leftShiftKey.isPressed || m != null && m.rightButton.isPressed || g != null && g.buttonWest.isPressed; } }
    public static bool DashNow => K(Key.LeftShift) || Undo || P != null && G(P.buttonWest.wasPressedThisFrame);

    // 화면에 적을 이름. 마지막에 만진 쪽으로
    public static string Name(string key) => !pad ? key : key == "E" ? "X" : key == "Esc" ? "B" : key == "Space" ? "A" : key == "Tab" ? "START" : key == "Shift" ? "X" : key == "A D" || key == "W S" || key == "WASD" || key == "마우스" ? "스틱" : key == "왼쪽 단추" ? "A" : key == "오른쪽 단추" ? "LB" : key == "휠" ? "LB RB" : key == "R" || key == "Q" ? "Y" : key == "G" ? "↓" : key == "T" ? "LT" : key;
}
