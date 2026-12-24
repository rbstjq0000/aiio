// 화면 그리기, 위에서 내려다보는 카메라, 해와 달, 기기에 맞춘 화질
import T from'./three.js';import{U,LAMPS}from'./gfx.js';import{clamp,damp,lerp,smooth,TAU,angDiff}from'./base.js';import{DAY,CL,dayOf}from'./land.js';import{seaU}from'./ground.js';
export const Q=[{n:'가볍게',dpr:1,sh:0,det:2,deco:.35},{n:'보통',dpr:1.35,sh:1024,det:2,deco:.7},{n:'곱게',dpr:1.8,sh:2048,det:3,deco:1},{n:'아주 곱게',dpr:2.4,sh:3072,det:3,deco:1}];
/* 섬 시계. 하루 32분 가운데 밤은 짧게. 돌려주는 값은 0~24시 */
const HM=[[0,5],[.035,6],[.60,18],[.70,20],[1,29]];
export const hourAt=now=>{const f=((now+CL.z)%DAY)/DAY;for(let i=0;i<HM.length-1;i++){const[a,b]=HM[i],[c,d]=HM[i+1];if(f<c)return(b+(d-b)*(f-a)/(c-a))%24}return 5};
export const dayNo=dayOf;
export const msAtHour=(now,h)=>{const d=dayNo(now)*DAY-CL.z;const g=h<5?h+24:h;for(let i=0;i<HM.length-1;i++){const[a,b]=HM[i],[c,e]=HM[i+1];if(g<=e){let t=d+DAY*(a+(c-a)*(g-b)/(e-b));if(t<=now)t+=DAY;return t}}return now+DAY};
const K=[ // 시각, 햇빛, 세기, 위쪽 빛, 아래쪽 빛, 둘레 세기, 밤, 바다, 얕은 바다, 물결 빛
 [0,'#b9caff',1.25,'#93a6ea','#5a6796',1.75,1,'#1f4a86','#3f86b0','#a4c6f4'],[4.6,'#b9caff',1.2,'#96a8e8','#5e6a98',1.75,1,'#1f4a86','#3f86b0','#a4c6f4'],
 [5.5,'#ffd2b0',3.3,'#c4ccf8','#9a9ec0',1.7,.16,'#4488ba','#93d2e0','#ffdccc'],[6.6,'#ffe0b0',3.1,'#f0f0e6','#a9b48a',1.66,.03,'#2f8fae','#7fe0d2','#fff0d8'],
 [9,'#ffeac4',2.85,'#fff6e2','#b7c68a',1.68,0,'#1f8aa8','#74e4d4','#e6faf6'],[13,'#fff3dc',2.95,'#fbfaf0','#b9ca94',1.7,0,'#1b86a8','#70e6d8','#eafcfa'],
 [16.2,'#ffe6b4',2.85,'#fff2da','#b7c08a',1.66,0,'#2088a6','#78e2d0','#fff6e2'],[17.8,'#ffcc78',3.75,'#eee6e4','#b0a89a',1.58,.02,'#2f8aa8','#94e0d6','#ffe4bc'],
 [18.9,'#ffc070',4.2,'#ccc4f4','#9a94bc',1.6,.10,'#5274c6','#94aeee','#ffccac'],[19.8,'#f4acb0',2.6,'#acb4f4','#747ca6',1.8,.64,'#305ca0','#6090cc','#d8bce8'],
 [20.8,'#b9caff',1.25,'#93a6ea','#5a6796',1.75,1,'#1f4a86','#3f86b0','#a4c6f4'],[24,'#b9caff',1.25,'#93a6ea','#5a6796',1.75,1,'#1f4a86','#3f86b0','#a4c6f4']].map(k=>k.map((v,i)=>typeof v==='string'?new T.Color(v):v));
