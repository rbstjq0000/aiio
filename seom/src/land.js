// 섬 한 덩어리. 칸마다 높이, 땅 종류, 물, 놓인 것, 벽을 들고 있다.
// 처음 모습은 씨앗에서 만들어지고, 사람이 바꾼 것만 따로 적어 둔다.
import{clamp,lerp,smooth,fbm,noise,h2,rng,TAU}from'./base.js';
export const LV=.5,Y0=.22,C=16;                 // 한 층 높이, 모래사장 높이, 묶음 한 변
export const DAY=32*60e3;                       // 섬의 하루는 32분
/* 섬마다 시계가 조금씩 다르다. 맨 처음 들어온 때가 아침이 되게 민다 */
export const CL={z:0};
export const dayOf=now=>Math.floor((now+CL.z)/DAY);
export const yOf=h=>h*LV+Y0;
/* 땅 종류 */
export const G={GRASS:0,SAND:1,DIRT:2,STONE:3,PLANK:4,BRICK:5,SOIL:6,ROCK:7,SNOW:8,TILE:9,MOSS:10,RED:11,CLAY:12,BED:13,GLASS:14};
export const SOFT=t=>t===1||t===13;
/* 바닥에 까는 것. 풀밭 위에 얹힌다 */
export const PAVE=new Set([2,3,4,5,6,9]);

export class Land{
  constructor(n,seed,theme='home'){this.n=n;this.seed=seed;this.theme=theme;const m=n*n;
    this.H=new Int8Array(m);this.T=new Uint8Array(m);this.W=new Uint8Array(m);this.Z=new Uint8Array(m);
    this.O=new Map();      // 칸 → 놓인 것 {k,r,v,s,...}
    this.B=new Map();      // 칸 → 벽 {m,f}
    this.F=new Map();      // 칸 → 큰 물건이 차지한 칸이면 주인 칸
    this.U=new Map();this.UF=new Map();   // 바닥에 깔리는 것 (깔개, 무대, 대문)
    this.spots={};         // 이름 붙은 자리
    this.b0=null}
  i(x,z){return z*this.n+x}
  x(i){return i%this.n}
  z(i){return(i/this.n)|0}
  in(x,z){return x>=0&&z>=0&&x<this.n&&z<this.n}
  h(x,z){return this.in(x,z)?this.H[z*this.n+x]:-4}
  t(x,z){return this.in(x,z)?this.T[z*this.n+x]:G.BED}
  w(x,z){return this.in(x,z)?this.W[z*this.n+x]:0}
  /* 발이 닿는 높이. 물 칸은 바닥 */
  top(x,z){const h=this.h(x,z);return yOf(h)-(this.w(x,z)?.62:0)}
  /* 물 높이. 없으면 -99 */
  water(x,z){if(this.w(x,z))return yOf(this.h(x,z))-.15;return this.h(x,z)<0?0:-99}
  /* 모래와 바다 밑은 매끈하게 이어진다. 둘레 아홉 칸을 섞은 높이 */
  so(x,z){const h=this.h(x,z);if(SOFT(this.t(x,z))&&!this.w(x,z))return yOf(h);let s=0,n=0;for(let a=-1;a<=1;a++)for(let b=-1;b<=1;b++)if(SOFT(this.t(x+a,z+b))&&!this.w(x+a,z+b)){s+=yOf(this.h(x+a,z+b));n++}return n?s/n:yOf(h)}
  sy(px,pz){const x=Math.floor(px),z=Math.floor(pz),u=px-x-.5,v=pz-z-.5,wx=[.5*(.5-u)**2,.75-u*u,.5*(.5+u)**2],wz=[.5*(.5-v)**2,.75-v*v,.5*(.5+v)**2];let s=0;for(let b=0;b<3;b++)for(let a=0;a<3;a++)s+=this.so(x+a-1,z+b-1)*wx[a]*wz[b];return s}
  /* 아무 자리의 땅 높이 */
  y(px,pz){const x=Math.floor(px),z=Math.floor(pz);return SOFT(this.t(x,z))&&!this.w(x,z)?this.sy(px,pz):this.top(x,z)}
  seal(){this.b0={H:this.H.slice(),T:this.T.slice(),W:this.W.slice(),O:new Map(this.O),F:new Map(this.F),U:new Map(this.U)};return this}
}

