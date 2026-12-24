// 골목 땅. 칸마다 높이가 다르고, 비탈과 계단이 있고, 집과 담은 상자로 막는다. 지붕에도 올라선다
import T from'./three.js';import{mat,Mold,propMat}from'./gfx.js';import{clamp,h2,noise}from'./base.js';
export const STEP=.46,VOID=-90;
/* 땅 종류: [윗색, 옆색, 윗무늬, 옆무늬] */
export const KIND={
 cem:['#cfc7b6','#a9a294',12,13],road:['#7f8086','#66676d',15,3],walk:['#c9b9a2','#a99a86',14,3],dirt:['#cda678','#a67f58',11,13],yard:['#d8c3a0','#a9a294',11,13],stair:['#d6cebe','#b9b1a2',12,16],grass:['#a3c46e','#8f8a7c',1,13],
 slab:['#c6c4bc','#b0aca2',12,16],tile:['#bfe0d6','#9fc0b6',10,16],wood:['#c08a55','#94633a',5,5],night:['#8d9097','#6f7278',12,13],room:['#c89a64','#a3774a',5,5]};
const KEY=Object.keys(KIND);
export class Land{
  constructor(w,d){this.w=w;this.d=d;const n=w*d;this.H=new Float32Array(n).fill(VOID);this.K=new Uint8Array(n);this.R=new Array(n);this.B=[];this.C=[];this.h=new Map();this.nav=null;this.M=new Map();this.g=new T.Group();this.lamps=[]}
  in(x,z){return x>=0&&z>=0&&x<this.w&&z<this.d}
  /* 네모난 땅 */
  flat(x0,z0,x1,z1,h,k='cem'){const t=KEY.indexOf(k);for(let z=z0;z<z1;z++)for(let x=x0;x<x1;x++){const i=z*this.w+x;this.H[i]=h;this.K[i]=t;this.R[i]=null}return this}
  /* 비탈. ax 'x'|'z', 작은 쪽 높이 a, 큰 쪽 높이 b. stair 면 계단으로 그린다 */
  ramp(x0,z0,x1,z1,ax,a,b,k='stair'){const t=KEY.indexOf(k),r={ax,s:ax==='x'?x0:z0,e:ax==='x'?x1:z1,a,b,x0,z0,x1,z1,k};for(let z=z0;z<z1;z++)for(let x=x0;x<x1;x++){const i=z*this.w+x;this.R[i]=r;this.K[i]=t;const u=((ax==='x'?x:z)+.5-r.s)/(r.e-r.s);this.H[i]=a+(b-a)*u}return this}
  /* 상자 벽. fn 이 있으면 지붕처럼 윗면이 휘었다 */
  box(x0,z0,x1,z1,y0,y1,o={}){const b={x0,z0,x1,z1,y0,y1,...o};this.B.push(b);this.put(b);return b}
  round(x,z,r,y0,y1,o={}){const b={c:1,x,z,r,x0:x-r,z0:z-r,x1:x+r,z1:z+r,y0,y1,...o};this.B.push(b);this.put(b);return b}
  put(b){for(let z=Math.floor(b.z0/4);z<=Math.floor(b.z1/4);z++)for(let x=Math.floor(b.x0/4);x<=Math.floor(b.x1/4);x++){const k=z*64+x;let a=this.h.get(k);if(!a)this.h.set(k,a=[]);a.push(b)}}
  drop(b){for(const a of this.h.values()){const i=a.indexOf(b);if(i>=0)a.splice(i,1)}const i=this.B.indexOf(b);if(i>=0)this.B.splice(i,1);this.nav=null}
  near(x,z){return this.h.get(Math.floor(z/4)*64+Math.floor(x/4))||[]}
  /* 맨땅 높이 */
  ground(x,z){const X=Math.floor(x),Z=Math.floor(z);if(!this.in(X,Z))return VOID;const i=Z*this.w+X,r=this.R[i];if(!r)return this.H[i];return r.a+(r.b-r.a)*clamp(((r.ax==='x'?x:z)-r.s)/(r.e-r.s))}
  over(b,x,z,m=0){return b.c?Math.hypot(x-b.x,z-b.z)<=b.r+m:x>=b.x0-m&&x<=b.x1+m&&z>=b.z0-m&&z<=b.z1+m}
  topOf(b,x,z){return b.fn?b.y1+b.fn(x,z):b.y1}
  /* 발밑. y 보다 STEP 넘게 높은 건 못 밟는다 */
  floor(x,z,y=99){let f=this.ground(x,z);if(f>y+STEP)f=VOID;for(const b of this.near(x,z)){if(b.off||b.air)continue;if(!this.over(b,x,z,.1))continue;const t=this.topOf(b,x,z);if(t<=y+STEP&&t>f)f=t}return f}
  /* 막힌 만큼 밀어낸다. h 는 키 */
  push(p,r,h=1.1){let hit=null;for(let e=0;e<4;e++){let mv=0;const X=Math.floor(p.x),Z=Math.floor(p.z);
      for(let z=Z-1;z<=Z+1;z++)for(let x=X-1;x<=X+1;x++){const cx=clamp(p.x,x,x+1),cz=clamp(p.z,z,z+1);let g=this.in(x,z)?this.R[z*this.w+x]?this.ground(clamp(p.x,x+.001,x+.999),clamp(p.z,z+.001,z+.999)):this.H[z*this.w+x]:VOID;if(g>VOID&&g<=p.y+STEP)continue;const rr=r*.8,dx=p.x-cx,dz=p.z-cz,d=Math.hypot(dx,dz);if(d>=rr)continue;if(d>1e-4){p.x=cx+dx/d*rr;p.z=cz+dz/d*rr}else{const a=[p.x-x,x+1-p.x,p.z-z,z+1-p.z],m=a.indexOf(Math.min(...a));if(m===0)p.x=x-rr;else if(m===1)p.x=x+1+rr;else if(m===2)p.z=z-rr;else p.z=z+1+rr}mv=1;hit=hit||{wall:1}}
      for(const b of this.near(p.x,p.z).concat(this.edge(p.x,p.z))){if(b.off||b.y0>=p.y+h)continue;if(!this.over(b,p.x,p.z,r))continue;const t=this.topOf(b,clamp(p.x,b.x0,b.x1),clamp(p.z,b.z0,b.z1));if(t<=p.y+STEP)continue;if(b.c){const dx=p.x-b.x,dz=p.z-b.z,d=Math.hypot(dx,dz)||.001,m=b.r+r;if(d<m){p.x=b.x+dx/d*m;p.z=b.z+dz/d*m;mv=1;hit=b}}else{const cx=clamp(p.x,b.x0,b.x1),cz=clamp(p.z,b.z0,b.z1),dx=p.x-cx,dz=p.z-cz,d=Math.hypot(dx,dz);if(d>=r)continue;if(d>1e-4){p.x=cx+dx/d*r;p.z=cz+dz/d*r}else{const a=[p.x-b.x0,b.x1-p.x,p.z-b.z0,b.z1-p.z],m=a.indexOf(Math.min(...a));if(m===0)p.x=b.x0-r;else if(m===1)p.x=b.x1+r;else if(m===2)p.z=b.z0-r;else p.z=b.z1+r}mv=1;hit=b}}
      if(!mv)break}return hit}
  edge(x,z){const o=[],a=Math.floor(x/4),b=Math.floor(z/4),X=Math.floor((x+(x/4-a>.5?1:-1))/4),Z=Math.floor((z+(z/4-b>.5?1:-1))/4);if(X!==a)o.push(...(this.h.get(b*64+X)||[]));if(Z!==b)o.push(...(this.h.get(Z*64+a)||[]));if(X!==a&&Z!==b)o.push(...(this.h.get(Z*64+X)||[]));return o}
  /* 길 찾기용 반 칸 지도 */
  map(){if(this.nav)return this.nav;const W=this.w*2,D=this.d*2,F=new Float32Array(W*D),N=new Uint8Array(W*D);for(let j=0;j<D;j++)for(let i=0;i<W;i++){const x=(i+.5)/2,z=(j+.5)/2,g=this.ground(x,z);let f=g,bad=g<=VOID;for(const b of this.near(x,z).concat(this.edge(x,z))){if(b.off)continue;if(this.over(b,x,z,.27)){const t=this.topOf(b,x,z);if(t-g>STEP&&b.y0<g+1.1)bad=1;else if(t>f&&t-g<=STEP&&this.over(b,x,z))f=t}}F[j*W+i]=f;N[j*W+i]=bad?1:0}return this.nav={W,D,F,N}}
  route(sx,sz,tx,tz,reach=.4){const{W,D,F,N}=this.map(),g=new Map(),from=new Map(),H=[],st=(Math.floor(sz*2))*W+Math.floor(sx*2),est=i=>Math.max(0,Math.hypot((i%W+.5)/2-tx,(((i/W)|0)+.5)/2-tz)-reach);
    const push=(f,i)=>{let k=H.length;H.push([f,i]);while(k){const p=(k-1)>>1;if(H[p][0]<=H[k][0])break;[H[p],H[k]]=[H[k],H[p]];k=p}},pop=()=>{const r=H[0],e=H.pop();if(H.length){H[0]=e;let k=0;for(;;){let a=k*2+1;if(a>=H.length)break;if(a+1<H.length&&H[a+1][0]<H[a][0])a++;if(H[k][0]<=H[a][0])break;[H[a],H[k]]=[H[k],H[a]];k=a}}return r};
    g.set(st,0);push(est(st),st);const ds=new Set();let best=st,bd=est(st),n=0;while(H.length&&n++<9000){const[,i]=pop();if(ds.has(i))continue;ds.add(i);const e=est(i);if(e<bd){bd=e;best=i}if(e<=.01)break;const x=i%W,z=(i/W)|0,y=F[i];for(let a=-1;a<=1;a++)for(let b=-1;b<=1;b++){if(!a&&!b)continue;const X=x+a,Z=z+b;if(X<0||Z<0||X>=W||Z>=D)continue;const j=Z*W+X;if(ds.has(j)||N[j]||F[j]-y>STEP+.02||y-F[j]>1.2)continue;if(a&&b&&(N[z*W+X]||N[Z*W+x]||Math.abs(F[z*W+X]-y)>STEP||Math.abs(F[Z*W+x]-y)>STEP))continue;const c=g.get(i)+(a&&b?.71:.5);if(c<(g.get(j)??1e9)){g.set(j,c);from.set(j,i);push(c+est(j),j)}}}
    if(best===st)return bd<=.01?[]:null;const P=[];for(let i=best;i!=null&&i!==st;i=from.get(i))P.push([(i%W+.5)/2,(((i/W)|0)+.5)/2]);P.reverse();P.ok=bd<=.01;P.d=bd;return P}
  /* 움직이지 않는 것들은 열두 칸 묶음마다 하나로 합친다 */
  mold(x,z){const k=Math.floor(z/12)*64+Math.floor(x/12);let m=this.M.get(k);if(!m)this.M.set(k,m=new Mold());return m}
  add(f,x,y,z,ry=0,s=1){const m=this.mold(x,z);m.m4=new T.Matrix4().compose(new T.Vector3(x,y,z),new T.Quaternion().setFromAxisAngle(new T.Vector3(0,1,0),ry),Array.isArray(s)?new T.Vector3(...s):new T.Vector3(s,s,s));f(m);m.m4=null}
  build(){this.ms=[];for(const m of this.M.values()){const e=new T.Mesh(m.build(),propMat());e.castShadow=e.receiveShadow=true;this.g.add(e);this.ms.push(e)}this.M.clear();for(const g of floorGeo(this)){const e=new T.Mesh(g,groundMat());e.receiveShadow=true;e.castShadow=true;this.g.add(e);this.ms.push(e)}return this}
  dispose(){this.g.parent?.remove(this.g);this.g.traverse(o=>{if(o.geometry)o.geometry.dispose()})}
}
/* ───────── 땅 그리기 ───────── */
const hx=(()=>{const m={};return h=>m[h]||(m[h]=(c=>[c.r,c.g,c.b])(new T.Color(h)))})();
class Buf{constructor(){this.p=[];this.n=[];this.c=[];this.k=[];this.i=[];this.m=0}
  v(x,y,z,n,c,k,q=1){this.p.push(x,y,z);this.n.push(n[0],n[1],n[2]);this.c.push(c[0]*q,c[1]*q,c[2]*q);this.k.push(k);return this.m++}
  quad(P,n,c,k,Q=[1,1,1,1]){const a=P.map((p,i)=>this.v(p[0],p[1],p[2],n,c,k,Q[i]));this.i.push(a[0],a[1],a[2],a[0],a[2],a[3])}
  geo(){const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(this.p,3));g.setAttribute('normal',new T.Float32BufferAttribute(this.n,3));g.setAttribute('color',new T.Float32BufferAttribute(this.c,3));g.setAttribute('aK',new T.Float32BufferAttribute(this.k,1));g.setIndex(this.m>65535?new T.Uint32BufferAttribute(this.i,1):new T.Uint16BufferAttribute(this.i,1));g.computeBoundingSphere();return g}}
