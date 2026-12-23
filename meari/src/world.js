// 땅, 바다, 하늘, 해와 달
import T from'./three.js';import{HALF,REG,RI,height,tint,weights,W}from'./island.js';import{U,mat,HEAD,AIR}from'./gfx.js';import{clamp,lerp,smooth,TAU,rng,pnoise}from'./base.js';
export const CH=128,NC=HALF*2/CH,G=8,GN=HALF*2/G+1;
export const H8=new Float32Array(GN*GN),C8=new Uint8Array(GN*GN*3),R8=new Uint8Array(GN*GN);
const tc=new Float64Array(9);
/* 섬 전체를 성기게 한 번 재 둔다. 불러오는 동안 조금씩 */
export function*survey(){for(let j=0;j<GN;j++){for(let i=0;i<GN;i++){const x=i*G-HALF,z=j*G-HALF,q=j*GN+i,h=H8[q]=height(x,z);if(h>-20){R8[q]=tint(x,z,h,tc);C8[q*3]=tc[0];C8[q*3+1]=tc[1];C8[q*3+2]=tc[2];K8[q]=tc[7]*255}else{C8[q*3]=230;C8[q*3+1]=214;C8[q*3+2]=170}}if((j&7)==0)yield j/GN}}
const K8=new Uint8Array(GN*GN);
export const far=(x,z)=>{const u=clamp((x+HALF)/G,0,GN-1.001),v=clamp((z+HALF)/G,0,GN-1.001),i=u|0,j=v|0,f=u-i,g=v-j,q=j*GN+i;return lerp(lerp(H8[q],H8[q+1],f),lerp(H8[q+GN],H8[q+GN+1],f),g)};
/* ── 땅 ── */
const TM=mat({wrap:.1,vh:'attribute vec3 aC;attribute vec3 aM;varying vec3 vC,vNw;varying vec3 vM;',vb:'#include <begin_vertex>\nvC=pow(aC,vec3(2.2));vM=aM;vNw=normal;',fh:'varying vec3 vC,vNw;varying vec3 vM;',
 fc:`vec3 g=pow(vColor.rgb,vec3(2.2));vec3 gN=normalize(vNw);vec4 t1=texture2D(uN,vW.xz*.0092),t2=texture2D(uN,vW.xz*.047),t3=texture2D(uN,vW.xz*.27);
 float st=smoothstep(.79,.64,gN.y+(t2.r-.5)*mix(.2,.36,vM.z)+(t3.a-.5)*.05+vM.z*(.17+.10*smoothstep(40.,190.,vW.y)));
 g*=.80+.26*t1.r+.18*t2.g+.12*(t3.a-.5)*(1.+vM.x);
 float ed=smoothstep(.15,.5,vM.x+(t3.r-.5)*.35)*smoothstep(.95,.55,vM.x+(t3.r-.5)*.35);g*=1.-ed*.10;
 float b=texture2D(uN,vec2((vW.x+vW.z)*.0045,vW.y*.034+t1.g*.35)).r,b2=texture2D(uN,vec2((vW.x-vW.z)*.021,vW.y*.13+t2.r*.2)).b;
 vec3 k=vC*(.62+.62*b+.2*b2);g=mix(g,k,st);
 float dep=max(-vW.y,0.);g=mix(g*mix(.58,1.,smoothstep(.15,1.25,vW.y+(t2.r-.5)*.5)),vec3(.03,.22,.3),1.-exp(-dep*.22));
 diffuseColor.rgb=g;
 float wv=.16+.34*sin(uT*.75+t1.r*16.+t2.r*3.),fy=vW.y-wv*(1.-vM.y);float foam=smoothstep(.0,.05,fy)*smoothstep(.22,.05,fy)*smoothstep(.25,.6,t3.r+.25)*(1.-vM.y)*step(-.6,vW.y);
 float film=smoothstep(.03,-.05,fy)*step(-.2,vW.y)*(1.-vM.y);diffuseColor.rgb=mix(diffuseColor.rgb,mix(diffuseColor.rgb,uHor,.45),film*.6);diffuseColor.rgb=mix(diffuseColor.rgb,vec3(.95),foam*.85);`});