/* 층이 지저분하지 않게 외톨이 칸을 둘레에 맞춘다 */
function tidy(L,k=3){const n=L.n,q=new Int8Array(n*n);for(let e=0;e<k;e++){q.set(L.H);for(let z=1;z<n-1;z++)for(let x=1;x<n-1;x++){const i=z*n+x,h=q[i];let up=0,dn=0,hi=99,lo=-99;for(const[a,b]of[[1,0],[-1,0],[0,1],[0,-1]]){const o=q[i+a+b*n];if(o>h){up++;hi=Math.min(hi,o)}if(o<h){dn++;lo=Math.max(lo,o)}}if(up>=3)L.H[i]=hi;else if(dn>=3)L.H[i]=lo}}}
/* 물길 하나. pts 를 부드럽게 이어 판다 */
function stream(L,pts,wid,s){const n=L.n;let lv=99;const P=[];for(let i=0;i<pts.length-1;i++){const a=pts[Math.max(0,i-1)],b=pts[i],c=pts[i+1],d=pts[Math.min(pts.length-1,i+2)],k=Math.ceil(Math.hypot(c[0]-b[0],c[1]-b[1])*2);for(let j=0;j<k;j++){const t=j/k,t2=t*t,t3=t2*t,f=q=>.5*((2*b[q])+(-a[q]+c[q])*t+(2*a[q]-5*b[q]+4*c[q]-d[q])*t2+(-a[q]+3*b[q]-3*c[q]+d[q])*t3);P.push([f(0)+noise(i*3+t*3,s,7)*1.1,f(1)+noise(s,i*3+t*3,9)*1.1])}}
  const mark=new Map();for(const[x,z]of P){const cx=Math.round(x),cz=Math.round(z);if(L.h(cx,cz)<0)break;lv=Math.min(lv,Math.max(1,L.h(cx,cz)));for(let a=-wid;a<=wid;a++)for(let b=-wid;b<=wid;b++){if(Math.hypot(a+cx-x,b+cz-z)>wid*.62+.25)continue;const i=L.i(cx+a,cz+b);if(!mark.has(i)||mark.get(i)>lv)mark.set(i,lv)}}
  for(const[i,v]of mark){const x=L.x(i),z=L.z(i);if(L.H[i]<0)continue;if(L.H[i]===0&&L.T[i]===1){L.H[i]=-1;L.T[i]=13;continue}L.H[i]=v;L.W[i]=1;L.T[i]=0;L.Z[i]=9}
  // 물가 둑이 물보다 낮지 않게
  for(const[i,v]of mark)if(L.W[i])for(let a=-1;a<=1;a++)for(let b=-1;b<=1;b++){const j=i+a+b*n;if(!L.W[j]&&L.H[j]<v&&!mark.has(j)){const q=[1,-1,n,-n].some(d=>L.W[j+d]&&L.H[j+d]<v);if(!q&&L.H[j]>=0){L.H[j]=v;if(L.T[j]===1)L.T[j]=0}}}
  return P}

