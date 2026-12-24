// 떠다니는 동네 조각들. 국밥집 골목은 손으로 그렸고, 나머지는 번호를 보고 그때그때 이어 붙인다
import{Land,home}from'./land.js';import{rng,hstr,clamp}from'./base.js';import{INST}from'./world.js';import{place}from'./pool.js';import{IT}from'./data.js';import{cells}from'./things.js';
/* ───── 집이랑 골목 살림이 차지하는 칸. 앞이 +z, r 하나마다 반의반 바퀴 ───── */
export const HS={hA:[5,4],hB:[5,4],hC:[4,3],hD:[4,3],gook:[7,4],agung:[3,3],pump:[2,2],bigpot:[3,3]};
const hsz=(k,r)=>{const[w,h]=HS[k]||[1,1];return r&1?[h,w]:[w,h]};
const wins={hA:[[-1.05,1.5,1.9]],hB:[[1,1.8,1.9]],hC:[[.75,1.3,1.5]],hD:[[0,1.2,1.7]],gook:[[1.5,1.4,2.2],[-1.9,1.5,2]]};
const rot=(r,a,b)=>r===0?[a,b]:r===1?[b,-a]:r===2?[-a,-b]:[-b,a];
for(const k in HS)INST[k]=(o,x,z,add,lit,W)=>{const r=o.r||0,[w,h]=hsz(k,r),y=W.L.top(x,z),cx=x+w/2,cz=z+h/2;add(place(k==='bigpot'?'agung':k,cx,y,cz,r*Math.PI/2,1,0));if(k==='bigpot'||(k==='agung'&&o.on))add(place('agungf',cx,y,cz,r*Math.PI/2,1,0));if(o.lit)for(const[a,yy,b]of wins[k]||[]){const p=rot(r,a,b+.6);lit.push([cx+p[0],y+yy,cz+p[1],4.6*o.lit,'house',0])}};
for(const k of['pole','rail','meju','bike','gasbox','mailb','notice','stybox','lpile','pile1','pile2','pile3'])INST[k]=(o,x,z,add,lit,W)=>{const L=W.L,y=L.top(x,z),a=(o.r||0)*Math.PI/2+(o.a||0),px=x+.5+(o.dx||0),pz=z+.5+(o.dz||0),f=W.fx.get(L.i(x,z)),e=add(place(k,px,y,pz,a,o.s||1,0));if(f){e.a[0]=f[0];e.a[1]=f[1]}if(k==='pole'&&o.lit)lit.push([px+Math.sin(a)*.9,y+2.6,pz+Math.cos(a)*.9,5.4*o.lit,'pole',0]);if(k==='stybox'&&o.c)for(const s of[-1,1])add(place(`c_${o.c}3`,px+Math.cos(a)*.2*s,y+.34,pz-Math.sin(a)*.2*s,a+s,.62,0))};
INST.ghostb=()=>{};
/* 놓기. 큰 건 나머지 칸도 맡아 둔다 */
export const put=(L,k,x,z,r=0,o={})=>{const C=HS[k]?(()=>{const[w,h]=hsz(k,r),a=[];for(let b=0;b<h;b++)for(let c=0;c<w;c++)a.push([x+c,z+b]);return a})():IT[k]?.put?cells(k,r,x,z):[[x,z]];C.forEach(([a,b],q)=>{const i=L.i(a,b);L.O.delete(i);L.F.delete(i);if(q)L.F.set(i,L.i(x,z))});L.O.set(L.i(x,z),{k,r,...o})};
const rect=(L,x0,z0,x1,z1,h,t)=>{for(let z=z0;z<=z1;z++)for(let x=x0;x<=x1;x++){if(!L.in(x,z))continue;const i=L.i(x,z);L.H[i]=h;L.T[i]=t}};
const sea=(n,seed)=>{const L=new Land(n,seed,'alley');L.trip=1;L.H.fill(-4);L.T.fill(13);return L};
/* 물에 잠긴 가장자리. 뚝 끊기면 심심하니까 얕은 데를 조금 둔다 */
const skirt=(L,Q)=>{const n=L.n,c=L.H.slice();for(let z=2;z<n-2;z++)for(let x=2;x<n-2;x++){const i=L.i(x,z);if(c[i]>-4)continue;let d=9;for(let b=-2;b<=2;b++)for(let a=-2;a<=2;a++)if(c[i+a+b*n]>-4)d=Math.min(d,Math.abs(a)+Math.abs(b));if(d<=2&&Q()<.8)L.H[i]=d===1?-1-(Q()<.4?1:0):-3}};
export const seaLand=(n=128)=>{const L=sea(n,3);L.spots.start=L.spots.camp=[n>>1,n>>1];return L.seal()};
/* ───── 국밥집이 있는 골목 ───── */
const ST=3,GR=0,DI=2;
export function gookLand(){const L=sea(64,11),Q=rng(11);
  rect(L,33,47,47,55,1,ST);rect(L,39,46,43,46,1,ST);rect(L,39,45,43,45,2,ST);rect(L,39,44,43,44,3,ST);rect(L,39,43,43,43,4,ST);
  rect(L,18,38,46,42,4,ST);rect(L,23,34,46,37,4,ST);rect(L,23,27,46,33,9,GR);rect(L,11,24,17,37,9,GR);rect(L,13,38,17,42,4,ST);
  for(const[a,b,h]of[[36,37,4],[34,35,5],[32,33,6],[27,31,7]])rect(L,18,a,22,b,h,ST);
  rect(L,11,11,36,26,7,ST);rect(L,11,10,36,11,7,DI);for(let z=20;z<=24;z++)for(let x=30;x<=34;x++)if(Q()<.5)L.T[L.i(x,z)]=DI;
  /* 집 */
  put(L,'gook',23,12);put(L,'hA',31,12,0,{lit:0});put(L,'hC',12,17,1);put(L,'hB',40,34,0,{lit:.7});put(L,'hD',34,35);put(L,'hA',27,34);put(L,'hC',14,38,1,{lit:.7});put(L,'hD',33,48,1);
  put(L,'agung',23,16);put(L,'pump',38,48,0);
  /* 전봇대. 몇 개만 켜져 있다 */
  for(const[x,z,r,l]of[[44,52,3,1],[39,37,0,1],[32,37,0,0],[23,38,0,.9],[17,33,1,0],[17,26,1,.8],[30,16,0,.9],[36,22,3,0]])put(L,'pole',x,z,r,l?{lit:l}:{});
  for(let x=18;x<=38;x++)put(L,'rail',x,42,0,{dz:.36});for(let z=12;z<=26;z++)if(z!==22)put(L,'rail',36,z,1,{dx:.36});for(let z=48;z<=54;z++)if(z!==52)put(L,'rail',47,z,1,{dx:.36});for(let x=11;x<=17;x++)put(L,'rail',x,26,0,{dz:.36});for(let x=23;x<=35;x++)put(L,'rail',x,26,0,{dz:.36});
  for(const[k,x,z,r]of[['meju',38,37,0],['mailb',33,37,0],['gasbox',26,37,0],['bike',36,48,1],['notice',44,48,3],['meju',16,16,0],['gasbox',35,16,0],['meju',45,37,0],['stybox',29,38,0],['stybox',30,38,0]])put(L,k,x,z,r,k==='stybox'?{c:'onion'}:{});
  put(L,'table',29,20);put(L,'stool',28,20,1);put(L,'stool',30,20,3);put(L,'pyeong',32,18);put(L,'table',26,22);put(L,'stool',26,23);put(L,'stool',25,22,1);
  /* 가게 앞을 막은 더미 */
  const rb=[];for(const[x,k,r,z]of[[18,'pile1',0,28],[19,'pile2',1,29],[20,'pile3',0,28],[21,'pile1',1,29],[22,'pile2',2,28],[18,'pile3',2,29],[20,'pile2',0,29],[22,'pile3',1,29],[19,'pile1',2,28],[21,'pile2',3,28]]){put(L,k,x,z,r);rb.push(L.i(x,z))}
  L.spots.rub={T:rb,x:20.5,z:29,need:4,hp:34};
  L.spots.doze=[{k:'kettle',x:36.6,z:53.4,a:.9,pump:[39,49]},{k:'cart',x:43.4,z:40.4,a:-1.57},{k:'radio',x:35.6,z:39.1,a:.3},{k:'broom',x:28.6,z:39.4,a:.5,leaf:[[26.6,40.6],[25.2,39.3],[23.6,40.9],[29.9,41]]},{k:'ladder',x:18.8,z:41.1,a:1.2},{k:'clock',x:21.9,z:37.6,a:-.5},{k:'lamp',x:33.6,z:22.4,a:.2}];
  L.spots.pot=[24.5,17.5];L.spots.sign=[26.5,7*.5+.22+3.28,15.63,0];L.spots.roll=[[20.5,31],[20.5,40.2],[23,40.6],[41.2,40.4],[41.4,50.8]];L.spots.sea=[41,55.4];
  L.spots.start=[41,53];L.spots.camp=[41,53];L.spots.boat=[43.4,57.6,0];
  for(const[x,z,k]of[[27,30,'maple'],[31,29,'maple'],[36,31,'persimmon'],[41,30,'maple'],[14,29,'maple'],[13,34,'oak']]){L.O.set(L.i(x,z),{k,r:0,v:1,s:1,dx:0,dz:0,nat:1})}
  skirt(L,Q);return L.seal()}