const HT=new Map();const LODS=[2,4,8,16];
function*tile(cx,cz,lod){const st=LODS[lod],n=CH/st,m=n+1,x0=cx*CH-HALF,z0=cz*CH-HALF,b=m+2,H=new Float32Array(b*b);
  for(let j=0;j<b;j++){for(let i=0;i<b;i++){const x=x0+(i-1)*st,z=z0+(j-1)*st;H[j*b+i]=lod>1?far(x,z):height(x,z)}if(lod<2&&(j&3)==3)yield}
  const S=(n+1)*4,nv=m*m+S,P=new Float32Array(nv*3),N=new Float32Array(nv*3),C=new Uint8Array(nv*3),A=new Uint8Array(nv*3),D=new Uint8Array(nv*3);
  for(let j=0;j<m;j++){for(let i=0;i<m;i++){const q=j*m+i,h=H[(j+1)*b+i+1],x=x0+i*st,z=z0+j*st;P[q*3]=i*st;P[q*3+1]=h;P[q*3+2]=j*st;const nx=H[(j+1)*b+i]-H[(j+1)*b+i+2],nz=H[j*b+i+1]-H[(j+2)*b+i+1],l=1/Math.hypot(nx,2*st,nz);N[q*3]=nx*l;N[q*3+1]=2*st*l;N[q*3+2]=nz*l;tint(x,z,h,tc);C[q*3]=tc[0];C[q*3+1]=tc[1];C[q*3+2]=tc[2];A[q*3]=tc[3];A[q*3+1]=tc[4];A[q*3+2]=tc[5];D[q*3]=tc[6]*255;D[q*3+1]=tc[7]*255;D[q*3+2]=tc[8]*255}if(lod<2&&(j&7)==7)yield}
  const I=[];for(let j=0;j<n;j++)for(let i=0;i<n;i++){const a=j*m+i;I.push(a,a+m,a+1,a+1,a+m,a+m+1)}
  let v=m*m;const skirt=(get,flip)=>{const s=v;for(let k=0;k<m;k++,v++){const q=get(k);for(const[R,w]of[[P,3],[N,3],[C,3],[A,3],[D,3]])for(let e=0;e<w;e++)R[v*w+e]=R[q*w+e];P[v*3+1]-=st*2.5+2}for(let k=0;k<n;k++){const a=get(k),b=get(k+1),c=s+k,d=s+k+1;flip?I.push(a,c,b,b,c,d):I.push(a,b,c,b,d,c)}};
  skirt(k=>k,true);skirt(k=>n*m+k,false);skirt(k=>k*m,false);skirt(k=>k*m+n,true);
  const g=new T.BufferGeometry();g.setAttribute('position',new T.BufferAttribute(P,3));g.setAttribute('normal',new T.BufferAttribute(N,3));g.setAttribute('color',new T.BufferAttribute(C,3,true));g.setAttribute('aC',new T.BufferAttribute(A,3,true));g.setAttribute('aM',new T.BufferAttribute(D,3,true));g.setIndex(I);g.computeBoundingSphere();
  return{g,H,b}}
