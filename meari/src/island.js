// 섬의 생김새. x는 서→동, z는 북→남, 단위는 미터. 높이 0이 바다.
import{clamp,lerp,smooth,noise,fbm,ridge,smax,h2}from'./base.js';
export const HALF=2048;
/* 지역: 이름, 가운데, 반지름, 기울기, 색 */
export const REG=[
 {id:'port', n:'노을나루',   sub:'배가 드나드는 해 지는 항구',      c:[-1190,40],  r:[330,330],a:0,   g:['#a3ad5a','#c9b163'],cl:'#b46a55',sd:'#f1d2a0',pa:'#dfae86'},
 {id:'breath',n:'하얀숨 고원',sub:'땅이 숨을 쉬는 하얀 계단',        c:[-800,-262], r:[340,215],a:0,   g:['#efe9da','#a9d2c4'],cl:'#cbb7a4',sd:'#efe6d6',pa:'#c7ad93'},
 {id:'eye',  n:'감은눈 호수', sub:'한 번도 물결치지 않은 둥근 호수',  c:[-820,150],  r:[215,185],a:0,   g:['#84b48c','#a9c79b'],cl:'#7f9296',sd:'#dfe3cf',pa:'#cbb995'},
 {id:'ridge',n:'흰등마루',   sub:'구름보다 높은 눈의 등줄기',        c:[150,-292],  r:[650,225],a:0,   g:['#f0f5fb','#d3e0ef'],cl:'#7183a3',sd:'#dfe6ee',pa:'#bcc6d6'},
 {id:'heart',n:'두근숲',     sub:'나무뿌리 밑에서 북소리가 나는 숲',  c:[-205,95],   r:[415,240],a:0,   g:['#679c50','#4b8c58'],cl:'#645a52',sd:'#c9b98c',pa:'#b0905f'},
 {id:'mirror',n:'거울배미',  sub:'하늘이 두 개인 얕은 물의 땅',      c:[420,195],   r:[375,215],a:0,   g:['#95ba6c','#6faa84'],cl:'#80805c',sd:'#d9d2a3',pa:'#cdbd8c'},
 {id:'wind', n:'바람나래',   sub:'바람이 지나갈 때마다 풍금이 되는 언덕',c:[-275,735],r:[225,410],a:.12,g:['#93c25a','#dcd873'],cl:'#cdb48e',sd:'#f3e3b4',pa:'#e8cf9f'},
 {id:'sand', n:'노래모래',   sub:'해가 기울면 모래가 우는 붉은 땅',   c:[965,-35],   r:[385,235],a:0,   g:['#f2bd7c','#e79c64'],cl:'#c2553c',sd:'#f7d9a4',pa:'#fae0b0'},
 {id:'star', n:'별꼬리 곶',  sub:'낮에도 별이 지지 않는 벼랑',       c:[1440,-345], r:[345,240],a:-.5, g:['#868cb8','#ab9fd2'],cl:'#41416f',sd:'#b9b4dc',pa:'#bfb2e0'},
 {id:'coral',n:'산호꼬리',   sub:'물빛이 가장 맑은 끝자락',          c:[1430,285],  r:[345,235],a:.5,  g:['#a9cf72','#6fbf8c'],cl:'#f0a08c',sd:'#fdf0cf',pa:'#fff2d6'}];
export const RI=Object.fromEntries(REG.map((r,i)=>[r.id,i]));
for(const r of REG){r.cs=Math.round(Math.cos(r.a)*1e6)/1e6;r.sn=Math.round(Math.sin(r.a)*1e6)/1e6}
const el=(x,z,cx,cz,rx,rz,cs,sn)=>{const dx=x-cx,dz=z-cz,u=(dx*cs+dz*sn)/rx,v=(-dx*sn+dz*cs)/rz,q=Math.sqrt(u*u+v*v);return(1-q)*Math.min(rx,rz)};
const C5=.877583,S5=.479426;
/* 안쪽으로 얼마나 들어왔나(미터쯤). 음수는 바다. 머리, 몸통, 꼬리자루, 두 꼬리, 지느러미 */
export function inland(x,z){
  const wx=x+noise(x*.0045,z*.0045,3)*46+noise(x*.016,z*.016,5)*13,wz=z+noise(x*.0045,z*.0045,4)*46+noise(x*.016,z*.016,6)*13;
  let d=el(wx,wz,-800,-25,790,545,1,0);
  d=smax(d,el(wx,wz,40,-55,900,470,1,0),90);
  d=smax(d,el(wx,wz,930,-35,540,232,1,0),110);
  d=smax(d,el(wx,wz,1430,-335,385,195,C5,-S5),70);
  d=smax(d,el(wx,wz,1430,275,385,195,C5,S5),70);
  d=smax(d,el(wx,wz,-280,700,205,430,.992809,.119712),80);
  // 입: 머리 서쪽을 비스듬히 파낸 만
  const m=el(wx,wz,-1530,215,400,105,.985,.173);
  d=Math.min(d,-m*1.15);
  return d}
