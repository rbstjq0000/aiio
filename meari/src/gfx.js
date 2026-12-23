// 빛, 안개, 바람을 모든 물체가 똑같이 쓰게 하는 곳
import T from'./three.js';import{pnoise,clamp,rng,TAU,hstr}from'./base.js';
export const U={uT:{value:0},uSun:{value:new T.Vector3(.4,.7,.3)},uZen:{value:new T.Color('#2f7fd6')},uHor:{value:new T.Color('#bfe4f2')},uGlow:{value:new T.Color('#fff2cf')},uFog:{value:.00085},uN:{value:null},uNight:{value:0},uShade:{value:.42},uP:{value:new T.Vector3()},uBeat:{value:0},uWind:{value:1},uStar:{value:0},uMute:{value:new T.Vector4(0,0,1,0)},uMutI:{value:0},uCmp:{value:new T.Vector3()},uFire:{value:new T.Vector4(0,-999,0,0)}};
/* 되풀이 소음 그림: r 큰 덩어리, g 다른 덩어리, b 결, a 잔 알갱이 */
{const n=256,d=new Uint8Array(n*n*4),o=(x,y,p,k,s)=>{let v=0,a=.5,f=p;for(let i=0;i<k;i++){v+=pnoise(x*f,y*f,f,s+i*7)*a;a*=.5;f*=2}return v};
 for(let j=0;j<n;j++)for(let i=0;i<n;i++){const x=i/n,y=j/n,q=(j*n+i)*4;d[q]=clamp(.5+o(x,y,4,5,1)*.95)*255;d[q+1]=clamp(.5+o(x,y,6,4,50)*.95)*255;d[q+2]=clamp(1-Math.abs(o(x,y,8,3,90))*2.6)*255;d[q+3]=clamp(.5+o(x,y,32,2,130)*1.1)*255}
 const t=new T.DataTexture(d,n,n,T.RGBAFormat);t.wrapS=t.wrapT=T.RepeatWrapping;t.minFilter=T.LinearMipmapLinearFilter;t.magFilter=T.LinearFilter;t.generateMipmaps=true;t.anisotropy=4;t.needsUpdate=true;U.uN.value=t}