/* 화면에 보이는 땅과 똑같은 높이. 가까운 조각이 있으면 그것으로 */
export function ground(x,z){const u=(x+HALF)/CH,v=(z+HALF)/CH,cx=Math.floor(u),cz=Math.floor(v),t=HT.get(cz*NC+cx);if(!t||t.lod>1)return height(x,z);const st=LODS[t.lod],a=(u-cx)*CH/st,c=(v-cz)*CH/st,i=Math.min(CH/st-1,a|0),j=Math.min(CH/st-1,c|0),f=a-i,g=c-j,b=t.b,H=t.H,q=(j+1)*b+i+1;return f+g<=1?H[q]+(H[q+1]-H[q])*f+(H[q+b]-H[q])*g:H[q+b+1]+(H[q+b]-H[q+b+1])*(1-f)+(H[q+1]-H[q+b+1])*(1-g)}
export const norm=(x,z,o,e=.9)=>{o.set(ground(x-e,z)-ground(x+e,z),2*e,ground(x,z-e)-ground(x,z+e));return o.normalize()};
export class Land{constructor(scene){this.s=scene;this.q=[];this.job=null;this.near=150;this.mid=430;this.ok=new Uint8Array(NC*NC);for(let j=0;j<NC;j++)for(let i=0;i<NC;i++){let m=-99;for(let b=0;b<=16;b+=2)for(let a=0;a<=16;a+=2)m=Math.max(m,H8[(j*16+b)*GN+i*16+a]);this.ok[j*NC+i]=m>-14?1:0}}
  want(cx,cz,x,z){const a=Math.max(Math.abs(x-(cx+.5)*CH+HALF)-CH/2,0),b=Math.max(Math.abs(z-(cz+.5)*CH+HALF)-CH/2,0),d=Math.hypot(a,b);return[d,d<this.near?0:d<this.mid?1:d<1500?2:3]}
  update(x,z,ms=4){const t0=performance.now();
    if(!this.last||Math.hypot(x-this.last[0],z-this.last[1])>12){this.last=[x,z];this.q=[];for(let j=0;j<NC;j++)for(let i=0;i<NC;i++)if(this.ok[j*NC+i]){const[d,l]=this.want(i,j,x,z),t=HT.get(j*NC+i);if(!t||(l<t.lod||l>t.lod&&this.want(i,j,x,z)[0]>[this.near,this.mid,1500][t.lod]+50))this.q.push([d+(t?0:-3000),i,j,l])}this.q.sort((a,b)=>b[0]-a[0])}
    do{if(!this.job){const w=this.q.pop();if(!w)return true;this.job={w,g:tile(w[1],w[2],w[3])}}const r=this.job.g.next();if(r.done){const[,i,j,l]=this.job.w,k=j*NC+i,o=HT.get(k),m=new T.Mesh(r.value.g,TM);m.position.set(i*CH-HALF,0,j*CH-HALF);m.receiveShadow=l<2;m.castShadow=l<1;m.updateMatrix();m.matrixAutoUpdate=false;this.s.add(m);if(o){this.s.remove(o.m);o.m.geometry.dispose()}HT.set(k,{lod:l,m,H:l<2?r.value.H:null,b:r.value.b});this.job=null}}while(performance.now()-t0<ms);return false}
  settle(x,z){this.last=null;while(!this.update(x,z,1e9));}}
/* ── 하늘 ── */
export const SKY=`float hs(vec3 p){p=fract(p*vec3(.1031,.1030,.0973));p+=dot(p,p.yxz+33.33);return fract((p.x+p.y)*p.z);}
vec3 skyCol(vec3 d){float h=max(d.y,0.),s=max(dot(d,uSun),0.),ns=max(uNight,uStar);
 vec3 c=mix(uHor,uZen,1.-pow(1.-min(h*1.1,1.),2.4));c=mix(c,uGlow,(1.-uNight*.85)*(pow(s,3.5)*.42*(1.-h)+pow(s,28.)*.4));
 if(ns>.02){vec3 q=d*170.,f=floor(q);float r=hs(f);vec3 o=q-f-.5;float k=smoothstep(.985,1.,r)*smoothstep(.42,.05,length(o))*(.55+.45*sin(uT*(1.+r*3.)+r*900.));float mw=pow(max(0.,1.-abs(dot(d,normalize(vec3(.35,.5,-.79))))*3.2),2.);float mt=texture2D(uN,d.xz*.9+d.y*.5).r;c+=(k*vec3(.95,.97,1.1)*1.7+mw*mt*mt*vec3(.36,.34,.62)*.9)*ns*smoothstep(.0,.2,d.y);}
 c+=mix(uGlow*4.,vec3(1.5,1.55,1.7),uNight)*smoothstep(mix(.99925,.99955,uNight),mix(.99955,.99968,uNight),s);
 if(d.y>.004){vec2 p=d.xz/(d.y+.17),w=vec2(uT*.0010,uT*.0004);float a=texture2D(uN,p*.041+w).r*.62+texture2D(uN,p*.105+w*1.7+.3).g*.38,a2=texture2D(uN,p*.041+w+uSun.xz*.013).r*.62+texture2D(uN,p*.105+w*1.7+.3+uSun.xz*.02).g*.38;
  float k=smoothstep(.50,.66,a),l=clamp(.55+(a-a2)*7.,0.,1.);vec3 sh=mix(uZen,uHor,.62)*mix(.96,1.1,uNight),li=mix(vec3(1.),uGlow,.45)*mix(1.12,.32,uNight);c=mix(c,mix(sh,li,l),k*smoothstep(.004,.15,d.y)*.82);}
 return c;}`;