/* 지역 가중치. 결과를 W에 채우고 가장 큰 번호를 돌려준다 */
const W=new Float64Array(REG.length);
export function weights(x,z,out=W){let s=0,b=0,bv=-1;const wx=x+noise(x*.011,z*.011,41)*34,wz=z+noise(x*.011,z*.011,42)*34;
  for(let i=0;i<REG.length;i++){const r=REG[i],dx=wx-r.c[0],dz=wz-r.c[1],u=(dx*r.cs+dz*r.sn)/r.r[0],v=(-dx*r.sn+dz*r.cs)/r.r[1],q=u*u+v*v;let w=1/(1+q*q*q*6);w*=w*w;out[i]=w;s+=w;if(w>bv){bv=w;b=i}}
  s=1/s;for(let i=0;i<REG.length;i++){out[i]*=s;if(out[i]<.012)out[i]=0}return b}
const terr=(h,st,k)=>{const q=h/st,f=Math.floor(q),t=q-f;return(f+smooth(.5-k,.5+k,t))*st};
/* 지역별 땅 모양 */
const SHAPE=[
 (x,z,d)=>{const b=2+Math.min(d,260)*.085;return terr(b,6,.2)+noise(x*.02,z*.02,60)*.8},
 (x,z,d)=>{const p=smooth(20,120,d);const q=Math.hypot(x+800,z+272);let h=18+92*p+fbm(x*.006,z*.006,3,61)*16;h=terr(h,7.5,.16);const cr=smooth(78,40,q);return lerp(h,101-26*smooth(44,26,q),cr)},
 (x,z,d)=>{const q=Math.hypot(x+845,z-150);const rim=9+smooth(60,150,q)*13+fbm(x*.01,z*.01,3,62)*6;return lerp(-9,rim,smooth(66,98,q+noise(x*.03,z*.03,8)*2))},
 (x,z,d)=>{const e=smooth(0,150,d),cx=clamp(1-Math.abs(x-150)/620),r=ridge(x*.0034,z*.0044,5,63),k=clamp(1-Math.abs(z+300)/215);return 16+e*(60*k+r*250*(.35+.65*k)*(.45+.55*Math.sqrt(cx)))},
 (x,z,d)=>{const q=Math.hypot(x+205,z-95);return 12+Math.min(d,200)*.09+fbm(x*.0075,z*.0075,4,64)*22+smooth(130,20,q)*16},
 (x,z,d)=>{const n=fbm(x*.0085,z*.0085,3,65);const isl=smooth(-.02,.2,n+noise(x*.026,z*.026,66)*.16);return lerp(-2.6,3.4+Math.max(0,n)*18,isl)*smooth(0,60,d)+1.5*(1-smooth(0,60,d))},
 (x,z,d)=>{const h=8+Math.min(d,150)*.16+(noise(x*.0085,z*.0075,67)+.3)*24+noise(x*.021,z*.02,68)*5;return Math.max(2.4,h)},
 (x,z,d)=>{const du=x*.8+z*.6,wv=noise(x*.004,z*.004,69)*4;let s=((du*.0145+wv)%1+1)%1;s=s<.72?s/.72:(1-s)/.28;const dn=6+s*s*13+noise(x*.006,z*.006,70)*7;const ms=smooth(.06,.34,fbm(x*.0052,z*.0052,3,71)+smooth(20,-190,z)*.32);return lerp(dn,terr(26+ms*48+noise(x*.02,z*.02,72)*3,9,.14),ms)*smooth(-10,60,d)+1.4*(1-smooth(-10,60,d))},
 (x,z,d)=>{const p=smooth(16,52,d);return 5+p*(56+fbm(x*.008,z*.008,3,73)*26)+terr(smooth(60,140,d)*20,5,.18)},
 (x,z,d)=>{const n=fbm(x*.011,z*.011,3,74);return 1.4+Math.max(0,Math.min(d,120)*.055+n*14)}];