const UP=[0,1,0];
function floorGeo(L){const out=[],C=16;for(let cz=0;cz<L.d;cz+=C)for(let cx=0;cx<L.w;cx+=C){const b=new Buf();
  for(let z=cz;z<Math.min(L.d,cz+C);z++)for(let x=cx;x<Math.min(L.w,cx+C);x++){const i=z*L.w+x,h=L.H[i];if(h<=VOID)continue;const r=L.R[i],K=KIND[KEY[L.K[i]]],ct=hx(K[0]),cs=hx(K[1]);
    /* 높은 것 옆은 어둡게 */
    const shade=(X,Z,y)=>{let q=0;for(const[a,c]of[[-.3,-.3],[.3,-.3],[-.3,.3],[.3,.3]]){const g=L.ground(X+a,Z+c);if(g>y+.5)q++;else for(const e of L.near(X+a,Z+c))if(!e.c&&!e.off&&!e.thin&&e.y0<y+.3&&e.y1>y+.8&&L.over(e,X+a,Z+c)){q++;break}}return 1-.075*q};
    if(!r){const q=[[x,z],[x,z+1],[x+1,z+1],[x+1,z]];b.quad(q.map(([a,c])=>[a,h,c]),UP,ct,K[2],q.map(([a,c])=>shade(a,c,h)))}
    else{const f=(a,c)=>L.ground(clamp(a,x+.0005,x+.9995),clamp(c,z+.0005,z+.9995));if(r.k!=='stair'){const q=[[x,z],[x,z+1],[x+1,z+1],[x+1,z]],s=(r.b-r.a)/(r.e-r.s),l=Math.hypot(1,s);b.quad(q.map(([a,c])=>[a,f(a,c),c]),r.ax==='x'?[-s/l,1/l,0]:[0,1/l,-s/l],ct,K[2],q.map(([a,c])=>shade(a,c,f(a,c))))}
      else{const len=r.e-r.s,n=Math.max(1,Math.round(Math.abs(r.b-r.a)/.24)),st=len/n,dy=(r.b-r.a)/n,X=r.ax==='x',p0=X?x:z;for(let k=0;k<n;k++){const s0=r.s+k*st,s1=s0+st,a=Math.max(s0,p0),c=Math.min(s1,p0+1);if(c-a<1e-4)continue;const y=r.a+dy*(dy>0?k+.5:k+.5)+.0,nose=.05;
          if(X)b.quad([[a,y,z],[a,y,z+1],[c,y,z+1],[c,y,z]],UP,ct,K[2],[.97,.97,1.03,1.03]);else b.quad([[x,y,a],[x,y,c],[x+1,y,c],[x+1,y,a]],UP,ct,K[2],[.95,1.03,1.03,.95]);
          /* 앞면 */const up=dy>0,ed=up?s0:s1;if(ed>=p0-1e-5&&ed<p0+1+(up?-1e-5:1e-5)){const y0=y-Math.abs(dy)-.02;if(X)b.quad(up?[[ed,y0,z],[ed,y0,z+1],[ed,y,z+1],[ed,y,z]]:[[ed,y0,z+1],[ed,y0,z],[ed,y,z],[ed,y,z+1]],[up?-1:1,0,0],cs,16,[.72,.72,.94,.94]);else b.quad(up?[[x+1,y0,ed],[x,y0,ed],[x,y,ed],[x+1,y,ed]]:[[x,y0,ed],[x+1,y0,ed],[x+1,y,ed],[x,y,ed]],[0,0,up?-1:1],cs,16,[.72,.72,.94,.94])}}}}
    /* 옆면 */
    const E=[[0,-1,[x+1,z],[x,z]],[-1,0,[x,z],[x,z+1]],[0,1,[x,z+1],[x+1,z+1]],[1,0,[x+1,z+1],[x+1,z]]];for(const[a,c,p,q]of E){const X=x+a,Z=z+c,out=!L.in(X,Z)||L.H[Z*L.w+X]<=VOID,eps=.002,ya=L.ground(p[0]+(p[0]>x?-eps:eps),p[1]+(p[1]>z?-eps:eps)),yb=L.ground(q[0]+(q[0]>x?-eps:eps),q[1]+(q[1]>z?-eps:eps)),na=out?ya-3:L.ground(p[0]+a*eps+(c?(p[0]>x?-eps:eps):0),p[1]+c*eps+(a?(p[1]>z?-eps:eps):0)),nb=out?yb-3:L.ground(q[0]+a*eps+(c?(q[0]>x?-eps:eps):0),q[1]+c*eps+(a?(q[1]>z?-eps:eps):0));if(na>=ya-.02&&nb>=yb-.02)continue;const la=Math.min(ya,na)-.02,lb=Math.min(yb,nb)-.02,N=[a,0,c];
      const big=Math.max(ya-la,yb-lb)>.7,cap=big?.16:0,o=big?.05:0;if(big&&!r){const T1=hx('#ddd6c8');b.quad([[p[0]+a*o,ya-cap,p[1]+c*o],[q[0]+a*o,yb-cap,q[1]+c*o],[q[0]+a*o,yb+.01,q[1]+c*o],[p[0]+a*o,ya+.01,p[1]+c*o]],N,T1,16);b.quad([[p[0]+a*o,ya+.01,p[1]+c*o],[q[0]+a*o,yb+.01,q[1]+c*o],[q[0],yb+.01,q[1]],[p[0],ya+.01,p[1]]],UP,T1,16)}
      b.quad([[p[0],la,p[1]],[q[0],lb,q[1]],[q[0],yb,q[1]],[p[0],ya,p[1]]],N,cs,big?K[3]:16,[.78,.78,1,1])}}
  if(b.m)out.push(b.geo())}return out}