export function makeSky(){const m=new T.ShaderMaterial({side:T.BackSide,depthWrite:false,depthTest:false,uniforms:U,vertexShader:'varying vec3 vD;void main(){vD=position;gl_Position=projectionMatrix*vec4(mat3(viewMatrix)*position,1.);gl_Position.z=gl_Position.w*.9999;}',fragmentShader:`${HEAD}varying vec3 vD;${SKY}void main(){vec3 d=normalize(vD);vec3 c=skyCol(d);if(d.y<0.)c=mix(c,uHor,clamp(-d.y*8.,0.,1.));gl_FragColor=vec4(c,1.);\n#include <tonemapping_fragment>\n#include <colorspace_fragment>\n}`});const s=new T.Mesh(new T.SphereGeometry(10,48,24),m);s.renderOrder=-10;s.frustumCulled=false;return s}
/* ── 바다 ── */
export function makeSea(){const d=new Uint16Array(GN*GN*2);for(let i=0;i<GN*GN;i++){d[i*2]=T.DataUtils.toHalfFloat(H8[i]);d[i*2+1]=T.DataUtils.toHalfFloat(K8[i]/255)}
  const t=new T.DataTexture(d,GN,GN,T.RGFormat,T.HalfFloatType);t.minFilter=t.magFilter=T.LinearFilter;t.needsUpdate=true;
  const n=256,nd=new Uint8Array(n*n*4),h=new Float32Array(n*n);for(let j=0;j<n;j++)for(let i=0;i<n;i++){let v=0,a=.5,f=8;for(let k=0;k<4;k++){v+=pnoise(i/n*f,j/n*f,f,200+k)*a;a*=.55;f*=2}h[j*n+i]=v}
  for(let j=0;j<n;j++)for(let i=0;i<n;i++){const q=(j*n+i)*4,x=h[j*n+(i+1)%n]-h[j*n+(i+n-1)%n],y=h[((j+1)%n)*n+i]-h[((j+n-1)%n)*n+i];nd[q]=clamp(.5+x*3)*255;nd[q+1]=clamp(.5+y*3)*255;nd[q+2]=clamp(.5+h[j*n+i])*255;nd[q+3]=255}
  const nt=new T.DataTexture(nd,n,n,T.RGBAFormat);nt.wrapS=nt.wrapT=T.RepeatWrapping;nt.minFilter=T.LinearMipmapLinearFilter;nt.magFilter=T.LinearFilter;nt.generateMipmaps=true;nt.needsUpdate=true;
  const u=Object.assign({uH:{value:t},uNM:{value:nt},uShal:{value:new T.Color('#58d3c8')},uDeep:{value:new T.Color('#14598f')},uLit:{value:1},uRf:{value:null},uRfOn:{value:0},uRfM:{value:new T.Matrix4()}},U);
  const R=[0,3,8,16,28,46,72,110,170,260,400,620,950,1500,2400,4200,7000],g=new T.BufferGeometry(),p=[],ix=[],sg=64;for(const r of R)for(let k=0;k<sg;k++)p.push(Math.cos(k/sg*TAU)*r,0,Math.sin(k/sg*TAU)*r);for(let i=0;i<R.length-1;i++)for(let k=0;k<sg;k++){const a=i*sg+k,b=i*sg+(k+1)%sg,c=a+sg,e=b+sg;ix.push(a,b,c,b,e,c)}g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setIndex(ix);
  const m=new T.ShaderMaterial({transparent:true,uniforms:u,vertexShader:`${HEAD}varying vec3 vW;varying vec4 vR;uniform mat4 uRfM;void main(){vec4 w=modelMatrix*vec4(position,1.);vW=w.xyz;vR=uRfM*w;gl_Position=projectionMatrix*viewMatrix*w;}`,
   fragmentShader:`${HEAD}${AIR}${SKY}varying vec3 vW;varying vec4 vR;uniform sampler2D uH,uNM,uRf;uniform vec3 uShal,uDeep;uniform float uLit,uRfOn;
   void main(){vec2 hc=(vW.xz+${HALF.toFixed(1)})/${(G*GN).toFixed(1)}+${(.5/GN).toFixed(6)};vec2 hk=texture2D(uH,hc).rg;float inb=step(0.,hc.x)*step(hc.x,1.)*step(0.,hc.y)*step(hc.y,1.);float dep=mix(22.,-hk.x,inb),calm=hk.y*inb;
    vec3 v=vW-cameraPosition;float dist=length(v);v/=dist;
    vec2 a=texture2D(uNM,vW.xz*.021+vec2(uT*.007,uT*.004)).rg+texture2D(uNM,vW.xz*.057+vec2(-uT*.011,uT*.008)).rg-1.,b=texture2D(uNM,vW.xz*.17+vec2(uT*.02,-uT*.017)).rg-.5;
    float am=mix(.62,.045,calm)*mix(1.,.35,smoothstep(60.,900.,dist));vec3 n=normalize(vec3(a.x*am+b.x*am*.6,1.,a.y*am+b.y*am*.6));
    vec3 r=reflect(v,n);r.y=abs(r.y);float f=mix(.03,1.,pow(1.-max(dot(-v,n),0.),mix(4.6,2.6,calm)));f=mix(f,max(f,.5),calm*.9);
    vec3 s=skyCol(normalize(r));if(uRfOn>.5){vec4 q=texture2DProj(uRf,vR+vec4(n.xz*vR.w*.03,0.,0.));s=mix(s,q.rgb,q.a);}
    vec3 body=mix(uShal,uDeep,1.-exp(-max(dep,0.)*.13))*uLit;body*=.88+.3*texture2D(uNM,vW.xz*.004).b;
    float al=mix(mix(.30,.86,1.-exp(-max(dep,0.)*.30)),.35,calm*.4);vec3 c=mix(body,s,clamp(f,0.,1.));al=max(max(al,f),smoothstep(5.5,10.5,dep));
    vec3 hf=normalize(uSun-v);float sp=pow(max(dot(n,hf),0.),420.)*2.2+pow(max(dot(n,hf),0.),60.)*.10;c+=uGlow*sp*(1.-uNight*.6)*(1.-calm*.6);
    float cr=texture2D(uN,vW.xz*.009+vec2(uT*.004,0.)).r;float fm=smoothstep(.66,.74,cr+texture2D(uNM,vW.xz*.05+uT*.01).b*.18)*(1.-calm)*smoothstep(2.,9.,dep);c=mix(c,vec3(.9)*uLit+uGlow*.1,fm*.10*smoothstep(900.,120.,dist));
    c=aerial(c,vW);gl_FragColor=vec4(c,al);\n#include <tonemapping_fragment>\n#include <colorspace_fragment>\n}`});
  const s=new T.Mesh(g,m);s.frustumCulled=false;s.renderOrder=5;return s}