const lakes=[[-845,150,70],[905,72,34]]; // 감은눈 호수, 노래모래 샘
export function rawH(x,z){
  const d=inland(x,z);if(d<-140)return-22;
  const b=weights(x,z);let h=0;
  for(let i=0;i<REG.length;i++)if(W[i]>0)h+=W[i]*SHAPE[i](x,z,d);
  const q=Math.hypot(x-905,z-72);if(q<90)h=lerp(-4.5,h,smooth(26,74,q));
  // 물가: 벼랑인 곳과 모래톱인 곳
  const cliff=clamp(noise(x*.006,z*.006,80)*1.6+.35)*(W[RI.coral]>.4||W[RI.mirror]>.4||W[RI.port]>.35?.1:1),wd=lerp(58,16,cliff);
  const k=smooth(-4,wd,d);h=lerp(Math.min(h,1.1+Math.max(d,0)*.045),h,k*k);
  if(d<6)h=Math.min(h,lerp(-20,1.1,smooth(-120,6,d)));
  return h}
/* 길과 터: 만들 때 한 번 재서 격자에 넣어 둔다 */
export const ROADS=[
 ['P',[-1250,128],[-1200,108],[-1130,92],[-1050,86],[-966,84],[-905,60]],
 ['P',[-1250,128],[-1192,176],[-1166,250],[-1188,322],[-1262,352],[-1340,364],[-1392,368]],
 ['P',[-905,60],[-838,52],[-756,66],[-690,110],[-600,128],[-500,96],[-400,112],[-300,138],[-205,150]],
 ['P',[-205,150],[-96,150],[20,120],[120,150],[220,176],[318,170],[410,196],[520,186],[620,150],[720,92],[800,30],[880,12]],
 ['P',[880,12],[968,-8],[1060,-20],[1150,-70],[1236,-150],[1320,-236],[1420,-318]],
 ['P',[1060,-20],[1130,40],[1210,120],[1300,204],[1410,262]],
 ['P',[-300,138],[-300,230],[-262,330],[-290,430],[-262,540],[-300,650],[-268,760],[-306,880],[-282,985]],
 ['P',[-905,60],[-930,-20],[-880,-80],[-944,-130],[-872,-172],[-800,-190]],
 ['P',[-800,-190],[-700,-212],[-600,-190],[-500,-220],[-420,-180]],
 ['P',[120,150],[150,70],[92,0],[176,-60],[110,-120],[196,-168],[140,-216]]];
export const PADS=[ // x, z, 반지름, 높이(없으면 그 자리 높이)
 [-1250,128,46,4],[-1392,368,15,5.5],[-905,60,20],[-205,150,30],[-205,95,30],[318,170,26,3.4],[-268,760,30],[-306,900,20],[880,12,26],[1410,-306,30],[1410,262,26,3],[-800,-190,26],[140,-216,20],[-845,150,16,3.2]];
const cell=48,seg=new Map(),pads=[];const key=(i,j)=>i*4096+j;
{const S=[];for(const[,...p]of ROADS){const P=[];for(let i=0;i<p.length-1;i++){const a=p[Math.max(0,i-1)],b=p[i],c=p[i+1],e=p[Math.min(p.length-1,i+2)],n=Math.max(2,Math.ceil(Math.hypot(c[0]-b[0],c[1]-b[1])/11));for(let k=0;k<n;k++){const t=k/n,t2=t*t,t3=t2*t;const f=(q)=>.5*(2*b[q]+(c[q]-a[q])*t+(2*a[q]-5*b[q]+4*c[q]-e[q])*t2+(3*b[q]-a[q]-3*c[q]+e[q])*t3);P.push([f(0),f(1)])}}P.push(p[p.length-1]);
  let H=P.map(q=>Math.max(1.6,rawH(q[0],q[1])));for(let r=0;r<7;r++)H=H.map((h,i)=>(H[Math.max(0,i-1)]+h*2+H[Math.min(H.length-1,i+1)])/4);S.push([P,H])}
 for(const[x,z,r,h]of PADS)pads.push([x,z,r,h??Math.max(2.4,rawH(x,z))]);
 for(const[P,H]of S)for(let i=0;i<P.length;i++)for(const q of pads){const d=Math.hypot(P[i][0]-q[0],P[i][1]-q[1]);if(d<q[2]+48)H[i]=lerp(q[3],H[i],smooth(q[2]*.8,q[2]+48,d))}
 ROADS.length=0;for(const[P,H]of S){ROADS.push(P.map((p,i)=>[p[0],p[1],H[i]]));for(let i=0;i<P.length-1;i++){const s=[P[i][0],P[i][1],P[i+1][0],P[i+1][1],H[i],H[i+1]],x0=Math.floor((Math.min(s[0],s[2])-22+HALF)/cell),x1=Math.floor((Math.max(s[0],s[2])+22+HALF)/cell),z0=Math.floor((Math.min(s[1],s[3])-22+HALF)/cell),z1=Math.floor((Math.max(s[1],s[3])+22+HALF)/cell);for(let a=x0;a<=x1;a++)for(let b=z0;b<=z1;b++){const k=key(a,b);seg.has(k)||seg.set(k,[]);seg.get(k).push(s)}}}}