/* ───────── 우리 섬 ───────── */
export function home(seed){const n=160,L=new Land(n,seed,'home'),c=n/2,R=rng(seed),o=[R()*90,R()*90];
  const S=new Float32Array(n*n);
  for(let z=0;z<n;z++)for(let x=0;x<n;x++){const i=z*n+x,dx=(x+.5-c)/66,dz=(z+.5-c)/62,r=Math.hypot(dx,dz),w=fbm(x*.021+o[0],z*.021+o[1],4,3)*.62+Math.sin(Math.atan2(dz,dx)*3+o[0])*.035;const s=S[i]=1-Math.pow(r,1.35)+w*.52;
    if(s<=0){L.H[i]=-1-Math.min(3,Math.floor(-s*15));L.T[i]=13;continue}
    const back=clamp((-dx-dz)*.9+.1),bw=lerp(.115,.028,back)*(1+noise(x*.06,z*.06,8)*.7);
    if(s<bw){L.H[i]=0;L.T[i]=1;continue}
    // 뒤쪽 큰 언덕, 오른쪽 바위 언덕, 왼쪽 아래 낮은 숲 언덕
    const nn=fbm(x*.034+o[1],z*.034+o[0],3,5),A=Math.max(0,1.12-Math.hypot((dx+.34)/.56,(dz+.40)/.50)+nn*.55),B=Math.max(0,.92-Math.hypot((dx-.50)/.33,(dz+.22)/.36)+nn*.5),D=Math.max(0,.8-Math.hypot((dx+.50)/.34,(dz-.36)/.30)+nn*.45);
    const edge=clamp((s-bw)*9),v=Math.max(Math.pow(A,1.15)*8.6,B*5.0,D*3.4)*edge;
    // 넓은 단을 두 층씩 쌓고, 군데군데 한 층짜리 비탈을 남겨 걸어 오른다
    const path=noise(x*.037+5,z*.037,17)+noise(x*.09,z*.09,18)*.35>.16;let h=1+(path?Math.floor(v):2*Math.floor(v/2+.12));
    L.H[i]=clamp(h,1,9);L.T[i]=0;L.Z[i]=A>.18?1:B>.12?2:D>.08?3:0}
  tidy(L,3);
  // 넓고 판판한 들
  for(let z=0;z<n;z++)for(let x=0;x<n;x++){const i=z*n+x;if(L.H[i]>=1&&L.H[i]<=2&&Math.hypot((x-c-6)/27,(z-c-10)/22)<1+noise(x*.08,z*.08,4)*.18){L.H[i]=1;L.Z[i]=0}}
  // 언덕 샘에서 바다까지
  const top=[c-24,c-30];stream(L,[[top[0]-3,top[1]-2],[top[0]+2,top[1]+5],[c-17,c-14],[c-20,c-1],[c-12,c+9],[c-15,c+22],[c-6,c+34],[c-9,c+48],[c-4,c+66],[c,c+79]],2,seed%97);
  // 샘과 못
  const pond=(px,pz,a,b,lv)=>{for(let z=Math.floor(pz-b-2);z<=pz+b+2;z++)for(let x=Math.floor(px-a-2);x<=px+a+2;x++){const q=Math.hypot((x-px)/a,(z-pz)/b)+noise(x*.3,z*.3,6)*.16;const i=L.i(x,z);if(L.H[i]<0)continue;if(q<1){L.H[i]=lv;L.W[i]=1;L.T[i]=0}else if(q<1.45&&!L.W[i]&&L.H[i]!==lv&&Math.abs(L.H[i]-lv)<3)L.H[i]=lv}};
  pond(top[0]-4,top[1]-3,3.6,3.0,L.h(Math.round(top[0]+1),Math.round(top[1]+3)));pond(c-14,c+15,4.6,3.6,1);
  tidyWater(L);
  // 땅 종류: 바위 언덕, 언덕 꼭대기 이끼, 물가 진흙
  for(let z=0;z<n;z++)for(let x=0;x<n;x++){const i=z*n+x;if(L.H[i]<1||L.W[i])continue;const q=noise(x*.13,z*.13,14);if(L.Z[i]===2&&q>-.12)L.T[i]=7;else if(L.Z[i]===1&&L.H[i]>=6&&q>.05)L.T[i]=10}
  L.S=S;L.spots.start=shore(L,1,1);L.spots.dock=L.spots.start;grow(L,R);camp(L);return L.seal()}
