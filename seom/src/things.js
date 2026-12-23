// 놓인 살림을 그리는 규칙. 몇 칸을 차지하는지, 어디가 앞인지, 불빛은 어딘지
import T from'./three.js';import{place}from'./pool.js';import{INST}from'./world.js';import{IT,CROP}from'./data.js';import{h2}from'./base.js';import{yOf}from'./land.js';import{NODE,back,grown,MIN}from'./live.js';import{G}from'./g.js';import{Mold}from'./gfx.js';import{LIB,NOCAST}from'./world.js';
export const size=(k,r=0)=>{const t=IT[k],w=t?.w||1,h=t?.h||1;return r&1?[h,w]:[w,h]};
/* 차지하는 칸 모두. 첫 칸이 주인 */
export const cells=(k,r,x,z)=>{const[w,h]=size(k,r),o=[];for(let b=0;b<h;b++)for(let a=0;a<w;a++)o.push([x+a,z+b]);return o};
/* 앞쪽 방향 */
export const FR=[[0,1],[1,0],[0,-1],[-1,0]];
export const midOf=(k,r,x,z)=>{const[w,h]=size(k,r);return[x+w/2,z+h/2]};
const turn=(r,a,b)=>r===0?[a,b]:r===1?[b,-a]:r===2?[-a,-b]:[-b,a];
export const baseY=(L,x,z,k)=>L.top(x,z)+(L.U.get(L.UF.get(L.i(x,z))??L.i(x,z))?.k==='stage'&&k!=='stage'?.25:0);
const draw=(W,o,x,z,add,lit,k=o.k)=>{const L=W.L,r=o.r||0,[cx,cz]=midOf(o.k,r,x,z),y=baseY(L,x,z,o.k),f=W.fx.get(L.i(x,z)),e=add(place(k,cx,y,cz,r*Math.PI/2,1,0));if(f){e.a[0]=f[0];e.a[1]=f[1]}const t=IT[o.k];if(t?.lit&&!(t.use==='junk'))lit.push([cx,y+t.lit[0],cz,t.lit[1],o.k,L.room?.[L.i(x,z)]||0]);return[cx,y,cz,r]};
for(const k in IT)if(IT[k].put&&!INST[k])INST[k]=(o,x,z,add,lit,W)=>{draw(W,o,x,z,add,lit)};
INST.pot=(o,x,z,add,lit,W)=>{const[cx,y,cz]=draw(W,o,x,z,add,lit),s=W.soup?.(W.L.i(x,z));if(s)add(place('soup'+s,cx,y+.6,cz,0,1,0));else add(place('potlid',cx,y+.7,cz,x))};
INST.tub=(o,x,z,add,lit,W)=>{const[cx,y,cz]=draw(W,o,x,z,add,lit);add(place('tubw',cx,y+.52,cz))};
/* 작물. 자란 정도는 시계로 계산한다 */
INST.crop=(o,x,z,add,lit,W)=>{const L=W.L,g=W.grow?W.grow(o,x,z):grown(o,G.now(),W.env?.(x,z));if(g.wet)add(place('wetsoil',x+.5,yOf(L.H[L.i(x,z)])+.125,z+.5,0,1,0));const y=yOf(L.H[L.i(x,z)])+.105,f=W.fx.get(L.i(x,z)),st=g.f<.05?0:g.f<.5?1:g.f<1?2:3,e=add(place(st?`c_${o.c}${st}`:'c_seed',x+.5,y,z+.5,(x*3+z*5)%7,st===0?1:st===1?.62+(g.f-.05)/.45*.42:.86+.2*h2(x,z,4)+(g.f<1?((g.f-.5)/.5)*.22-.1:0)+(o.big?.0:0),0));if(o.big&&st===3){const q=place(`c_${o.c}3`,x+.5,y,z+.5,(x*3+z*5)%7,1.75,0);e.m=q.m}if(f){e.a[0]=f[0];e.a[1]=f[1]}if(CROP[o.c]?.rare&&st===3)lit.push([x+.5,y+.4,z+.5,2.2,'crop',0])};