/* ── 하루. 0은 한밤, 0.5는 한낮 ── */
const K=[ // 때, 하늘 꼭대기, 지평선, 해 둘레, 햇빛, 세기, 위쪽 빛, 아래쪽 빛, 둘레 세기, 밤
 [0,'#0b1440','#2c4a86','#8fabe6','#b4c4f4',1.15,'#5c6fa6','#2b3150',1.6,1],
 [.19,'#101c4c','#43588f','#9a94d0','#b4c4f4',.95,'#6273a8','#30354f',1.6,1],
 [.235,'#2a4a92','#e39aa2','#ffab86','#ffb591',.7,'#7f8cc8','#4a3f58',1.55,.45],
 [.275,'#4a86d2','#ffd3b0','#ffc27a','#ffc890',2.5,'#a8c0e8','#7a6656',1.6,0],
 [.36,'#2f83dc','#c9e9f0','#fff0c4','#fff0d2',3.3,'#b6d6f6','#8d8a68',1.75,0],
 [.52,'#2478d8','#bfe6f2','#fff6da','#fff6e2',3.6,'#b4d6fa','#8f9070',1.8,0],
 [.66,'#2f7fd0','#d8e8dc','#ffe9b0','#ffeabc',3.3,'#b8d2ee','#93886a',1.75,0],
 [.735,'#3f74bc','#ffd296','#ffae52','#ffc277',2.9,'#b0b8dc','#8a6c58',1.65,0],
 [.775,'#4c5fa6','#ff9f6e','#ff7c3e','#ff9a5a',2.1,'#9a94c6','#6f5058',1.6,.08],
 [.81,'#2c3a80','#d76f8c','#ff7a5c','#ff8a6a',.8,'#6d74b4','#46395a',1.55,.5],
 [.86,'#111c50','#46548f','#8c86cc','#b4c4f4',.95,'#6172a8','#30354f',1.6,1],
 [1,'#0b1440','#2c4a86','#8fabe6','#b4c4f4',1.15,'#5c6fa6','#2b3150',1.6,1]].map(k=>k.map(v=>typeof v==='string'?new T.Color(v):v));