/* 처음 내린 자리: 텐트 둘, 모닥불, 부서진 배, 나루 */
function camp(L){const[sx,sz]=L.spots.start,n=L.n;let bx=sx,bz=sz;for(let k=0;k<40;k++){const x=sx-k,z=sz-k;if(L.in(x,z)&&L.h(x,z)>=1&&L.t(x,z)===0){bx=x-4;bz=z-4;break}}
  const f=(x,z)=>Math.hypot((x-bx)/8.5,(z-bz)/8.5)+noise(x*.2,z*.2,3)*.12;for(let z=bz-10;z<=bz+10;z++)for(let x=bx-10;x<=bx+10;x++){if(!L.in(x,z)||f(x,z)>1)continue;const i=L.i(x,z);if(L.H[i]<1||L.W[i]||L.T[i]===1)continue;L.H[i]=1;L.T[i]=0;const o=L.O.get(i);if(o&&!isPick(o.k))L.O.delete(i)}
  const big=(k,x,z,w,h,o={})=>{for(let b=0;b<h;b++)for(let a=0;a<w;a++){const i=L.i(x+a,z+b);L.H[i]=1;L.T[i]=0;L.O.delete(i);if(a||b)L.F.set(i,L.i(x,z))}L.O.set(L.i(x,z),{k,r:0,...o})};
  big('tent',bx-5,bz-4,3,3,{r:1});big('tent',bx+1,bz-6,3,3,{r:0});big('fire',bx,bz,1,1);big('notep',bx+3,bz-1,1,1,{first:1});big('board',bx-4,bz+2,2,1,{r:1});L.F.delete(L.i(bx-3,bz+2));L.F.set(L.i(bx-4,bz+3),L.i(bx-4,bz+2));L.O.delete(L.i(bx-4,bz+3));big('laundry',bx-2,bz-7,2,1);
  for(const[a,b]of[[1,1],[-1,1]])big('stool',bx+a,bz+b,1,1);L.spots.camp=[bx,bz];L.spots.note=[bx+3,bz-1];
  // 나루: 바다가 가까운 쪽으로 여섯 칸
  let best=null;for(const[dx,dz]of[[1,0],[0,1]])for(let s=-9;s<=9;s++){const x0=sx+(dz?s:0),z0=sz+(dx?s:0);let k=0;while(k<24&&L.in(x0+dx*k,z0+dz*k)&&L.h(x0+dx*k,z0+dz*k)>=0)k++;let d=k;while(d<k+9&&L.h(x0+dx*d,z0+dz*d)>-3)d++;const q=(d-k)*2+Math.abs(s)*.5+k*.2+(L.w(x0,z0)||L.h(x0,z0)<0?50:0);if(!best||q<best.q)best={q,x:x0+dx*(k-1),z:z0+dz*(k-1),dx,dz,n:Math.max(6,d-k+2)}}
  const D=[];for(let k=0;k<best.n;k++){const x=best.x+best.dx*k,z=best.z+best.dz*k;if(!L.in(x,z))break;const i=L.i(x,z);L.U.set(i,{k:'dockp',r:best.dx?1:0,y:.44});L.O.delete(i);D.push([x,z])}{const e=D[D.length-1];L.U.get(L.i(e[0],e[1])).e=1}L.spots.pier=D;L.spots.pdir=[best.dx,best.dz];const e=D[D.length-1];L.spots.boat=best.dx?[e[0]-.6,e[1]+2.1,Math.PI/2]:[e[0]+2.1,e[1]-.6,0]}