/* ───── 그 밖의 골목 조각 ───── 집 있는 길을 두세 번 꺾어서 잇는다 */
/* 걸어서 다 갈 수 있는지 본다 */
const walk=L=>{const n=L.n,s=L.i(...L.spots.start),V=new Set([s]),S=[s],ok=i=>L.H[i]>0&&!L.F.has(i)&&!(L.O.has(i)&&!['lpile'].includes(L.O.get(i).k));while(S.length){const i=S.pop();for(const d of[1,-1,n,-n]){const j=i+d;if(!V.has(j)&&ok(j)&&Math.abs(L.H[j]-L.H[i])<=1){V.add(j);S.push(j)}}}const by=(x,z)=>{const i=L.i(Math.floor(x),Math.floor(z));return V.has(i)};for(const d of L.spots.doze){if(!by(d.x,d.z))return false;if(d.pump&&![[-2,0],[1,0],[0,-2],[0,1],[-1,1],[-1,-2],[-2,-1],[1,-1]].some(([a,b])=>by(d.pump[0]+a,d.pump[1]+b)))return false;for(const l of d.leaf||[])if(!by(...l))return false;if(d.leaf&&d.leaf.length<3)return false}for(const i of L.P0.keys())if(!V.has(i))return false;return true};
export function alleyLand(id,kinds,lost){let L;for(let t=0;t<9;t++){L=alley1(id,kinds,lost,hstr(id+(t?'#'+t:'')));if(L.spots.doze.length===kinds.length&&L.P0.size===lost.length&&walk(L))break}return L}
function alley1(id,kinds,lost,sd){const Q=rng(sd),L=sea(64,sd),pick=a=>a[Math.floor(Q()*a.length)],road=[];let x=44,z=52,h=1;
  rect(L,x-6,z-3,x+3,z+3,1,ST);L.spots.start=[x-1,z+1];L.spots.camp=L.spots.start;L.spots.boat=[x-.6,z+5.6,0];const n=3+Math.floor(Q()*2),site=[],yard=[];let dir=Q()<.5?0:1;x-=1;z-=3;
  for(let s=0;s<n;s++){const len=9+Math.floor(Q()*5);if(dir===0){/* 위(-z)로 오르는 길. 왼쪽에 집 */
      for(let k=0;k<len;k++){if(k===2||k===4||(k===6&&Q()<.6))h++;rect(L,x-2,z-k,x+2,z-k,h,ST);road.push([x,z-k,h]);if(L.H[L.i(x+3,z-k)]===-4)rect(L,x+3,z-k,x+3,z-k,h,ST)}
      const hk=pick(['hA','hB','hC']),[w,d]=hsz(hk,1),hz=z-len+1,hh=h;rect(L,x-3-w,hz-1,x-3,hz+d,hh,ST);if([...Array(d)].every((_,q)=>L.H[L.i(x-3,hz+q)]===hh))put(L,hk,x-2-w,hz,1,{lit:Q()<.45?.8:0});put(L,'pole',x-2,z-1,1,{lit:Q()<.7?1:0});for(let k=0;k<len;k+=1)if(k>2&&Q()<.7&&k!==len-2)put(L,'rail',x+3,z-k,1,{dx:.3});
      z=z-len+1;yard.push([x+1,z+2,h])}
    else{/* 왼쪽(-x)으로 가는 길. 뒤쪽에 집 */
      for(let k=0;k<len;k++){if(k===5&&Q()<.6)h++;rect(L,x-k,z-2,x-k,z+2,h,ST);road.push([x-k,z,h])}
      const hk=pick(['hA','hB','hC','hD']),[w,d]=hsz(hk,0),hx=x-len+2;rect(L,hx-1,z-2-d-1,hx+w,z-3,h,ST);put(L,hk,hx,z-2-d,0,{lit:Q()<.45?.8:0});put(L,'pole',Math.min(x-1,hx+w),z-2,0,{lit:Q()<.7?1:0});for(let k=1;k<len;k++)if(Q()<.75&&L.H[L.i(x-k,z+3)]<L.H[L.i(x-k,z+2)])put(L,'rail',x-k,z+2,0,{dz:.36});
      x=x-len+1;yard.push([x+2,z+1,h])}dir^=1}
  /* 끝에는 마당 */
  rect(L,x-4,z-4,x+3,z+3,h,ST);put(L,'pyeong',x-3,z-3);put(L,'notice',x+1,z-4);for(const[k,a,b]of[['meju',x-4,z],['stybox',x-1,z-4],['stybox',x,z-4],['bike',x+3,z-3]]){const c=pick(['onion','radish','cabbage','potato','chili']);put(L,k,a,b,0,k==='stybox'?{c}:{})}
  const flat=(a,b)=>{const q=L.h(a,b);return q>0&&[[1,0],[-1,0],[0,1],[0,-1]].every(([c,d])=>L.h(a+c,b+d)===q)},ok=(a,b,r=1)=>{for(let c=-r;c<=r;c++)for(let d=-r;d<=r;d++){const i=L.i(a+c,b+d);if(L.O.has(i)||L.F.has(i))return false}return flat(a,b)&&Math.hypot(a-L.spots.start[0],b-L.spots.start[1])>4&&!site.some(s=>Math.hypot(s[0]-a,s[1]-b)<5)};
  const spot=r=>{for(let e=0;e<300;e++){const p=pick(road),a=p[0]+Math.floor(Q()*5)-2,b=p[1]+Math.floor(Q()*5)-2;if(ok(a,b,r)){site.push([a,b]);return[a+.5,b+.5]}}for(let e=0;e<200;e++){const a=x-3+Math.floor(Q()*6),b=z-2+Math.floor(Q()*5);if(ok(a,b,0)){site.push([a,b]);return[a+.5,b+.5]}}return null};
  L.spots.doze=[];for(const k of kinds){const p=spot(1);if(!p)continue;const e={k,x:p[0],z:p[1],a:Q()*1.2};if(k==='kettle'||k==='teapot'){const a=Math.floor(p[0])+1,b=Math.floor(p[1])-1;put(L,'pump',a,b,0);e.pump=[a+1,b+1]}if(k==='broom'){e.leaf=[];for(let q=0;q<40&&e.leaf.length<4;q++){const a=p[0]+(Q()-.5)*7,b=p[1]+(Q()-.5)*7,A=Math.floor(a),B=Math.floor(b),i=L.i(A,B);if(Math.hypot(a-p[0],b-p[1])>1.2&&L.h(A,B)===L.h(Math.floor(p[0]),Math.floor(p[1]))&&!L.O.has(i)&&!L.F.has(i))e.leaf.push([a,b])}}L.spots.doze.push(e);if(k==='ladder'){let b=null,bd=1e9;for(const[i,o]of L.O)if(o.k==='pole'){const w=Math.hypot(i%L.n+.5-p[0],((i/L.n)|0)+.5-p[1]);if(w<bd){bd=w;b=i}}if(b!=null)L.O.set(b,{...L.O.get(b),lit:0})}}
  L.P0=new Map();for(const k of lost)for(let e=0;e<200;e++){const p=pick(road),a=p[0]+Math.floor(Q()*5)-2,b=p[1]+Math.floor(Q()*5)-2,i=L.i(a,b);if(L.h(a,b)>0&&flat(a,b)&&!L.O.has(i)&&!L.F.has(i)&&!L.P0.has(i)&&!site.some(s=>Math.hypot(s[0]-a,s[1]-b)<1.6)){L.P0.set(i,{k,r:Math.floor(Q()*4),v:0,s:1,dx:0,dz:0,lost:1});break}}
  skirt(L,Q);return L.seal()}