const PAT=`float gPud=0.;
varying float vK;varying vec3 vN2;
vec3 vor(vec2 p){vec2 g=floor(p),f=fract(p);float a=9.,b=9.;vec2 id=vec2(0.);for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++){vec2 o=vec2(float(i),float(j)),q=g+o;vec2 r=o+.5+.36*sin(vec2(dot(q,vec2(127.1,311.7)),dot(q,vec2(269.5,183.3))))-f;float d=dot(r,r);if(d<a){b=a;a=d;id=q;}else if(d<b)b=d;}return vec3(sqrt(b)-sqrt(a),fract(sin(dot(id,vec2(12.98,78.23)))*4375.85),0.);}
float h21(vec2 p){return fract(sin(dot(p,vec2(41.3,17.9)))*733.1);}`;
const FC=`{vec2 P=vW.xz;vec4 n1=texture2D(uN,P*.021),n2=texture2D(uN,P*.083+.31),n3=texture2D(uN,P*.31);vec3 c=diffuseColor.rgb;float K=floor(vK+.5);vec2 S=vec2(abs(vN2.x)>.5?vW.z:vW.x,vW.y);
if(K==1.){float a=smoothstep(.40,.62,n1.r*.6+n2.g*.4);c=mix(c*vec3(.84,.945,.86),c*vec3(1.06,1.03,.98),a);c*=.96+.08*n3.a;}
else if(K==3.){c*=.92+.14*texture2D(uN,S*.13).r;}
else if(K==5.){float w=.25,r=floor(P.y/w),o=fract(sin(r*91.7)*43.7)*2.;float g=min(fract(P.y/w),1.-fract(P.y/w))*w,e=fract((P.x+o)/2.),q=min(e,1.-e)*2.;c*=.90+.2*fract(sin(r*17.3+floor((P.x+o)/2.)*7.7)*91.3);c*=1.-(1.-smoothstep(.006,.022,min(g,q)))*.42;c*=.96+.08*texture2D(uN,vec2(P.x*.08,P.y*1.3)).b;}
else if(K==10.){vec2 f=fract(P*2.5);float m=min(min(f.x,1.-f.x),min(f.y,1.-f.y));vec2 i=floor(P*2.5);c*=.94+.1*h21(i);c=mix(vec3(.78,.84,.82),c,smoothstep(.02,.07,m));}
else if(K==11.){c*=.91+.16*n2.g;c*=1.-smoothstep(.6,.66,n3.a)*.10;c=mix(c,c*vec3(1.06,1.02,.92),smoothstep(.5,.6,n1.r));}
else if(K==12.){/* 시멘트: 얼룩, 이음매, 금 간 자리 */c*=.90+.16*n2.r+.05*(n3.a-.5);float s=smoothstep(.56,.64,n1.g*.6+n2.g*.4);c=mix(c,c*vec3(.90,.90,.92),s*.8);vec2 f=fract(P/3.);float m=min(min(f.x,1.-f.x),min(f.y,1.-f.y))*3.;c*=1.-(1.-smoothstep(.012,.04,m))*.20;float k=abs(texture2D(uN,P*.045+.13).b-.95);c*=1.-(1.-smoothstep(.0,.02,k))*.16*smoothstep(.60,.70,n1.r);}
else if(K==13.){/* 축대. 돌을 비스듬히 쌓았다 */vec2 q=mat2(.7071,.7071,-.7071,.7071)*S*1.62;vec2 i=floor(q),f=fract(q);float m=min(min(f.x,1.-f.x),min(f.y,1.-f.y));c*=.84+.26*h21(i);c*=.94+.12*texture2D(uN,S*.4).a;c=mix(vec3(.60,.57,.50)*.72,c,smoothstep(.035,.10,m));c*=1.+.10*smoothstep(.5,.2,length(f-vec2(.42,.6)));float g=smoothstep(.55,.7,texture2D(uN,S*.06).g);c=mix(c,vec3(.36,.46,.22),g*.35*(1.-smoothstep(.0,.16,m)));}
else if(K==14.){vec2 q=P*2.;q.x+=floor(q.y)*.5;vec2 i=floor(q),f=fract(q);float m=min(min(f.x,1.-f.x),min(f.y,1.-f.y));c*=.90+.2*h21(i);c=mix(c*.62,c,smoothstep(.02,.07,m));}
else if(K==15.){c*=.90+.18*n2.r+.10*(n3.a-.5);}
else if(K==16.){c*=.92+.14*texture2D(uN,S*.12+P*.02).r;c*=1.-.12*smoothstep(.5,.75,texture2D(uN,vec2(S.x*.5,S.y*.06)).g);}
c*=1.-uWet*.24;
 if(uWet>.02&&vN2.y>.8){float pn=texture2D(uN,vW.xz*.085+.13).r*.62+texture2D(uN,vW.xz*.27+.4).g*.38;float pu=smoothstep(.56-.05*uWet,.70-.05*uWet,pn)*min(1.,uWet*2.2);vec3 sk=mix(c*.62+vec3(.17,.22,.26),vec3(.075,.10,.20),uNight);float rg=0.;for(int k=0;k<2;k++){vec2 g=vW.xz*(1.5+float(k)*.7)+float(k)*3.7,id=floor(g),f=fract(g)-.5;float h1=fract(sin(dot(id,vec2(12.98,78.23)))*43758.5),h2=fract(h1*57.31),t=fract(uT*1.15+h1);rg+=smoothstep(.030,.0,abs(length(f-(vec2(h1,h2)-.5)*.6)-t*.20))*(1.-t)*step(.45,h2);}rg*=smoothstep(.16,.5,uWet);c=mix(c,sk,pu*.72);c+=rg*(.05+.10*pu)*mix(1.,.5,uNight);gPud=pu*.8+.2*min(1.,uWet*2.);}
 diffuseColor.rgb=c;}`;
let GM;export const groundMat=()=>GM||(GM=mat({vh:'attribute float aK;varying float vK;varying vec3 vN2;',vb:'#include <begin_vertex>\nvK=aK;vN2=normal;',fh:PAT,fc:FC,fe:'totalEmissiveRadiance+=gL*gPud*.34*uNight;',wrap:.14}));
