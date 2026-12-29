using System.Linq; using System.Text; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine;
// 장면마다 사람, 놀이, 길목이 어디 있는지 글로 적음. 이야기 대본 쓸 때 봄. Unity -executeMethod Jido.Run
public static class Jido
{
    public static void Run()
    {
        var s = new StringBuilder(); foreach (var n in new[] { "Super", "Mun", "Gyo", "Nol", "Dan", "Jip", "Oh", "Pc", "Un", "Geori" })
        {
            EditorSceneManager.OpenScene($"Assets/Scenes/{n}.unity"); s.AppendLine("## " + n); string P(Transform t) => $"({t.position.x:0.00}, {t.position.z:0.00}) y{t.position.y:0.00} yaw{t.eulerAngles.y:0}";
            foreach (var f in Object.FindObjectsByType<FolkAnim>(FindObjectsInactive.Include, FindObjectsSortMode.None)) s.AppendLine($"사람 {f.name} {P(f.transform)} {(f.gameObject.activeSelf ? "" : "꺼짐")} {(f.GetComponent<Acting>() ? "Acting" : "")} {f.transform.parent?.name}");
            foreach (var f in Object.FindObjectsByType<Ajeossi>(FindObjectsInactive.Include, FindObjectsSortMode.None)) s.AppendLine($"어른 {f.name} {P(f.transform)}");
            foreach (var f in Object.FindObjectsByType<Thing>(FindObjectsInactive.Include, FindObjectsSortMode.None)) s.AppendLine($"물건 {f.GetType().Name} [{f.word}] {f.name} {P(f.transform)} {(f is Road r ? r.scene + ":" + r.spot + " " + r.place : "")}");
            var m = Object.FindAnyObjectByType<Menu>(); if (m) foreach (var q in m.spots) s.AppendLine($"자리 {q.name} {P(q)}");
        }
        System.IO.File.WriteAllText("Logs/jido.txt", s.ToString()); EditorApplication.Exit(0);
    }
}