/* ───── 상자가 떨어지던 길 ───── */
export function roadLand(){const L=sea(64,5),Q=rng(5);rect(L,0,0,63,63,1,ST);for(let x=0;x<64;x++)for(let z=0;z<64;z++)if(z<24||z>36){L.H[L.i(x,z)]=2;L.T[L.i(x,z)]=z<20||z>40?GR:9}
  let x=2;for(const k of['hB','hA','hD','hB','hC','hA','hB','hD','hA','hC']){const[w,d]=HS[k];if(x+w>62)break;put(L,k,x,21-d,0,{lit:0});if(x+w<60&&Q()<.7)put(L,'pole',x+w,23,0,{lit:Q()<.6?.8:0});x+=w+1}for(const[k,a]of[['meju',8],['mailb',15],['notice',26],['gasbox',37],['bike',44]])put(L,k,a,22,0);
  L.spots.start=L.spots.camp=[20,30];return L.seal()}
/* ───── 우리 섬 ───── 땅은 예전 그대로. 텐트랑 알림판처럼 이야기랑 안 맞는 것만 걷어 낸다 */
export const FIRE=[124,123],LANDING=[126.2,125.6];
export function ourLand(seed){const L=home(seed),[bx,bz]=L.spots.camp;for(const[i,o]of[...L.O]){const x=i%L.n,z=(i/L.n)|0;if(Math.abs(x-bx)<9&&Math.abs(z-bz)<9&&['tent','board','notep','laundry','stool','fire'].includes(o.k)){L.O.delete(i);for(const[f,a]of[...L.F])if(a===i)L.F.delete(f)}else if(o.k==='gem')o.k='rock'}
  L.dk=[];for(const p of L.spots.pier){const i=L.i(...p);L.dk.push([i,L.U.get(i)]);L.U.delete(i)}for(let z=FIRE[1]-3;z<=FIRE[1]+4;z++)for(let x=FIRE[0]-3;x<=FIRE[0]+5;x++){const i=L.i(x,z),o=L.O.get(i);if(o&&o.nat)L.O.delete(i)}
  L.spots.fire=FIRE;L.spots.box=[129.4,126.9,.5];L.spots.pierB=L.spots.boat;L.spots.boat=L.spots.box;return L}