export const HEAD=`uniform float uT,uFog,uNight,uShade,uBeat,uWind,uStar;uniform vec3 uSun,uZen,uHor,uGlow,uP;uniform sampler2D uN;uniform vec4 uMute;uniform float uMutI;uniform vec3 uCmp;uniform vec4 uFire;`;
export const AIR=`
vec3 aerial(vec3 c,vec3 w){if(uMute.w>.002){float q=distance(w.xz,uMute.xy);float m=uMute.w*smoothstep(uMute.z*1.32,uMute.z*.9,q)*smoothstep(uMutI-2.,uMutI+2.,q);c=mix(c,vec3(.60,.66,.98)*dot(c,vec3(.30,.56,.14))*.74,m*.94);}vec3 v=w-cameraPosition;float d=length(v);v/=max(d,.001);float s=max(dot(v,uSun),0.);
 float lo=exp(-max(min(w.y,cameraPosition.y),0.)*.007);float f=1.-exp(-pow(d*uFog*mix(.5,1.,lo),1.3));
 vec3 k=mix(uHor,uGlow,(pow(s,5.)*.55+pow(s,40.)*.3)*(1.-uNight*.7));k=mix(k,uZen,clamp(v.y*1.3,0.,.55));return mix(c,k,f);}
float cloudShade(vec3 w){vec2 p=(w.xz+uSun.xz/max(uSun.y,.25)*(260.-w.y))*.00075+vec2(uT*.0011,uT*.0004);float n=texture2D(uN,p).r*.65+texture2D(uN,p*2.7+.3).g*.35;return mix(1.-uShade,1.,1.-smoothstep(.5,.63,n));}`;
/* 그림자 그림의 가장자리에서 그림자를 서서히 푼다 */
{const k='shadowmap_pars_fragment',a='return mix( 1.0, shadow, shadowIntensity );',s=T.ShaderChunk[k];if(s.includes(a))T.ShaderChunk[k]=s.replace(a,'vec2 sEd=min(shadowCoord.xy,1.-shadowCoord.xy);return mix(1.0,shadow,shadowIntensity*smoothstep(.0,.13,min(sEd.x,sEd.y)));')}
/* 재질 하나를 만든다. 갈고리: vh 꼭짓점 머리, vn 방향 뒤, vb 자리, vp 화면 자리 뒤, fh 조각 머리, fc 색 뒤, fe 스스로 빛남 */
const cache=new Map();
export function mat(o={}){
  const m=new T.MeshLambertMaterial({color:o.color??0xffffff,vertexColors:o.vc??true,side:o.side??T.FrontSide,transparent:!!o.transparent,opacity:o.opacity??1,alphaTest:o.alphaTest??0,map:o.map??null,depthWrite:o.depthWrite??true});
  const key=[o.vh,o.vn,o.vb,o.vp,o.fh,o.fc,o.fe,o.fn,o.wrap,o.rim,o.nofog].join('|');m.customProgramCacheKey=()=>key;
  m.onBeforeCompile=s=>{Object.assign(s.uniforms,U,o.u||{});
    s.vertexShader=s.vertexShader.replace('#include <common>',`#include <common>\n${HEAD}\nvarying vec3 vW;${o.vh||''}`)
      .replace('#include <beginnormal_vertex>',`#include <beginnormal_vertex>\n${o.vn||''}`)
      .replace('#include <begin_vertex>',o.vb||'#include <begin_vertex>')
      .replace('#include <project_vertex>',(o.vp||'#include <project_vertex>')+'\nvW=(modelMatrix*vec4(transformed,1.)).xyz;');
    const w=(o.wrap??.12).toFixed(3);
    s.fragmentShader=s.fragmentShader.replace('#include <common>',`#include <common>\n${HEAD}\nvarying vec3 vW;${AIR}${o.fh||''}`)
      .replace('#include <lights_lambert_pars_fragment>',T.ShaderChunk.lights_lambert_pars_fragment.replace('saturate( dot( geometryNormal, directLight.direction ) )',`saturate((dot(geometryNormal,directLight.direction)+${w})/(1.+${w}))`))
      .replace('#include <color_fragment>',`#include <color_fragment>\n${o.fc||''}`)
      .replace('#include <emissivemap_fragment>',`${o.fn||''}\n#include <emissivemap_fragment>\n${o.fe||''}\nif(uFire.w>.001){float fq=distance(vW,uFire.xyz);totalEmissiveRadiance+=diffuseColor.rgb*vec3(1.,.52,.2)*uFire.w/(1.+fq*fq*.075);}`)
      .replace('#include <lights_fragment_end>',`#include <lights_fragment_end>\nreflectedLight.directDiffuse*=cloudShade(vW);`+(o.rim?`{vec3 V=normalize(vViewPosition);float r=pow(1.-saturate(dot(normal,V)),3.);reflectedLight.directDiffuse+=diffuseColor.rgb*mix(uHor,uGlow,.5)*r*${o.rim.toFixed(2)};}`:''))
      .replace('#include <opaque_fragment>',o.nofog?'#include <opaque_fragment>':'outgoingLight=aerial(outgoingLight,vW);\n#include <opaque_fragment>')};
  return m}
