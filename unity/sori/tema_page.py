# 메인 테마곡 듣는 페이지.  python tema_page.py <opus 폴더> <docs/메인테마듣기.html>
import sys, os, base64; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from tema import *
d, out = sys.argv[1:3]
W = dict(haejigi=('피아노, 통기타, 낮은 줄. 피아노가 먼저 부르고 통기타가 받았다가, 후렴에서 같이 감. 타이틀 화면이나 울컥하는 장면', [('처음', 'intro'), ('피아노', 'a'), ('통기타', 'b'), ('후렴', 'c'), ('후렴 한 번 더', 'd'), ('끝', 'end')], ['피아노', '통기타']),
 banghak=('통기타, 휘파람, 실로폰, 카혼(손으로 치는 나무 북). 가운데는 통기타 혼자 부름. 낮에 놀러 나갈 때', [('처음', 'intro'), ('휘파람', 'a'), ('실로폰', 'b'), ('통기타', 'c'), ('다 같이', 'd'), ('끝', 'end')], ['휘파람', '실로폰', '통기타', '카혼']),
 jip=('처음부터 끝까지 피아노 하나. 저녁에 집에 들어갈 때, 이야기 끝날 때', [('처음', 'intro'), ('1절', 'a'), ('2절', 'b'), ('가운데', 'c'), ('다시', 'd'), ('끝', 'end')], []))
B64 = lambda f: 'data:audio/ogg;codecs=opus;base64,' + base64.b64encode(open(os.path.join(d, f), 'rb').read()).decode()
h = ''
for i, (k, (w, P, O)) in enumerate(W.items()):
    s = Tune(k); b = B64(f'tema_{k}.opus')
    h += f'<section><h2>{i + 1}. {TEMA[k]["n"]}</h2><p>{w}</p><audio controls preload="metadata" src="{b}"></audio><div class="j">' + ''.join(f'<button data-t="{s.at(s.p[q]):.2f}">{n} <small>{int(s.at(s.p[q])) // 60}:{int(s.at(s.p[q])) % 60:02d}</small></button>' for n, q in P) + '</div>' + (f'<div class="j o"><span>악기 하나만</span>' + ''.join(f'<button data-o="{B64(f"one_{k}_{j}.opus")}">{n}</button>' for j, n in enumerate(O)) + '</div>' if O else '') + '</section>\n'
open(out, 'w', encoding='utf8', newline='\n').write('''<!DOCTYPE html>
<html lang="ko"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>막차 메인 테마 듣기</title><style>
body{margin:0;background:#f3f4ef;color:#22282a;font:17px/1.6 "Malgun Gothic","Apple SD Gothic Neo",sans-serif;word-break:keep-all}main{max-width:760px;margin:0 auto;padding:28px 20px 60px}
h1{font-size:27px;margin:0 0 4px}h2{font-size:22px;margin:0}p{margin:4px 0 14px}section{background:#fff;border:1px solid #d6dad3;border-radius:12px;padding:20px 22px;margin:18px 0}section.on{border-color:#1f6b4a;box-shadow:0 0 0 2px #1f6b4a}
audio{width:100%;display:block}.j{display:flex;flex-wrap:wrap;gap:8px;margin-top:12px}button{font:inherit;font-size:15px;color:#1f6b4a;background:#dcefe4;border:1px solid #8fc3a8;border-radius:7px;padding:6px 12px;cursor:pointer}button[data-o]{color:#6b4a00;background:#fbedc4;border-color:#dcb95c}button.on{background:#f0cf6a}.o span{align-self:center;font-size:15px;color:#5b6462}small{color:#4d6b5c}:focus-visible{outline:3px solid #3b7ddd;outline-offset:1px}
</style></head><body><main><h1>막차 메인 테마 듣기</h1><p>여럿이 켜는 현 소리를 빼고 악기 몇 개로 다시 만듦. 초록 단추는 그 자리로 바로 넘어감. 거슬리는 소리가 있으면 노란 단추로 악기를 하나씩 눌러 보고 어느 건지 알려 주면 됨.</p>
''' + h + '''<script>
const L=[...document.querySelectorAll('audio')],one=new Audio(),off=()=>{one.pause();document.querySelectorAll('button.on').forEach(b=>b.className='')};one.onended=off;\ndocument.querySelectorAll('[data-o]').forEach(b=>b.onclick=()=>{const was=b.className;off();if(was)return;L.forEach(a=>a.pause());one.src=b.dataset.o;one.volume=L[0].volume;one.play();b.className='on'});\nL.forEach(a=>{a.volume=.5;a.onplay=()=>{off();L.forEach(b=>{if(b!=a)b.pause()});a.parentNode.className='on'};a.onpause=()=>a.parentNode.className='';a.onvolumechange=()=>{one.volume=a.volume;L.forEach(b=>{if(b.volume!=a.volume)b.volume=a.volume})};
a.parentNode.querySelectorAll('[data-t]').forEach(b=>b.onclick=()=>{a.currentTime=+b.dataset.t;a.play()})});
</script></main></body></html>''')
print(f'{os.path.getsize(out) / 1e6:.1f}MB')