export const PAD=pads;
/* 길에서 떨어진 거리. rh에는 그 길의 높이 */
let rh=0;export function road(x,z){const L=seg.get(key(Math.floor((x+HALF)/cell),Math.floor((z+HALF)/cell)));if(!L)return 99;let b=99,sw=0,sh=0;for(const s of L){const dx=s[2]-s[0],dz=s[3]-s[1],t=clamp(((x-s[0])*dx+(z-s[1])*dz)/(dx*dx+dz*dz)),d=Math.hypot(x-s[0]-dx*t,z-s[1]-dz*t),w=1/(d*d+2);sw+=w*w;sh+=w*w*(s[4]+(s[5]-s[4])*t);if(d<b)b=d}rh=sh/sw;return b}
export function height(x,z){let h=rawH(x,z);const d=road(x,z);if(d<21)h=lerp(rh,h,smooth(3.2,21,d));for(const p of pads){const dx=x-p[0],dz=z-p[1];if(dx*dx+dz*dz<(p[2]+46)*(p[2]+46)){const q=Math.sqrt(dx*dx+dz*dz);h=lerp(p[3],h,smooth(p[2]*.8,p[2]+46,q))}}return h}
export const slope=(x,z,e=1.5)=>{const a=height(x+e,z)-height(x-e,z),b=height(x,z+e)-height(x,z-e);return Math.sqrt(a*a+b*b)/(2*e)};
export function region(x,z){return weights(x,z)}
/* 땅 색. 바로 앞에 height()를 부른 자리에서만 쓴다. out: 땅색 rgb, 벼랑색 rgb, 길 정도, 물결 잔잔함 */
const hx=c=>[parseInt(c.slice(1,3),16),parseInt(c.slice(3,5),16),parseInt(c.slice(5,7),16)];
const KG=REG.map(r=>[hx(r.g[0]),hx(r.g[1]),hx(r.cl),hx(r.sd),hx(r.pa)]);
export function tint(x,z,h,out){const b=weights(x,z),n=clamp(fbm(x*.011,z*.011,2,90)*.95+.5),n2=noise(x*.07,z*.07,91);let r=0,g=0,bl=0,cr=0,cg=0,cb=0,sr=0,sg=0,sb=0,pr=0,pg=0,pb=0;
  for(let i=0;i<REG.length;i++){const w=W[i];if(!w)continue;const k=KG[i],a=k[0],c=k[1];r+=w*(a[0]+(c[0]-a[0])*n);g+=w*(a[1]+(c[1]-a[1])*n);bl+=w*(a[2]+(c[2]-a[2])*n);cr+=w*k[2][0];cg+=w*k[2][1];cb+=w*k[2][2];sr+=w*k[3][0];sg+=w*k[3][1];sb+=w*k[3][2];pr+=w*k[4][0];pg+=w*k[4][1];pb+=w*k[4][2]}
  const flat=1-W[RI.mirror]*.7-W[RI.ridge]*.6,s=smooth(3+n2,1.5+n2*.6,h)*clamp(flat);r+=(sr-r)*s;g+=(sg-g)*s;bl+=(sb-bl)*s;
  const q=road(x,z),p=smooth(5.2,2.8,q+n2*1.1)*(h>.4?1:0);r+=(pr-r)*p*.86;g+=(pg-g)*p*.86;bl+=(pb-bl)*p*.86;
  out[0]=r;out[1]=g;out[2]=bl;out[3]=cr;out[4]=cg;out[5]=cb;out[6]=Math.max(p,s*.85);out[7]=clamp(W[RI.mirror]*1.3+W[RI.eye]*1.6);out[8]=W[RI.ridge];return b}
export{W};