/* 그림자용 짝 재질 */
export function depthMat(o){const m=new T.MeshDepthMaterial({depthPacking:T.RGBADepthPacking,side:o.side??T.FrontSide});const key='d'+[o.vh,o.vb].join('|');m.customProgramCacheKey=()=>key;m.onBeforeCompile=s=>{Object.assign(s.uniforms,U);s.vertexShader=s.vertexShader.replace('#include <common>',`#include <common>\n${HEAD}\n${o.vh||''}`).replace('#include <begin_vertex>',o.vb||'#include <begin_vertex>')};return m}
/* 여러 모양을 색칠해서 하나로 합친다 */
const M=new T.Matrix4(),N3=new T.Matrix3(),V=new T.Vector3(),C=new T.Color(),C2=new T.Color(),E=new T.Euler(),Q=new T.Quaternion(),P=new T.Vector3(),S=new T.Vector3();
export class Mold{constructor(){this.p=[];this.n=[];this.c=[];this.w=[];this.i=[];this.k=0}
  /* o: p 자리, r 돌림, s 크기, c 색, c2 위쪽 색(아래→위로 번짐), w 흔들림(숫자나 함수), g 빛남(0..1), n 0..1 색 얼룩, f 꼭짓점 손질 */
  add(g,o={}){const a=g.attributes.position,b=g.attributes.normal,ix=g.index;E.set(...(o.r||[0,0,0]));Q.setFromEuler(E);P.set(...(o.p||[0,0,0]));const s=o.s??1;Array.isArray(s)?S.set(...s):S.set(s,s,s);M.compose(P,Q,S);if(o.m)M.premultiply(o.m);N3.getNormalMatrix(M);
    C.set(o.c??'#fff');C2.set(o.c2??o.c??'#fff');g.computeBoundingBox();const y0=g.boundingBox.min.y,y1=Math.max(y0+.001,g.boundingBox.max.y),base=this.k;
    for(let i=0;i<a.count;i++){V.fromBufferAttribute(a,i);const t=clamp((V.y-y0)/(y1-y0));if(o.f)o.f(V,i);V.applyMatrix4(M);this.p.push(V.x,V.y,V.z);const wy=V.y;V.fromBufferAttribute(b,i).applyMatrix3(N3).normalize();if(o.nf)o.nf(V,this.p[this.p.length-3],wy,this.p[this.p.length-1]);this.n.push(V.x,V.y,V.z);
      const q=1+(o.n?((Math.sin(i*12.9898+this.k)*43758.5453)%1)*o.n:0);this.c.push((C.r+(C2.r-C.r)*t)*q,(C.g+(C2.g-C.g)*t)*q,(C.b+(C2.b-C.b)*t)*q,o.g??0);this.w.push(typeof o.w==='function'?o.w(this.p[this.p.length-3],wy,this.p[this.p.length-1],t):o.w??0)}
    if(ix)for(let i=0;i<ix.count;i++)this.i.push(ix.getX(i)+base);else for(let i=0;i<a.count;i++)this.i.push(i+base);this.k+=a.count;return this}
  build(){const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(this.p,3));g.setAttribute('normal',new T.Float32BufferAttribute(this.n,3));g.setAttribute('color',new T.Float32BufferAttribute(this.c,4));g.setAttribute('aW',new T.Float32BufferAttribute(this.w,1));g.setIndex(this.k>65535?new T.Uint32BufferAttribute(this.i,1):new T.Uint16BufferAttribute(this.i,1));g.computeBoundingSphere();return g}}
