// 시계만 보면 알 수 있는 것들: 다시 자란 정도, 작물, 비. 아무도 없는 사이에도 섬은 제 할 일을 한다
import{CROP,TREES}from'./data.js';import{clamp,h2,rng}from'./base.js';import{DAY,CL,dayOf}from'./land.js';
export const MIN=60e3;
/* 자연물. tool 드는 연장, hp 몇 번, d 나오는 것 [무엇,적게,많이], x 가끔 나오는 것 [무엇,확률], re 다시 자라는 분, sk 느는 솜씨, xp */
const tree=(d,x=[],re=26,hp=3)=>({kind:'tree',v:'베기',tool:'axe',hp,d,x:[...x,['twig',.35]],re,sk:'wood',xp:5});
export const NODE={oak:tree([['wood',3,4]],[['n_oak',.28]]),oak2:tree([['wood',3,4]],[['n_oak',.28]]),pine:tree([['wood',3,4]],[['resin',.45],['n_pine',.24]]),cherry:tree([['wood',2,4]],[['n_cherry',.3]]),birch:tree([['wood',3,4]],[['n_birch',.28]]),maple:tree([['wood',3,4],['leaf',1,3]],[['n_maple',.28]]),redtree:tree([['wood',3,4],['leaf',2,4]],[['n_maple',.2]]),snowpine:tree([['wood',3,4]],[['resin',.5]]),bamboo:tree([['bamboo',2,3]],[['n_bamboo',.2]],14,2),
 bigmush:tree([['mush',3,5]],[],30,3),bigmush2:tree([['mush',2,4]],[],30,2),
 apple:{kind:'fruit',v:'사과 따기',d:[['apple',3,4]],x:[['n_apple',.12]],re:22,sk:'farm',xp:4},persimmon:{kind:'fruit',v:'감 따기',d:[['persimmon',3,4]],x:[['n_persimmon',.12]],re:22,sk:'farm',xp:4},peach:{kind:'fruit',v:'복숭아 따기',d:[['peach',3,4]],x:[['n_peach',.12]],re:22,sk:'farm',xp:4},palm:{kind:'fruit',v:'흔들기',d:[['coconut',1,2]],x:[['n_palm',.15]],re:20,sk:'find',xp:3},
 bush:{kind:'fruit',v:'산딸기 따기',d:[['berry',2,3]],x:[],re:15,sk:'find',xp:2},
 rock:{kind:'rock',v:'캐기',tool:'pick',hp:3,d:[['stone',3,4]],x:[['clay',.2]],re:30,sk:'stone',xp:5},copper:{kind:'rock',v:'캐기',tool:'pick',hp:4,d:[['copper',2,3],['stone',1,2]],x:[],re:38,sk:'stone',xp:8},iron:{kind:'rock',v:'캐기',tool:'pick',hp:5,d:[['iron',2,3],['stone',1,2]],x:[['gem',.04]],re:46,sk:'stone',xp:11},gem:{kind:'rock',v:'캐기',tool:'pick',hp:6,d:[['gem',1,2]],x:[],re:180,sk:'stone',xp:18},crystal:{kind:'rock',v:'캐기',tool:'pick',hp:4,d:[['glass',2,3]],x:[['gem',.22]],re:60,sk:'stone',xp:10},crystal2:{kind:'rock',v:'캐기',tool:'pick',hp:4,d:[['glass',1,2]],x:[['gem',.35]],re:60,sk:'stone',xp:10},
 claypit:{kind:'dig',v:'찰흙 파기',hp:2,d:[['clay',3,4]],x:[],re:13,sk:'stone',xp:3},reed:{kind:'cut',v:'뜯기',hp:1,d:[['fiber',2,3]],x:[],re:10,sk:'find',xp:1},grass:{kind:'cut',v:'뜯기',hp:1,d:[['fiber',1,2]],x:[],re:9,sk:'find',xp:1}};
