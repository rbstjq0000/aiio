# 추억목록.csv를 고친 다음 돌리면 추억목록.html을 새로 만듦:  python -X utf8 docs/추억목록.py
import csv, json, os, collections
D = os.path.dirname(os.path.abspath(__file__))
rows = list(csv.reader(open(os.path.join(D, '추억목록.csv'), encoding='utf-8-sig')))[1:]
C = collections.Counter(r[5] for r in rows)
web = sum(r[8] == '웹에서 봄' for r in rows)
cats = list(dict.fromkeys(r[0] for r in rows))
data = json.dumps(rows, ensure_ascii=False, separators=(',', ':')).replace('</', '<\\/')
page = '''<!DOCTYPE html>
<html lang="ko"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>추억 목록</title>
<style>
:root{--bg:#f4f5f2;--card:#fff;--ink:#23282b;--dim:#626a6e;--line:#d9ddd8;--go:#1f6b4a;--goL:#dff0e6;--ask:#7a5200;--askL:#f8ebc9;--new:#9a3324;--newL:#f7ded8}
*{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--ink);font:16px/1.55 "Malgun Gothic",sans-serif;word-break:keep-all}
main,.top>div{max-width:1180px;margin:0 auto;padding:0 20px}
h1{font-size:26px;margin:26px 0 6px}.note{color:var(--dim);margin:0 0 4px;max-width:70ch}.note b{color:var(--ink)}
.top{position:sticky;top:0;background:var(--bg);border-bottom:1px solid var(--line);z-index:2;padding:12px 0;margin-top:16px}
.bar{display:flex;flex-wrap:wrap;gap:8px;align-items:center}
input,select,button{font:inherit;color:inherit;background:var(--card);border:1px solid #aeb5af;border-radius:6px;padding:7px 11px}
input{flex:1 1 200px;min-width:0}select{flex:0 1 auto;max-width:100%}button{cursor:pointer}
button[aria-pressed=true]{background:var(--ink);color:#fff;border-color:var(--ink)}
:focus-visible{outline:3px solid #3b7ddd;outline-offset:1px}
#n{color:var(--dim);margin-left:auto;white-space:nowrap}
h2{font-size:19px;margin:30px 0 8px}h2 span{color:var(--dim);font-weight:400;font-size:15px}
table{width:100%;border-collapse:collapse;background:var(--card);border:1px solid var(--line);table-layout:fixed}
td{padding:9px 12px;border-top:1px solid var(--line);vertical-align:top;overflow-wrap:anywhere}tr:first-child td{border-top:0}
td:nth-child(1){width:23%;font-weight:700}td:nth-child(3){width:22%;color:var(--dim);font-size:14px}td:nth-child(4){width:17%;font-size:14px}
.tip{display:block;color:var(--dim);font-size:14px}.star{color:#b57900}
.t{display:inline-block;border-radius:4px;padding:1px 7px;font-weight:700}.g0{background:var(--goL);color:var(--go)}.g1{background:var(--askL);color:var(--ask)}.g2,.g3{background:var(--newL);color:var(--new)}
.src{display:block;color:var(--dim)}.src a{color:#1f5fa8;padding:0 3px}
#more{display:block;margin:20px auto 50px;padding:10px 24px}#none{padding:40px 0;color:var(--dim)}
@media(max-width:720px){table,tbody,tr,td{display:block;width:auto!important}td{border:0;padding:3px 12px}tr{border-top:1px solid var(--line);padding:8px 0}tr:first-child{border:0}.top{position:static}}
</style></head><body>
<main><h1>추억 목록 __ALL__개</h1>
<p class="note">2000년 전후 초등학생 기준. <b>그대로 __A__개</b>는 흔한 물건이라 스팀에 내도 될 것으로 보이는 것, <b>확인 먼저 __B__개</b>는 이름이나 그림을 찾아보고 쓸 것, <b>새로 짓기 __N__개</b>는 상표나 작품이라 참고만 할 것, <b>못 씀 __X__개</b>는 노래.</p>
<p class="note">출처 번호가 붙은 건 __W__개. 나머지 __M__개는 기억으로 적어서 틀린 게 있을 수 있음. 생김새 설명은 글에서 본 것에 아는 걸 보탬. 상표 등록 여부는 아직 키프리스에서 안 찾아봄.</p></main>
<div class="top"><div><div class="bar"><input id="q" type="search" placeholder="찾기 (예: 떡, 팽이, 100원)" aria-label="찾기">
<select id="c" aria-label="갈래"><option value="">갈래 전체</option></select>
<select id="s" aria-label="스팀"><option value="">스팀 전체</option><option>그대로</option><option>확인 먼저</option><option>새로 짓기</option><option>못 씀</option></select>
<button id="b" aria-pressed="false">★ 게임에 쓰기 좋은 것</button><button id="w" aria-pressed="false">출처 있는 것</button><span id="n" role="status"></span></div></div></div>
<main><div id="list"></div><button id="more">더 보기</button></main>
<script>
const R=__DATA__,G=['그대로','확인 먼저','새로 짓기','못 씀'],$=i=>document.getElementById(i);let lim=300;
const E=s=>s.replace(/[&<>"]/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[c]));
[...new Set(R.map(r=>r[0]))].forEach(c=>{const o=document.createElement('option');o.value=c;o.textContent=c+' '+R.filter(r=>r[0]==c).length;$('c').append(o)});
function draw(){const q=$('q').value.trim().toLowerCase(),c=$('c').value,s=$('s').value,b=$('b').ariaPressed=='true',w=$('w').ariaPressed=='true';
const F=R.filter(r=>(!c||r[0]==c)&&(!s||r[5]==s)&&(!b||r[7])&&(!w||r[9])&&(!q||(r[0]+r[1]+r[2]+r[3]+r[4]).toLowerCase().includes(q)));
const N={};F.forEach(r=>N[r[0]]=(N[r[0]]||0)+1);let h='',k=null;
F.slice(0,lim).forEach(r=>{if(r[0]!=k){h+=(k?'</table>':'')+'<h2>'+E(r[0])+' <span>'+N[r[0]]+'개</span></h2><table>';k=r[0]}
const u=r[9]?r[9].split(' ').map((x,i)=>'<a target="_blank" rel="noopener" href="'+E(x)+'" aria-label="'+E(r[1])+' 출처 '+(i+1)+'">'+(i+1)+'</a>').join(''):'';
h+='<tr><td>'+E(r[1])+(r[7]?' <span class="star" title="게임에 쓰기 좋음">★</span>':'')+'</td><td>'+E(r[2])+(r[6]?'<span class="tip">'+E(r[6])+'</span>':'')+'</td><td>'+[r[3],r[4]].filter(Boolean).map(E).join('<br>')+'</td><td><span class="t g'+G.indexOf(r[5])+'">'+r[5]+'</span><span class="src">'+(u?'출처'+u:'기억으로 적음')+'</span></td></tr>'});
$('list').innerHTML=F.length?h+'</table>':'<p id="none">없음. 다른 말로 찾아보기.</p>';$('n').textContent=F.length+'개';$('more').hidden=F.length<=lim;$('more').style.display=F.length<=lim?'none':'block'}
const re=()=>{lim=300;draw();const l=$('list');if(l.getBoundingClientRect().top<0)scrollTo(0,l.offsetTop-90)};$('q').oninput=re;$('c').onchange=re;$('s').onchange=re;['b','w'].forEach(i=>$(i).onclick=e=>{const t=e.currentTarget;t.ariaPressed=t.ariaPressed=='true'?'false':'true';re()});$('more').onclick=()=>{lim+=600;draw()};draw();
</script></body></html>'''
f = lambda n: format(n, ',')
for k, v in {'ALL': f(len(rows)), 'A': f(C['그대로']), 'B': f(C['확인 먼저']), 'N': f(C['새로 짓기']), 'X': f(C['못 씀']), 'W': f(web), 'M': f(len(rows) - web), 'DATA': data}.items():
    page = page.replace('__' + k + '__', v)
open(os.path.join(D, '추억목록.html'), 'w', encoding='utf-8', newline='\n').write(page)
print(len(rows), dict(C), '출처 있음', web, '갈래', len(cats))