/* 국밥집이 떠내려와 붙은 자리 */
export const GK={x0:135,z0:118,x1:147,z1:130,c:[142.5,121]};
export function dock(L){if(L.gk)return[];L.gk=1;const Q=rng(23),ch=[];const E=GK;for(let z=E.z0;z<=E.z1;z++)for(let x=E.x0;x<=E.x1;x++){const c=(x===E.x0||x===E.x1)&&(z===E.z0||z===E.z1);if(c)continue;const i=L.i(x,z);L.H[i]=1;L.T[i]=ST;if(L.b0){L.b0.H[i]=1;L.b0.T[i]=0}ch.push([x,z])}
  for(const[i,u]of L.dk||[]){L.U.set(i,u);ch.push([i%L.n,(i/L.n)|0])}
  const P=(k,x,z,r=0,o={})=>{if(!L.O.has(L.i(x,z)))put(L,k,x,z,r,o)};P('gook',139,119,0,{lit:1});P('bigpot',139,123);P('table',144,125);P('stool',143,125,1);P('stool',145,125,3);P('table',144,128);P('stool',143,128,1);P('stool',145,128,3);P('pyeong',136,122);P('pole',137,119,0,{lit:1});P('lantern',135,125);P('meju',146,120);P('stybox',136,119,0,{c:'onion'});P('stybox',135,120,1,{c:'onion'});for(const z of[121,122,123,124,126,127])P('rail',147,z,1,{dx:.36});for(const x of[137,138,139,140,141,142])P('rail',x,130,0,{dz:.36});
  L.spots.sign=[142.5,.72+3.28,122.63,0];L.spots.pot=[140.5,124.5];L.spots.boat=L.spots.pierB;L.spots.gook=[142.5,126.5];return ch}