export const PICKN={twig:['twig',1,2,'find',1],pebble:['stone',1,2,'find',1],shell:['shell',1,1,'find',1],mush:['mush',1,2,'find',2],herb:['herb',1,2,'find',2],berry:['berry',1,2,'find',1],coconut:['coconut',1,1,'find',1],drift:['wood',1,2,'find',2]};
/* 다시 자란 정도. 1이면 다 자랐다 */
export const back=(o,now)=>{const N=NODE[o.k];if(!N||!o.p)return 1;return clamp((now-o.p)/((N.re||20)*MIN))};
export const ready=(o,now)=>back(o,now)>=1;
/* 비. 날마다 정해져 있어서 누가 봐도 같은 때 온다 */
const RD=new Map();export function rainOf(day){let r=RD.get(day);if(r===undefined){const a=h2(day,71,5);r=a<.24?[.08+h2(day,3,9)*.42,0]:null;if(r)r[1]=r[0]+.14+h2(day,8,2)*.14;RD.set(day,r)}return r}
export function rainAt(now){now+=CL.z;const d=Math.floor(now/DAY),r=rainOf(d);if(!r)return 0;const f=(now%DAY)/DAY;return clamp(Math.min(f-r[0],r[1]-f)/.012)}
export function rainMs(a,b){let s=0;a+=CL.z;b+=CL.z;for(let d=Math.floor(a/DAY),n=0;d<=Math.floor(b/DAY)&&n<400;d++,n++){const r=rainOf(d);if(!r)continue;s+=Math.max(0,Math.min(b,(d+r[1])*DAY)-Math.max(a,(d+r[0])*DAY))}return s}
/* 작물. e: {can 물뿌리개 친구, well 우물, crow 허수아비} */
export function grown(o,now,e={}){const c=CROP[o.c];if(!c)return{f:1};const d=Math.max(0,now-o.t),wet=e.can?d:Math.min(d,Math.max(0,Math.min(o.w||0,now)-o.t)+rainMs(o.t,now)),g=(o.g||0)+(d+wet*.7+(e.crow?d*.15:0))/MIN,f=g/c.t,wn=e.can||now<(o.w||0)||rainAt(now)>.3,rate=1+(wn?.7:0)+(e.crow?.15:0);return{f,g,wet:wn,left:Math.max(0,(c.t-g)/rate)*MIN}}
export const WETMS=9*MIN;
/* 우리 섬 X 표시 아홉 군데. 아침마다 자리가 바뀐다. 처음 땅 모양이랑 날짜만 보고 정하니까 누가 봐도 같은 데 있다.
   하나는 텐트 가까이, 나머지는 멀리 흩어서. 걸어서 못 가는 벼랑 위랑 나무에 가려 안 보이는 데는 뺀다 */
export function xmarks(L,day){const n=L.n,H=L.b0.H,[a,b]=L.spots.camp;let M=L.rch;if(!M){M=L.rch=new Uint8Array(n*n);const q=[b*n+a];M[q[0]]=1;while(q.length){const i=q.pop();for(const e of[1,-1,n,-n]){const j=i+e;if(j<0||j>=n*n||M[j]||H[j]<0||Math.abs(H[j]-H[i])>1)continue;M[j]=1;q.push(j)}}}
  const r=rng(L.seed*57+day*313),o=[];let g=0;while(o.length<9&&g++<6000){const x=4+Math.floor(r()*(n-8)),z=4+Math.floor(r()*(n-8)),i=z*n+x,h=H[i];if(!M[i]||h<0||L.b0.W[i]||L.b0.O.has(i)||L.P0.has(i))continue;const d=Math.hypot(x-a,z-b);if(o.length?d<26:d<11||d>24)continue;let tr=0;for(let e=-2;e<=2&&!tr;e++)for(let f=-2;f<=2;f++){const k=NODE[L.b0.O.get(i+e+f*n)?.k]?.kind;if(k==='tree'||k==='fruit'){tr=1;break}}if(tr||[1,-1,n,-n].some(e=>H[i+e]!==h||L.b0.W[i+e])||o.some(j=>Math.hypot(j%n-x,((j/n)|0)-z)<20))continue;o.push(i)}return o}
/* 날마다 새로 떨어져 있는 것들 */
export function daily(L,day){const r=rng(L.seed*131+day*977),out=new Map(),n=L.n;let g=0;while(out.size<Math.round(n*n/260)&&g++<9000){const x=Math.floor(r()*n),z=Math.floor(r()*n),i=z*n+x,h=L.b0.H[i];if(h<0||L.b0.W[i]||L.b0.O.has(i))continue;const t=L.b0.T[i],q=r();out.set(i,t===1?(q<.55?'shell':q<.75?'drift':q<.9?'pebble':'twig'):t===7?'pebble':h>=3?(q<.4?'mush':q<.7?'twig':'herb'):(q<.42?'twig':q<.74?'herb':q<.88?'mush':'pebble'))}return out}
/* 처음 들어온 때를 아침 일곱 시쯤으로. 첫날이랑 다음 날은 비가 안 오는 날로 */
export function clockFrom(t){if(typeof t!=='number'||!(t>1.6e12&&t<9e12)){CL.z=0;return}const z=((.0915*DAY-t%DAY)%DAY+DAY)%DAY;for(let k=0;k<80;k++){const d=Math.floor((t+z+k*DAY)/DAY);if(!rainOf(d)&&!rainOf(d+1)){CL.z=z+k*DAY;return}}CL.z=z}