/* 물 칸 둘레 높이 맞추기: 물보다 낮은 둑은 돋운다 */
function tidyWater(L){const n=L.n;for(let e=0;e<2;e++)for(let z=1;z<n-1;z++)for(let x=1;x<n-1;x++){const i=z*n+x;if(!L.W[i])continue;for(const d of[1,-1,n,-n]){const j=i+d;if(!L.W[j]&&L.H[j]<L.H[i]&&L.H[j]>=0){let dn=0;for(const k of[1,-1,n,-n])if(L.W[j+k]&&L.H[j+k]<L.H[i])dn++;if(!dn)L.H[j]=L.H[i]}}}}
/* 어느 쪽 바닷가에서 가장 바깥 모래밭 */
export function shore(L,dx,dz){const n=L.n,c=n/2;let best=null,bq=-1e9;for(let z=2;z<n-2;z++)for(let x=2;x<n-2;x++){if(L.h(x,z)!==0||L.w(x,z))continue;let sea=0;for(let a=-2;a<=2;a++)for(let b=-2;b<=2;b++)if(L.h(x+a,z+b)<0)sea++;if(sea<4||sea>13)continue;const q=-Math.abs((x-c)*dz-(z-c)*dx)+((x-c)*dx+(z-c)*dz)*.35;if(q>bq){bq=q;best=[x,z]}}return best||[c|0,c|0]}