/* 물 준 흙과 국물 */
const flat=(k,f)=>{LIB[k]=()=>{const m=new Mold();f(m);return m};NOCAST.add(k)};
flat('wetsoil',m=>{const s=new T.Shape(),h=.475,r=.27;s.moveTo(-h+r,-h);s.lineTo(h-r,-h);s.quadraticCurveTo(h,-h,h,-h+r);s.lineTo(h,h-r);s.quadraticCurveTo(h,h,h-r,h);s.lineTo(-h+r,h);s.quadraticCurveTo(-h,h,-h,h-r);s.lineTo(-h,-h+r);s.quadraticCurveTo(-h,-h,-h+r,-h);m.add(new T.ShapeGeometry(s,5).rotateX(-Math.PI/2),{c:'#6a4731'})});
['#e8a84e','#ef6a4a','#fff0d0','#9ac25a','#f0c050','#d89aa8'].forEach((c,j)=>flat('soup'+(j+1),m=>{m.add(new T.CircleGeometry(.385,20).rotateX(-Math.PI/2),{c});for(let i=0;i<7;i++){const a=i*2.4,r=.09+i*.035;m.add(new T.SphereGeometry(1,8,5),{p:[Math.cos(a)*r,.01,Math.sin(a)*r],s:[.06,.035,.05],c:['#fff6e4','#ef7a4a','#7ab84a','#ffe08a'][i%4]})}}));
/* 자라고 베이고 다시 돋는 것들 */
const pose=(o,x,z)=>[x+.5+(o.dx||0),z+.5+(o.dz||0),(o.r||0)*Math.PI/2+(o.v||0)*.7+x];
const VR={oak:['oak','oak2'],bamboo:['bamboo','bamboo2'],rock:['rock','rock2']};export const fullK=o=>{const v=VR[o.k];return v?v[(o.v||0)%v.length]:o.k};
for(const k in NODE)INST[k]=(o,x,z,add,lit,W)=>{const N=NODE[k],now=G.now(),L=W.L,[px,pz,ry]=pose(o,x,z),y=L.y(px,pz),s=o.s||1,t=(h2(x,z,8)-.5)*.14,put=(m,q=s,sy)=>{const e=add(place(m,px,y,pz,ry,q,t,sy)),f=W.fx.get(z*L.n+x);if(f){e.a[0]=f[0];e.a[1]=f[1]}return e};
  if(o.b){const g=(now-o.b)/((N.re||20)*1.2*MIN);if(g<1){if(g<.3)put('sprout',.7+g*1.6);else put(fullK(o),s*(.3+.7*(g-.3)/.7));return}}
  const f=back(o,now);if(N.kind==='tree'){if(f>=1)put(fullK(o));else if(f<.06)put(k==='bamboo'?'sprout':'stump');else if(f<.35)put('sprout',.8+f*1.4);else put(fullK(o),s*(.32+.6*(f-.35)/.65));return}
  if(N.kind==='fruit'){put(k==='palm'?'palm':f>=1?k+'_f':k);return}
  if(N.kind==='rock'){if(f>=1)put(fullK(o));else if(f<.6)put('rubble',.9);else put(fullK(o),s*.55);return}
  if(N.kind==='cut'){if(f>=1)put(k);else put('tuft',.8+f*.5);return}
  put(k,f>=1?s:s*(.45+.3*f))};

/* 나루, 다리, 쪽지와 탐험 섬에 있는 것들. 나루와 다리는 높이가 정해져 있다 */
INST.dockp=(o,x,z,add,lit)=>{const r=(o.r||0)*Math.PI/2;add(place('dockp',x+.5,o.y,z+.5,r,1,0));if(o.e){const f=o.r?[[.5,-.5],[.5,.5]]:[[-.5,.5],[.5,.5]];for(const[a,b]of f)add(place('dockpost',x+.5+a*.98,o.y,z+.5+b*.98,a*3+b,1,0))}};
INST.bridge=(o,x,z,add)=>{const e=add(place('bridge',x+.5,o.y,z+.5,(o.r||0)*Math.PI/2,1,0));if(o.a)e.a[0]=o.a};
const solo=(k,f)=>{INST[k]=(o,x,z,add,lit,W)=>{const L=W.L,i=L.i(x,z),fx=W.fx.get(i),m=f?f(o,W,i):k;if(!m)return;const e=add(place(m,x+.5+(o.dx||0),L.top(x,z),z+.5+(o.dz||0),(o.r||0)*Math.PI/2+(o.a||0),o.s||1,0));if(fx){e.a[0]=fx[0];e.a[1]=fx[1]}if(o.lit)lit.push([x+.5,L.top(x,z)+1,z+.5,5.5,'lantern',0])}};
for(const k of['notep','pillar','pillar2','snowman','hole','bottle'])solo(k);
solo('digspot');solo('stakes');solo('oldlamp',o=>'lantern');solo('relic_box',(o,W)=>W.boxOpen?'relic_open':'relic_box');solo('plate',(o,W,i)=>W.plateOn?.(i)?'plateon':'plate');
INST.sdoor=(o,x,z,add,lit,W)=>{const L=W.L,y=L.top(x,z),r=(o.r||0)*Math.PI/2;add(place('sdoor',x+.5,y,z+.5,r,1,0))};