const RT=REG.map(r=>new T.Color({port:'#ffd9b0',breath:'#eef2ee',eye:'#cfe8e0',ridge:'#e4eefc',heart:'#bfe0c4',mirror:'#d6eedd',wind:'#f0f2c0',sand:'#ffcf9a',star:'#b4a8f0',coral:'#ffe6dc'}[r.id])),RF=REG.map(r=>({breath:1.7,eye:1.5,ridge:1.25,heart:1.5,mirror:1.15,sand:1.35,star:1.1}[r.id]||1));
export class Sun{constructor(scene){this.l=new T.DirectionalLight('#fff',3);this.l.castShadow=true;const s=this.l.shadow;s.mapSize.set(2048,2048);s.bias=-.0006;s.normalBias=.06;s.camera.near=1;s.camera.far=520;this.span(70);this.h=new T.HemisphereLight('#fff','#888',1.6);scene.add(this.l,this.l.target,this.h);this.tc=new T.Color('#fff');this.tf=1;this.tw=new Float64Array(REG.length)}
  span(r){const c=this.l.shadow.camera;c.left=c.bottom=-r;c.right=c.top=r;c.updateProjectionMatrix();this.r=r}
  set(t,x,y,z,sea,dt=1){let i=0;while(i<K.length-2&&K[i+1][0]<=t)i++;const a=K[i],b=K[i+1],f=clamp((t-a[0])/(b[0]-a[0]));
    U.uZen.value.lerpColors(a[1],b[1],f);U.uHor.value.lerpColors(a[2],b[2],f);U.uGlow.value.lerpColors(a[3],b[3],f);this.l.color.lerpColors(a[4],b[4],f);this.l.intensity=lerp(a[5],b[5],f);this.h.color.lerpColors(a[6],b[6],f);this.h.groundColor.lerpColors(a[7],b[7],f);this.h.intensity=lerp(a[8],b[8],f);const n=U.uNight.value=lerp(a[9],b[9],f);
    // 지역마다 공기 색이 조금씩 다르다
    weights(x,z,this.tw);let R=0,Gc=0,B=0,F=0;for(let k=0;k<REG.length;k++){const w=this.tw[k];R+=RT[k].r*w;Gc+=RT[k].g*w;B+=RT[k].b*w;F+=RF[k]*w}const e=1-Math.exp(-dt*.8);this.tc.r+=(R-this.tc.r)*e;this.tc.g+=(Gc-this.tc.g)*e;this.tc.b+=(B-this.tc.b)*e;this.tf+=(F-this.tf)*e;
    const hz=U.uHor.value,m=.42*(1-n*.6),l=hz.r*.3+hz.g*.6+hz.b*.1;hz.r=lerp(hz.r,this.tc.r*l*1.25,m);hz.g=lerp(hz.g,this.tc.g*l*1.25,m);hz.b=lerp(hz.b,this.tc.b*l*1.25,m);U.uFog.value=.00072*this.tf*(1+n*.25)*lerp(1,.6,smooth(40,220,y));
    U.uStar.value=clamp(this.tw[RI.star]*.85);U.uShade.value=.44*(1-n)+.15;
    const w=(t-.25)*TAU;let sx=Math.cos(w),sy=Math.sin(w),sz=.36;if(sy<.0){sx=-sx;sy=-sy}sy=Math.max(sy,.05);const k=1/Math.hypot(sx,sy,sz);const d=U.uSun.value.set(sx*k,sy*k,sz*k);
    const g=this.r*2/2048,X=Math.round(x/g)*g,Z=Math.round(z/g)*g;this.l.target.position.set(X,y,Z);const dy=Math.max(d.y,.2);this.l.position.set(X+d.x*240,y+dy*240,Z+d.z*240);
    if(sea){const q=sea.material.uniforms;q.uLit.value=lerp(1,.2,n)*lerp(.75,1,smooth(.8,3,this.l.intensity))}}}