const V=new T.Vector3(),W=new T.Vector3(),BX=new T.Box3();
export class View{
  constructor(cv,q=2){this.cv=cv;this.r=new T.WebGLRenderer({canvas:cv,antialias:q>0,powerPreference:'high-performance',preserveDrawingBuffer:!!window.KEEP});const r=this.r;r.toneMapping=T.NeutralToneMapping;r.shadowMap.enabled=true;r.shadowMap.type=T.PCFSoftShadowMap;r.setClearColor('#1b86a8');
    this.s=new T.Scene();this.c=new T.PerspectiveCamera(24,1,4,320);this.q=q;this.k=1;this.ft=16;this.pt=0;this.at=new T.Vector3();this.yaw=Math.PI/4;this.yawTo=this.yaw;this.zoom=.42;this.zoomTo=.42;this.fr=new T.Frustum();this.pm=new T.Matrix4();this.shake=0;this.lift=0;this.off=0;this.offTo=0;
    this.sun=new T.DirectionalLight('#fff',3);this.sun.castShadow=true;const s=this.sun.shadow;s.bias=-.0005;s.normalBias=.045;s.camera.near=1;s.camera.far=160;s.radius=2.2;this.hemi=new T.HemisphereLight('#fff','#888',1.6);this.s.add(this.sun,this.sun.target,this.hemi);this.fly=null;this.dim=1;this.apply(q)}
  apply(q){this.q=q;const o=Q[q],l=this.sun;l.castShadow=o.sh>0;if(o.sh&&l.shadow.mapSize.x!==o.sh){l.shadow.mapSize.set(o.sh,o.sh);l.shadow.map?.dispose();l.shadow.map=null}this.size()}
  size(){const w=this.cv.clientWidth||innerWidth,h=this.cv.clientHeight||innerHeight,o=Q[this.q],d=clamp(Math.min(devicePixelRatio||1,o.dpr)*this.k,.5,3);this.w=w;this.h=h;this.r.setPixelRatio(d);this.r.setSize(w,h,false);this.c.aspect=w/h;this.c.updateProjectionMatrix()}
  /* 느리면 화소를 줄이고, 그래도 느리면 한 단계 낮춘다 */
  pace(dt){if(this.fixed||document.hidden)return;const ms=dt*1000;if(ms>240)return;this.ft+=(ms-this.ft)*.04;this.pt+=dt;if(this.pt<2.2)return;if(this.ft>26){this.pt=0;if(this.k>.7){this.k*=.86;this.size()}else if(this.q>0){this.k=1;this.apply(this.q-1);this.ft=18;this.onQ?.(this.q)}}else if(this.ft<15&&this.k<1){this.pt=0;this.k=Math.min(1,this.k*1.1);this.size()}else this.pt=1.2}
  /* 짧은 변에 보이는 칸 수로 거리를 정한다 */
  span(){return lerp(6.2,30,Math.pow(this.zoom,1.35))}
  cam(dt,x,y,z,o={}){this.zoomTo=clamp(this.zoomTo);this.zoom=damp(this.zoom,this.zoomTo,9,dt);this.yaw+=angDiff(this.yaw,this.yawTo)*(1-Math.exp(-7*dt));const k=o.snap?1:1-Math.exp(-(o.k||9)*dt);this.at.x+=(x-this.at.x)*k;this.at.y+=(y-this.at.y)*(o.snap?1:1-Math.exp(-5*dt));this.at.z+=(z-this.at.z)*k;
    let pitch=lerp(.56,.98,Math.pow(this.zoom,.8)),sp=this.span(),yaw=this.yaw;const f=this.fly;if(f){f.t=Math.min(1,f.t+dt/f.d);const e=smooth(0,1,f.t),b=f.out?1-e:e;pitch=lerp(pitch,f.pitch??pitch,b);sp=lerp(sp,f.span??sp,b);yaw+=(f.yaw||0)*b;if(f.out&&f.t>=1)this.fly=null}this.pitch=pitch;
    const as=this.c.aspect,t=Math.tan(this.c.fov*Math.PI/360),d=sp/2/t/Math.min(1,as*1.12);this.d=d;const a=this.at,sk=this.shake>.001?this.shake:0;this.shake*=Math.exp(-7*dt);const ox=sk*Math.sin(U.uT.value*61)*.16,oy=sk*Math.sin(U.uT.value*53)*.12;const up=(o.up??.7)+this.lift;
    this.c.position.set(a.x+Math.sin(yaw)*Math.cos(pitch)*d+ox,a.y+up+Math.sin(pitch)*d+oy,a.z+Math.cos(yaw)*Math.cos(pitch)*d);this.c.lookAt(a.x+ox,a.y+up+oy,a.z);this.c.near=Math.max(1,d*.25);this.c.far=d*2.6+60;this.off=o.snap?this.offTo:damp(this.off,this.offTo,5,dt);if(Math.abs(this.off)>.0015)this.c.setViewOffset(this.w,this.h,this.off*this.w,0,this.w,this.h);else{if(this.c.view?.enabled)this.c.clearViewOffset();else this.c.updateProjectionMatrix()}this.c.updateMatrixWorld();this.pm.multiplyMatrices(this.c.projectionMatrix,this.c.matrixWorldInverse);this.fr.setFromProjectionMatrix(this.pm);this.face=yaw}
  sees(x0,z0,x1,z1,y0=-1,y1=9){BX.min.set(x0,y0,z0);BX.max.set(x1,y1,z1);return this.fr.intersectsBox(BX)}
  /* 해. h 는 0~24시 */
  light(h,wet=0){let i=0;while(i<K.length-2&&K[i+1][0]<=h)i++;const a=K[i],b=K[i+1],f=clamp((h-a[0])/(b[0]-a[0])),l=this.sun,m=this.hemi;l.color.lerpColors(a[1],b[1],f);l.intensity=lerp(a[2],b[2],f)*(1-wet*.42);m.color.lerpColors(a[3],b[3],f);m.groundColor.lerpColors(a[4],b[4],f);m.intensity=lerp(a[5],b[5],f)*(1-wet*.06);U.uNight.value=lerp(a[6],b[6],f);U.uGlow.value.copy(l.color);seaU.uSea.value.lerpColors(a[7],b[7],f);seaU.uSho.value.lerpColors(a[8],b[8],f);seaU.uSkyC.value.lerpColors(a[9],b[9],f);U.uShade.value=.17*(1-U.uNight.value);if(this.dim<1){const k=this.dim;l.intensity*=k;m.intensity*=lerp(k,1,.12);for(const c of[seaU.uSea,seaU.uSho,seaU.uSkyC])c.value.multiplyScalar(k)}
    // 해는 오른쪽에서 떠서 왼쪽 앞으로 진다. 밤에는 달
    const day=h>5.2&&h<19.4,t=day?(h-5.2)/14.2:((h+24-19.4)%24)/9.8,az=lerp(.42,1.72,t)-.29,el=day?lerp(.42,.98,Math.sin(t*Math.PI)):lerp(.62,.95,Math.sin(t*Math.PI));const d=U.uSun.value.set(Math.cos(az)*Math.cos(el),Math.sin(el),Math.sin(az)*Math.cos(el));
    if(l.castShadow){const R=clamp(this.d*.30,11,44),c=l.shadow.camera;if(Math.abs((this.sr||0)-R)>R*.08){this.sr=R;c.left=c.bottom=-R;c.right=c.top=R;c.updateProjectionMatrix()}const g=this.sr*2/l.shadow.mapSize.x;/* 그림자가 떨리지 않게 빛 방향 격자에 맞춘다 */V.set(-d.z,0,d.x).normalize();W.crossVectors(d,V);const p=this.at,u=Math.round(p.dot(V)/g)*g-p.dot(V),v=Math.round(p.dot(W)/g)*g-p.dot(W);l.target.position.set(p.x+V.x*u+W.x*v,p.y+V.y*u+W.y*v,p.z+V.z*u+W.z*v)}else l.target.position.copy(this.at);l.position.copy(l.target.position).addScaledVector(d,70)}
  /* 화면 자리 → 땅에 닿는 광선 */
  ray(px,py,o,d){const x=px/this.w*2-1,y=-(py/this.h)*2+1;o.copy(this.c.position);d.set(x,y,.5).unproject(this.c).sub(o).normalize()}
  to(x,y,z,o={}){V.set(x,y,z).project(this.c);o.x=(V.x*.5+.5)*this.w;o.y=(-V.y*.5+.5)*this.h;o.z=V.z;return o}
  /* 가까운 등불 여덟 */
  lamps(L){const a=this.at;L.sort((p,q)=>(p[0]-a.x)**2+(p[2]-a.z)**2-(q[0]-a.x)**2-(q[2]-a.z)**2);for(let i=0;i<LAMPS;i++){const u=U.uLamp.value[i],p=L[i];if(p)u.set(p[0],p[1],p[2],p[3]);else u.w=0}}
  draw(){this.r.render(this.s,this.c)}}
