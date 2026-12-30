using System.Collections.Generic;

// 애마다 노는 버릇(2026-12-30 사용자: 각자 캐릭터성에 맞는 행동들, 말들, 말투도 다 다르게). 0~1이고 .5가 보통. 성격표는 docs/말투.md
// 말은 Malssi, 이기고 진 몸짓은 NolSeong. 여기는 놀 때 머리랑 몸에 곱하는 숫자
public class Seong
{
    public float ppa, geup, him, nun, som, geop;      // 빠르기, 급함(먼저 나가고 멀리서부터 휘두름), 힘, 눈치(보고 피하고 보고 들어감), 솜씨, 겁(일찍 피하고 일찍 외침)
    public Seong(float ppa, float geup, float him, float nun, float som, float geop) { this.ppa = ppa; this.geup = geup; this.him = him; this.nun = nun; this.som = som; this.geop = geop; }
}
public static class Seonggyeok
{
    static readonly Dictionary<string, Seong> pyo = new Dictionary<string, Seong>
    {
        { "나",   new Seong(.50f, .50f, .50f, .50f, .50f, .50f) },
        { "덕배", new Seong(.55f, .85f, .70f, .35f, .55f, .30f) },      // 세기도 전에 나가고 크게 휘둘러 넘침. 만만한 애부터 노림
        { "현우", new Seong(.35f, .15f, .30f, .80f, .30f, .90f) },      // 늦게 움직이고 헛손질이 적음. 일찌감치 피함
        { "지혜", new Seong(.55f, .35f, .35f, .90f, .68f, .45f) },      // 남 하는 걸 다 보고 들어감. 잡힌 애를 제일 잘 구함
        { "보라", new Seong(.90f, .90f, .60f, .25f, .55f, .05f) },      // 제일 빠르고 정면으로 붙음. 속임수에 걸림
        { "동수", new Seong(.15f, .15f, 1.0f, .35f, .62f, .40f) },      // 느린데 안 밀림
        { "덕순", new Seong(.45f, .80f, .10f, .20f, .15f, .10f) },      // 제일 못하는데 겁이 없음
        { "민재", new Seong(.55f, .50f, .55f, .40f, .50f, .50f) },      // 형한테 배운 것 하나만 되풀이
        { "유나", new Seong(.75f, .60f, .35f, .50f, .60f, .60f) },      // 빠른데 힘주다 웃어서 풀림
        { "철민", new Seong(.70f, .95f, .50f, .15f, .40f, .10f) },      // 제일 많이 뛰어넘고 제일 자주 넘어짐
    };
    public static Seong Of(string who) => who != null && pyo.TryGetValue(who, out var s) ? s : pyo["나"];
}