const G={};const memo=(k,f)=>G[k]||(G[k]=f());
export const box=(b=0)=>memo('b'+b,()=>{if(!b)return new T.BoxGeometry(1,1,1);const g=new T.BoxGeometry(1,1,1,3,3,3),a=g.attributes.position,n=g.attributes.normal,v=new T.Vector3();for(let i=0;i<a.count;i++){v.fromBufferAttribute(a,i);const q=v.clone();for(const k of['x','y','z'])q[k]=Math.abs(v[k])>.4?Math.sign(v[k])*(.5-b):Math.sign(v[k])*(.5-b);const d=v.clone().sub(q);if(Math.abs(v.x)<.4)d.x=0;if(Math.abs(v.y)<.4)d.y=0;if(Math.abs(v.z)<.4)d.z=0;d.normalize();a.setXYZ(i,q.x+d.x*b,q.y+d.y*b,q.z+d.z*b);n.setXYZ(i,d.x,d.y,d.z)}return g});
export const ball=(d=1)=>memo('i'+d,()=>{const g=new T.IcosahedronGeometry(1,d);return smoothG(g)});
export const cyl=(a=1,b=1,n=8,h=1,o=false)=>memo('c'+[a,b,n,h,o],()=>new T.CylinderGeometry(a,b,1,n,h,o));
export const cone=(n=8,h=1)=>memo('k'+n+','+h,()=>new T.ConeGeometry(1,1,n,h));
export const tor=(t=.2,n=8,m=24,a=TAU)=>memo('t'+[t,n,m,a],()=>new T.TorusGeometry(1,t,n,m,a));
export const sph=(n=16,m=12,a=0,b=Math.PI)=>memo('s'+[n,m,a,b],()=>new T.SphereGeometry(1,n,m,0,TAU,a,b));
/* 같은 자리의 꼭짓점을 합쳐 매끈하게 */
export function smoothG(g){const a=g.attributes.position,map=new Map(),p=[],ix=[];for(let i=0;i<a.count;i++){const k=[a.getX(i),a.getY(i),a.getZ(i)].map(v=>Math.round(v*1e4)).join();let q=map.get(k);if(q===undefined){q=p.length/3;map.set(k,q);p.push(a.getX(i),a.getY(i),a.getZ(i))}ix.push(q)}const r=new T.BufferGeometry();r.setAttribute('position',new T.Float32BufferAttribute(p,3));r.setIndex(ix);r.computeVertexNormals();return r}
/* 나뭇가지처럼 휘는 관 */
export function tube(pts,rad,n=6){const p=[],nn=[],ix=[],up=new T.Vector3(0,1,.01),t=new T.Vector3(),a=new T.Vector3(),b=new T.Vector3();for(let i=0;i<pts.length;i++){const q=pts[i],q0=pts[Math.max(0,i-1)],q1=pts[Math.min(pts.length-1,i+1)];t.set(q1[0]-q0[0],q1[1]-q0[1],q1[2]-q0[2]).normalize();a.crossVectors(t,Math.abs(t.y)>.95?new T.Vector3(1,0,0):up).normalize();b.crossVectors(t,a);const r=typeof rad==='function'?rad(i/(pts.length-1)):rad;for(let k=0;k<n;k++){const w=k/n*TAU,c=Math.cos(w),s=Math.sin(w),x=a.x*c+b.x*s,y=a.y*c+b.y*s,z=a.z*c+b.z*s;p.push(q[0]+x*r,q[1]+y*r,q[2]+z*r);nn.push(x,y,z)}}for(let i=0;i<pts.length-1;i++)for(let k=0;k<n;k++){const A=i*n+k,B=i*n+(k+1)%n,D=A+n,F=B+n;ix.push(A,D,B,B,D,F)}const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setAttribute('normal',new T.Float32BufferAttribute(nn,3));g.setIndex(ix);return g}
/* 돌리는 단면 */
export const lathe=(pts,n=16)=>new T.LatheGeometry(pts.map(p=>new T.Vector2(p[0],p[1])),n);
/* 스스로 빛나는 부분은 꼭짓점 색의 네 번째 값으로 */
export const GLOW={vh:'attribute float aW;varying float vG;',fh:'varying float vG;',fe:'totalEmissiveRadiance+=diffuseColor.rgb*vG*(.35+uNight*1.6);diffuseColor.a=1.;'};
export const SWAY='float sw=sin(uT*1.4+transformed.x*.13+transformed.z*.17)+.5*sin(uT*2.9+transformed.z*.4);transformed.x+=sw*aW*.12*uWind;transformed.z+=sw*aW*.07*uWind;';
/* 한 번 세우면 안 움직이는 물건 */
let PM;export const propMat=()=>PM||(PM=mat({vh:GLOW.vh,fh:GLOW.fh,fe:GLOW.fe,vb:'#include <begin_vertex>\nvG=color.a;'+SWAY,wrap:.18,side:T.DoubleSide}));
let PD;export const propDepth=()=>PD||(PD=depthMat({vh:'attribute float aW;',vb:'#include <begin_vertex>\n'+SWAY,side:T.DoubleSide}));
export function prop(mold,x=0,y=0,z=0,ry=0,cast=true){const m=new T.Mesh(mold.build?mold.build():mold,propMat());m.position.set(x,y,z);m.rotation.y=ry;m.castShadow=cast;m.receiveShadow=true;m.customDepthMaterial=propDepth();return m}