/* 나무와 돌, 줍는 것들 심기 */
const PICK={twig:.75,pebble:.7,shell:.65,mush:.6,herb:.6,berry:.7,coconut:.5};
export const isPick=k=>k in PICK;
function grow(L,R){const n=L.n,used=new Uint8Array(n*n),near=(x,z,r)=>{for(let a=-r;a<=r;a++)for(let b=-r;b<=r;b++)if(L.in(x+a,z+b)&&used[L.i(x+a,z+b)]&&Math.hypot(a,b)<=r+.1)return true;return false};
  const [sx,sz]=L.spots.start,flat=(x,z)=>{const h=L.h(x,z);return h>=0&&!L.w(x,z)&&[[1,0],[-1,0],[0,1],[0,-1]].every(([a,b])=>L.h(x+a,z+b)===h&&!L.w(x+a,z+b))};
  const put=(x,z,k,o={})=>{const i=L.i(x,z);L.O.set(i,{k,r:o.r??Math.floor(R()*4),v:o.v??Math.floor(R()*4),s:o.s??(.88+R()*.26),dx:o.dx??(R()-.5)*.3,dz:o.dz??(R()-.5)*.3,nat:1});used[i]=1};
  const order=[];for(let i=0;i<n*n;i++)if(L.H[i]>=0&&!L.W[i])order.push(i);for(let i=order.length-1;i>0;i--){const j=Math.floor(R()*(i+1));[order[i],order[j]]=[order[j],order[i]]}
  // 큰 나무
  for(const i of order){const x=L.x(i),z=L.z(i),h=L.H[i],t=L.T[i],Z=L.Z[i];if(!flat(x,z)||Math.hypot(x-sx,z-sz)<9)continue;const d=fbm(x*.05+31,z*.05,3,21),g=fbm(x*.045,z*.045+77,2,33),mid=Math.hypot(x-n/2-6,z-n/2-10);
    if(t===1){if(d>.02&&R()<.30&&!near(x,z,4))put(x,z,'palm');continue}
    let p=0,k='oak',gap=2;if(Z===1){p=.20+d*1.1;k=h>=5?'pine':g>.12?'pine':'oak'}else if(Z===3){p=.42+d*.9;k=g>.1?'maple':'oak'}else if(Z===2){p=.05;k='pine';gap=3}else{p=(mid<20?.008:.05)+Math.max(0,d-.12)*1.4;k=g>.26?'cherry':g<-.26?'birch':'oak';gap=mid<22?5:2}
    if(R()<p&&!near(x,z,gap))put(x,z,k)}
  // 대숲과 과일나무는 한데 모아서
  const patch=(k,cnt,rad,gap,ok)=>{for(let q=0;q<200;q++){const i=order[Math.floor(R()*order.length)],x=L.x(i),z=L.z(i);if(!ok(x,z,L.H[i],L.T[i],L.Z[i]))continue;let made=0;for(let e=0;e<cnt*14&&made<cnt;e++){const a=R()*TAU,r=Math.sqrt(R())*rad,X=Math.round(x+Math.cos(a)*r),Zz=Math.round(z+Math.sin(a)*r);if(L.in(X,Zz)&&L.h(X,Zz)>=1&&!L.w(X,Zz)&&L.t(X,Zz)!==1&&flat(X,Zz)&&!near(X,Zz,gap)){put(X,Zz,k);made++}}if(made>cnt*.5)return[x,z]}return null};
  const mid=(x,z)=>Math.hypot(x-n/2-6,z-n/2-10),far=(x,z)=>Math.hypot(x-sx,z-sz)>12;
  L.spots.bamboo=patch('bamboo',46,5.5,1,(x,z,h,t,Z)=>t===0&&Z===1&&h<=4&&far(x,z));for(const k of['persimmon','apple','peach'])L.spots[k]=patch(k,4,5,3,(x,z,h,t,Z)=>t===0&&Z===0&&mid(x,z)>17&&far(x,z));
  // 바위
  const N0=order.filter(i=>L.Z[i]===2||L.T[i]===7),N1=order.filter(i=>L.T[i]===0);const rocks=(k,cnt,src,gap)=>{let m=0;for(let e=0;e<cnt*40&&m<cnt;e++){const i=src[Math.floor(R()*src.length)];if(i==null)break;const x=L.x(i),z=L.z(i);if(!used[i]&&flat(x,z)&&!near(x,z,gap)&&far(x,z)){put(x,z,k);m++}}};
  rocks('rock',34,N0,2);rocks('copper',12,N0,2);rocks('iron',7,N0.filter(i=>L.H[i]>=3),2);rocks('rock',26,N1.filter(i=>mid(L.x(i),L.z(i))>14),3);
  // 덤불, 진흙, 갈대
  const wet=order.filter(i=>[1,-1,n,-n].some(d=>L.W[i+d]));rocks('claypit',9,wet.length?wet:N1,2);for(const i of wet)if(!used[i]&&R()<.16)put(L.x(i),L.z(i),'reed',{});
  rocks('bush',46,N1,2);rocks('grass',150,N1,1);
  // 줍는 것: 나무 곁에 나뭇가지, 바닷가에 조개, 숲에 버섯
  for(const i of order){if(used[i])continue;const x=L.x(i),z=L.z(i),t=L.T[i],Z=L.Z[i],e=R(),tree=near(x,z,2);if(t===1){if(e<.035)put(x,z,'shell');else if(e<.05)put(x,z,'pebble');else if(e<.062)put(x,z,'twig');continue}if(e<(tree?.034:.006))put(x,z,'twig');else if(e<(tree?.044:.017))put(x,z,'pebble');else if((Z===1||Z===3)&&tree&&e<.075)put(x,z,'mush');else if(Z===0&&e<.024)put(x,z,'herb')}
  // 처음 내린 자리 둘레에는 꼭 있게
  let k=0;for(let r=4;r<17&&k<20;r++)for(let a=0;a<5&&k<20;a++){const x=Math.round(sx-6+Math.cos(a*1.257+r*2.4)*r),z=Math.round(sz-6+Math.sin(a*1.257+r*2.4)*r);if(!L.in(x,z))continue;const i=L.i(x,z);if(L.h(x,z)>=0&&!L.w(x,z)&&!used[i]&&!near(x,z,1)){put(x,z,k%3===2?'pebble':'twig');k++}}
  // 첫날 국거리도
  k=0;for(let r=7;r<20&&k<10;r++)for(let a=0;a<4&&k<10;a++){const x=Math.round(sx-9+Math.cos(a*1.571+r*1.7)*r),z=Math.round(sz-9+Math.sin(a*1.571+r*1.7)*r);if(!L.in(x,z))continue;const i=L.i(x,z);if(L.h(x,z)===1&&L.T[i]===0&&!L.w(x,z)&&!used[i]&&!near(x,z,1)&&Math.hypot(x-sx+8,z-sz+8)>5){put(x,z,k%2?'herb':'mush');k++}}}
