// 빛, 그림자, 바람을 모든 물체가 똑같이 쓰게 하는 곳. 모양 만드는 도구도 여기 있다
import T from'./three.js';import{pnoise,clamp,TAU}from'./base.js';
export const LAMPS=8,HUES=12;
export const U={uT:{value:0},uN:{value:null},uNight:{value:0},uWind:{value:1},uShade:{value:.16},uSun:{value:new T.Vector3(.4,.8,.4)},uGlow:{value:new T.Color('#fff2cf')},
  uSee:{value:new T.Vector4(0,-99,0,0)},uLamp:{value:Array.from({length:LAMPS},()=>new T.Vector4(0,-99,0,0))},uCut:{value:new T.Vector4()},uWet:{value:0},uSnow:{value:0},
  /* 색 돌아오기: uPale 1이면 색 빠진 동네. uHue 는 색 돌아온 동그라미들. uAll 은 온 동네. uPow 는 전기 */
  uPale:{value:0},uAll:{value:0},uPow:{value:1},uEdge:{value:0},uHue:{value:Array.from({length:12},()=>new T.Vector4(0,0,0,0))},uVoid:{value:new T.Vector4(-999,-999,9999,9999)},uPaper:{value:new T.Color('#f4ecd8')}};
/* 되풀이 소음 그림: r 큰 덩어리, g 다른 덩어리, b 결, a 잔 알갱이 */
{const n=256,d=new Uint8Array(n*n*4),o=(x,y,p,k,s)=>{let v=0,a=.5,f=p;for(let i=0;i<k;i++){v+=pnoise(x*f,y*f,f,s+i*7)*a;a*=.5;f*=2}return v};
 for(let j=0;j<n;j++)for(let i=0;i<n;i++){const x=i/n,y=j/n,q=(j*n+i)*4;d[q]=clamp(.5+o(x,y,4,5,1)*.95)*255;d[q+1]=clamp(.5+o(x,y,6,4,50)*.95)*255;d[q+2]=clamp(1-Math.abs(o(x,y,8,3,90))*2.6)*255;d[q+3]=clamp(.5+o(x,y,32,2,130)*1.1)*255}
 const t=new T.DataTexture(d,n,n,T.RGBAFormat);t.wrapS=t.wrapT=T.RepeatWrapping;t.minFilter=T.LinearMipmapLinearFilter;t.magFilter=T.LinearFilter;t.generateMipmaps=true;t.anisotropy=4;t.needsUpdate=true;U.uN.value=t}
export const HEAD=`uniform float uT,uNight,uWind,uShade,uWet,uSnow;uniform vec3 uSun,uGlow;uniform sampler2D uN;uniform vec4 uSee,uLamp[${LAMPS}],uCut,uHue[${HUES}],uVoid;uniform float uPale,uAll,uPow,uEdge;uniform vec3 uPaper;`;
export const TOOL=`
float b2(vec2 a){a=floor(a);return fract(a.x/2.+a.y*a.y*.75);}
float b4(vec2 a){return b2(.5*a)*.25+b2(a);}
/* 사람을 가리는 건 비쳐 보이게 */
void seeThrough(){if(uSee.w<.01)return;vec3 ab=uSee.xyz-cameraPosition;float L=length(ab);ab/=L;vec3 p=vW-cameraPosition;float t=dot(p,ab);if(t>L-.75)return;float r=length(p-ab*t);float k=(1.-smoothstep(1.15,2.15,r))*uSee.w;if(k*.9>b4(gl_FragCoord.xy))discard;}
vec3 lampGlow(){vec3 k=vec3(0.);for(int i=0;i<${LAMPS};i++){float R=uLamp[i].w;if(R<.1)continue;vec3 d=uLamp[i].xyz-vW;float q=dot(d,d)/(R*R);if(q<1.){q=1.-q;k+=q*q;}}return min(k,vec3(1.5))*vec3(1.,.60,.26);}
/* 여기 색이 얼마나 돌아왔나 */
float hueAt(){if(uPale<.001)return 1.;float k=uAll,n=texture2D(uN,vW.xz*.055).r*.6+texture2D(uN,vW.xz*.19).g*.4;for(int i=0;i<${HUES};i++){float R=uHue[i].w;if(R<.1)continue;float d=distance(vW.xz,uHue[i].xz)+(n-.5)*min(R,9.)*.62;k=max(k,1.-smoothstep(R-1.6,R,d));}return mix(1.,k,uPale);}
float cloudShade(){vec2 p=(vW.xz+uSun.xz*30.)*.0042+vec2(uT*.0040,uT*.0016);float n=texture2D(uN,p).r*.7+texture2D(uN,p*2.3+.3).g*.3;return mix(1.-uShade,1.,1.-smoothstep(.5,.62,n));}`;
/* 재질 하나를 만든다. 갈고리: vh 꼭짓점 머리, vn 방향 뒤, vb 자리, fh 조각 머리, f0 조각 맨 앞, fc 색 뒤, fe 스스로 빛남 */
export function mat(o={}){
  const m=new T.MeshLambertMaterial({color:o.color??0xffffff,vertexColors:o.vc??true,side:o.side??T.FrontSide,transparent:!!o.transparent,opacity:o.opacity??1,alphaTest:o.alphaTest??0,map:o.map??null,depthWrite:o.depthWrite??true});
  const key=[o.vh,o.vn,o.vb,o.fh,o.f0,o.fc,o.fe,o.wrap,o.rim,o.see,o.cut,o.pure,o.own,o.nov].join('|');m.customProgramCacheKey=()=>key;
  m.onBeforeCompile=s=>{Object.assign(s.uniforms,U,o.u||{});
    s.vertexShader=s.vertexShader.replace('#include <common>',`#include <common>\n${HEAD}\nvarying vec3 vW;${o.vh||''}`)
      .replace('#include <beginnormal_vertex>',`#include <beginnormal_vertex>\n${o.vn||''}`)
      .replace('#include <begin_vertex>',o.vb||'#include <begin_vertex>')
      .replace('#include <project_vertex>','#include <project_vertex>\n{vec4 wq=vec4(transformed,1.);\n#ifdef USE_INSTANCING\nwq=instanceMatrix*wq;\n#endif\nvW=(modelMatrix*wq).xyz;}');
    const w=(o.wrap??.22).toFixed(3);
    s.fragmentShader=s.fragmentShader.replace('#include <common>',`#include <common>\n${HEAD}\nvarying vec3 vW;${TOOL}${o.fh||''}`)
      .replace('#include <clipping_planes_fragment>',`#include <clipping_planes_fragment>\n${o.see?'seeThrough();':''}${o.f0||''}`)
      .replace('#include <lights_lambert_pars_fragment>',T.ShaderChunk.lights_lambert_pars_fragment.replace('saturate( dot( geometryNormal, directLight.direction ) )',`saturate((dot(geometryNormal,directLight.direction)+${w})/(1.+${w}))`))
      .replace('#include <color_fragment>',`#include <color_fragment>\n${o.fc||''}`)
      .replace('#include <emissivemap_fragment>',`#include <emissivemap_fragment>\nvec3 gL=lampGlow();totalEmissiveRadiance+=(mix(diffuseColor.rgb,vec3(dot(diffuseColor.rgb,vec3(.4,.45,.15))),.22)*gL*vec3(.98,.73,.5)+gL.r*vec3(.075,.013,.0))*uNight;\n${o.fe||''}`)
      .replace('#include <lights_fragment_end>',`#include <lights_fragment_end>\nreflectedLight.directDiffuse*=cloudShade();`+(o.rim?`{vec3 V=normalize(vViewPosition);float r=pow(1.-saturate(dot(normal,V)),3.);reflectedLight.directDiffuse+=diffuseColor.rgb*uGlow*r*${o.rim.toFixed(2)};}`:'')+(o.pure?`{vec3 q=reflectedLight.directDiffuse/max(diffuseColor.rgb,vec3(.02));reflectedLight.directDiffuse=mix(reflectedLight.directDiffuse,diffuseColor.rgb*dot(q,vec3(.34,.42,.24)),${o.pure.toFixed(2)});}`:''))
      .replace('#include <opaque_fragment>',`{float l=dot(outgoingLight,vec3(.30,.55,.15));outgoingLight=mix(outgoingLight,l*vec3(.66,.86,1.38),uNight*.40*(1.-min(1.,gL.r*1.3)));float g1=clamp(gL.r*1.15,0.,1.)*uNight;outgoingLight=mix(outgoingLight,l*vec3(1.42,.90,.34),g1*.27);}
{float hk=${o.own?`max(hueAt(),${o.own})`:'hueAt()'};if(hk<.999){float l=dot(outgoingLight,vec3(.32,.56,.12));l=l*.80+.085;vec3 old=l*vec3(1.05,.985,.865);outgoingLight=mix(old,outgoingLight,hk);outgoingLight+=vec3(1.,.86,.5)*uEdge*smoothstep(.02,.4,hk)*(1.-smoothstep(.4,.98,hk));}}\n#include <opaque_fragment>`)
      .replace('#include <colorspace_fragment>',`#include <colorspace_fragment>\n${o.nov?'':'{vec2 e=max(uVoid.xy-vW.xz,vW.xz-uVoid.zw);float v=max(e.x,e.y)+(texture2D(uN,vW.xz*.06).r-.5)*5.;gl_FragColor.rgb=mix(gl_FragColor.rgb,uPaper,smoothstep(-3.4,-.4,v));}'}`)};
  return m}
export function depthMat(o){const m=new T.MeshDepthMaterial({depthPacking:T.RGBADepthPacking,side:o.side??T.FrontSide});const key='d'+[o.vh,o.vb].join('|');m.customProgramCacheKey=()=>key;m.onBeforeCompile=s=>{Object.assign(s.uniforms,U,o.u||{});s.vertexShader=s.vertexShader.replace('#include <common>',`#include <common>\n${HEAD}\n${o.vh||''}`).replace('#include <begin_vertex>',o.vb||'#include <begin_vertex>')};return m}
/* 여러 모양을 색칠해서 하나로 합친다 */
const M=new T.Matrix4(),N3=new T.Matrix3(),V=new T.Vector3(),CA=new T.Color(),CB=new T.Color(),E=new T.Euler(),Q=new T.Quaternion(),P=new T.Vector3(),S=new T.Vector3();
export class Mold{constructor(){this.p=[];this.n=[];this.c=[];this.w=[];this.i=[];this.k=0;this.m4=null}
  /* o: p 자리, r 돌림, s 크기, c 아래색, c2 위색, w 흔들림, g 빛남(0..1), f 꼭짓점 손질 */
  add(g,o={}){const a=g.attributes.position,b=g.attributes.normal,ix=g.index;const r=o.r||[0,0,0];E.set(r[0],r[1],r[2],r[3]||'XYZ');Q.setFromEuler(E);P.set(...(o.p||[0,0,0]));const s=o.s??1;Array.isArray(s)?S.set(...s):S.set(s,s,s);M.compose(P,Q,S);if(o.m)M.premultiply(o.m);if(this.m4)M.premultiply(this.m4);N3.getNormalMatrix(M);
    CA.set(o.c??'#fff');CB.set(o.c2??o.c??'#fff');if(!g.boundingBox)g.computeBoundingBox();const y0=g.boundingBox.min.y,y1=Math.max(y0+.001,g.boundingBox.max.y),base=this.k,cv=g.userData&&g.userData.col;
    for(let i=0;i<a.count;i++){V.fromBufferAttribute(a,i);const t=clamp((V.y-y0)/(y1-y0));if(o.f)o.f(V,i);V.applyMatrix4(M);this.p.push(V.x,V.y,V.z);const wx=V.x,wy=V.y,wz=V.z;V.fromBufferAttribute(b,i).applyMatrix3(N3).normalize();this.n.push(V.x,V.y,V.z);
      if(cv)this.c.push(cv[i*3],cv[i*3+1],cv[i*3+2],o.g??0);else this.c.push(CA.r+(CB.r-CA.r)*t,CA.g+(CB.g-CA.g)*t,CA.b+(CB.b-CA.b)*t,o.g??0);this.w.push(typeof o.w==='function'?o.w(wx,wy,wz,t):o.w??0)}
    if(ix)for(let i=0;i<ix.count;i++)this.i.push(ix.getX(i)+base);else for(let i=0;i<a.count;i++)this.i.push(i+base);this.k+=a.count;return this}
  build(){const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(this.p,3));g.setAttribute('normal',new T.Float32BufferAttribute(this.n,3));g.setAttribute('color',new T.Float32BufferAttribute(this.c,4));g.setAttribute('aW',new T.Float32BufferAttribute(this.w,1));g.setIndex(this.k>65535?new T.Uint32BufferAttribute(this.i,1):new T.Uint16BufferAttribute(this.i,1));g.computeBoundingSphere();g.computeBoundingBox();return g}}
const G={};const memo=(k,f)=>G[k]||(G[k]=f());
export const box=(b=0)=>memo('b'+b,()=>{if(!b)return new T.BoxGeometry(1,1,1);const g=new T.BoxGeometry(1,1,1,3,3,3),a=g.attributes.position,n=g.attributes.normal,v=new T.Vector3();for(let i=0;i<a.count;i++){v.fromBufferAttribute(a,i);const q=v.clone();for(const k of['x','y','z'])q[k]=Math.sign(v[k])*(.5-b);const d=v.clone().sub(q);if(Math.abs(v.x)<.4)d.x=0;if(Math.abs(v.y)<.4)d.y=0;if(Math.abs(v.z)<.4)d.z=0;d.normalize();a.setXYZ(i,q.x+d.x*b,q.y+d.y*b,q.z+d.z*b);n.setXYZ(i,d.x,d.y,d.z)}return g});
/* 모서리만 살짝 깎은 상자. 벽돌이나 판자처럼 여러 개 쓸 때 */
export const chip=()=>memo('chip',()=>{const b=.06,s=.5,p=[],n=[],ix=[];const F=[[1,0,0],[-1,0,0],[0,1,0],[0,-1,0],[0,0,1],[0,0,-1]];for(const f of F){const a=f[0]?[0,1,0]:[1,0,0],c=[f[1]*a[2]-f[2]*a[1],f[2]*a[0]-f[0]*a[2],f[0]*a[1]-f[1]*a[0]],k=p.length/3;for(const[u,v]of[[-1,-1],[1,-1],[1,1],[-1,1]]){const q=[0,1,2].map(i=>f[i]*s+a[i]*u*(s-b)+c[i]*v*(s-b)),m=[0,1,2].map(i=>f[i]+a[i]*u*.45+c[i]*v*.45),l=Math.hypot(...m);p.push(...q);n.push(...m.map(e=>e/l))}ix.push(k,k+1,k+2,k,k+2,k+3)}const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setAttribute('normal',new T.Float32BufferAttribute(n,3));g.setIndex(ix);return g});
export const ball=(d=1)=>memo('i'+d,()=>smoothG(new T.IcosahedronGeometry(1,d)));
export const cyl=(a=1,b=1,n=8,o=false)=>memo('c'+[a,b,n,o],()=>new T.CylinderGeometry(a,b,1,n,1,o));
export const cone=(n=8)=>memo('k'+n,()=>new T.ConeGeometry(1,1,n,1));
export const tor=(t=.2,n=8,m=24,a=TAU)=>memo('t'+[t,n,m,a],()=>new T.TorusGeometry(1,t,n,m,a));
export const sph=(n=16,m=12,a=0,b=Math.PI)=>memo('s'+[n,m,a,b],()=>new T.SphereGeometry(1,n,m,0,TAU,a,b));
export function smoothG(g){const a=g.attributes.position,map=new Map(),p=[],ix=[];for(let i=0;i<a.count;i++){const k=[a.getX(i),a.getY(i),a.getZ(i)].map(v=>Math.round(v*1e4)).join();let q=map.get(k);if(q===undefined){q=p.length/3;map.set(k,q);p.push(a.getX(i),a.getY(i),a.getZ(i))}ix.push(q)}const r=new T.BufferGeometry();r.setAttribute('position',new T.Float32BufferAttribute(p,3));r.setIndex(ix);r.computeVertexNormals();return r}
export function tube(pts,rad,n=6){const p=[],nn=[],ix=[],up=new T.Vector3(0,1,.01),t=new T.Vector3(),a=new T.Vector3(),b=new T.Vector3();for(let i=0;i<pts.length;i++){const q=pts[i],q0=pts[Math.max(0,i-1)],q1=pts[Math.min(pts.length-1,i+1)];t.set(q1[0]-q0[0],q1[1]-q0[1],q1[2]-q0[2]).normalize();a.crossVectors(t,Math.abs(t.y)>.95?new T.Vector3(1,0,0):up).normalize();b.crossVectors(t,a);const r=typeof rad==='function'?rad(i/(pts.length-1)):rad;for(let k=0;k<n;k++){const w=k/n*TAU,c=Math.cos(w),s=Math.sin(w),x=a.x*c+b.x*s,y=a.y*c+b.y*s,z=a.z*c+b.z*s;p.push(q[0]+x*r,q[1]+y*r,q[2]+z*r);nn.push(x,y,z)}}for(let i=0;i<pts.length-1;i++)for(let k=0;k<n;k++){const A=i*n+k,B=i*n+(k+1)%n,D=A+n,F=B+n;ix.push(A,D,B,B,D,F)}const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setAttribute('normal',new T.Float32BufferAttribute(nn,3));g.setIndex(ix);return g}
export const lathe=(pts,n=16)=>new T.LatheGeometry(pts.map(p=>new T.Vector2(p[0],p[1])),n);
/* 기와지붕 한 채. w 용마루 쪽, d 처마 쪽 */
export function roofG(w,d,rh,ov=.7,lift=.5,c='#b5523f',c2='#d9805a',thin=false){const nu=Math.max(8,Math.round(w*2.2)),nt=10,p=[],col=[],ix=[],A=new T.Color(c),B=new T.Color(c2);for(let k=0;k<2;k++)for(let j=0;j<=nt;j++)for(let i=0;i<=nu;i++){const u=i/nu*2-1,t=j/nt*2-1,y=rh*(1-Math.pow(Math.abs(t),1.18))+lift*Math.pow(Math.abs(u),3.4)*(.45+.55*Math.abs(t))-(k?.15:0);p.push(u*(w/2+ov),y,t*(d/2+ov));const h=((i*73856093^j*19349663)>>>3)%97/97,q=k?.62:1,m=clamp(1-Math.abs(t));col.push((A.r+(B.r-A.r)*m)*q,(A.g+(B.g-A.g)*m)*q,(A.b+(B.b-A.b)*m)*q)}
  const row=nu+1,o=(nt+1)*row;for(let j=0;j<nt;j++)for(let i=0;i<nu;i++){const a=j*row+i;ix.push(a,a+row,a+1,a+1,a+row,a+row+1);const b=a+o;ix.push(b,b+1,b+row,b+1,b+row+1,b+row)}
  for(let i=0;i<nu;i++){let a=i,b=i+o;ix.push(a,a+1,b,a+1,b+1,b);a=nt*row+i;b=a+o;ix.push(a,b,a+1,a+1,b,b+1)}for(let j=0;j<nt;j++){let a=j*row,b=a+o;ix.push(a,b,a+row,a+row,b,b+row);a=j*row+nu;b=a+o;ix.push(a,a+row,b,a+row,b+row,b)}
  const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setIndex(ix);g.computeVertexNormals();g.userData={col};return g}
/* 스스로 빛나는 부분은 꼭짓점 색의 네 번째 값으로. 낮에는 은은하게, 밤에는 밝게 */
const GV='varying float vG;',GF='totalEmissiveRadiance+=diffuseColor.rgb*vG*(.30+uNight*1.5)*mix(1.,uPow,step(.5,uNight));diffuseColor.a=1.;';
/* 한 개씩 세우는 물건 */
let PM;export const propMat=()=>PM||(PM=mat({vh:'attribute float aW;'+GV,fh:GV,fe:GF,vb:'#include <begin_vertex>\nvG=color.a;float sw=sin(uT*1.4+transformed.x)+.5*sin(uT*2.9+transformed.z);transformed.x+=sw*aW*.12*uWind;transformed.z+=sw*aW*.07*uWind;',wrap:.24,side:T.DoubleSide,see:true}));
/* 전기가 나가도 빛나는 것: 촛불, 물 담은 병 */
let LM;export const litMat=()=>LM||(LM=mat({vh:'attribute float aW;'+GV,fh:GV,fe:'totalEmissiveRadiance+=diffuseColor.rgb*vG*(.45+uNight*.9);diffuseColor.a=1.;',vb:'#include <begin_vertex>\nvG=color.a;',wrap:.3,side:T.DoubleSide,own:'1.'}));
let OM;export const ownMat=()=>OM||(OM=mat({vh:'attribute float aW;'+GV,fh:GV,fe:GF,vb:'#include <begin_vertex>\nvG=color.a;',wrap:.3,rim:.35,side:T.DoubleSide,see:false,own:'1.'}));
export function prop(mold,x=0,y=0,z=0,ry=0,cast=true){const m=new T.Mesh(mold.build?mold.build():mold,propMat());m.position.set(x,y,z);m.rotation.y=ry;m.castShadow=cast;m.receiveShadow=true;return m}
/* 여러 개를 한 번에 그리는 물건. aI = (시작한 때, 움직임, 제각각, 밝기)  움직임: 1 뿅 나타남, 2 흔들, 3 쓰러짐, 4 쏙 사라짐 */
const PV=`#include <begin_vertex>
float it=uT-aI.x;if(aI.y>.5&&it<5.){if(aI.y<1.5){float s=it<0.?0.:1.-exp(-7.5*it)*cos(13.*it);transformed*=vec3(mix(s,1.,.2)*step(.001,abs(s)),s,mix(s,1.,.2)*step(.001,abs(s)));}
 else if(aI.y<2.5)transformed.x+=transformed.y*sin(it*36.)*exp(-it*6.)*.10;
 else if(aI.y<3.5){float a=min(1.5,it*it*1.9);if(it>.89)a+=sin((it-.89)*20.)*exp(-(it-.89)*7.)*.08;float c=cos(a),s=sin(a);transformed.xy=vec2(transformed.x*c+transformed.y*s,-transformed.x*s+transformed.y*c);}
 else transformed*=max(0.,1.-it*4.);}
{float sw=sin(uT*1.4+aI.z*6.283)+.5*sin(uT*2.9+aI.z*17.);transformed.x+=sw*aW*.12*uWind;transformed.z+=sw*aW*.07*uWind;}`;
const PH='attribute float aW;attribute vec4 aI;';
let IM,ID;export const poolMat=()=>IM||(IM=mat({vh:PH+GV+'varying float vTi;',fh:GV+'varying float vTi;',fc:'diffuseColor.rgb*=1.+vTi;',fe:GF,vb:PV+'\nvG=color.a;vTi=aI.w;',wrap:.26,side:T.DoubleSide,see:true}));
export const poolDepth=()=>ID||(ID=depthMat({vh:PH,vb:PV,side:T.DoubleSide}));
/* 벽. 사람이 든 집의 앞쪽 벽은 스르르 낮아진다. aI = (시작, 움직임, 집 번호*256+안쪽 방향, 밝기), uCut = (집 번호, 앞쪽 방향, 정도, 0) */
const WV=PV.replace(/\{float sw=[^}]*\}/,'')+`{int id=int(floor(aI.z/256.)),mk=int(mod(aI.z,256.));if(uCut.z>.001&&id>0&&id==int(uCut.x+.5)&&(mk&int(uCut.y+.5))!=0)transformed.y*=mix(1.,.13,uCut.z);}`;
let WM,WD2;export const wallMat=()=>WM||(WM=mat({vh:PH+GV+'varying float vTi;',fh:GV+'varying float vTi;',fc:'diffuseColor.rgb*=1.+vTi;',fe:GF,vb:WV+'\nvG=color.a;vTi=aI.w;',wrap:.24,side:T.DoubleSide,see:true}));
export const wallDepth=()=>WD2||(WD2=depthMat({vh:PH,vb:WV,side:T.DoubleSide}));
/* 지붕. uFd 만큼 성기게 사라진다. uSt 0 짚 1 판자 2 기와. aW = 용마루에서 떨어진 만큼+10, 부호는 용마루 방향 */
const RF=`{float ra=abs(vR.x);if(ra>9.5){float d=(ra-10.)*1.14,u=vR.y,k=1.-smoothstep(.05,.17,fwidth(d));vec3 c=diffuseColor.rgb;float g=1.;
if(uSt<.5){float a=texture2D(uN,vec2(u*1.7,d*.09)).a,n=texture2D(uN,vec2(u*.31,d*.11)).g;float w=fract(d/.58+(n-.5)*.42);g=(.80+.40*a)*mix(.70,1.04,smoothstep(0.,.26,w));}
else if(uSt<1.5){float r=floor(d/.36),f=fract(d/.36),o=fract(sin(r*37.7)*91.3),e=u/1.7+o,q=fract(sin(floor(e)*12.9+r*78.2)*437.5),z=fract(e);g=(.84+.26*q)*(.93+.14*texture2D(uN,vec2(u*.10,d*1.6)).b);g*=mix(.62,1.,smoothstep(0.,.17,f));g*=1.-.30*(1.-smoothstep(.0,.018,min(z,1.-z)));}
else{float s=.36,r=floor(d/s),f=fract(d/s),a=u/.32+mod(r,2.)*.5,b=u/.32+mod(r-1.,2.)*.5,xb=fract(b)-.5,xa=fract(a)-.5,bl=.36*sqrt(max(0.,1.-4.*xb*xb));bool up=f<bl;float id=up?floor(b)*17.+(r-1.)*5.:floor(a)*17.+r*5.,x=up?xb:xa;g=(.86+.20*fract(sin(id)*4375.8))*(1.05-.42*x*x*2.);g*=up?mix(1.,1.16,smoothstep(bl-.12,bl,f)):mix(.60,1.,smoothstep(bl,bl+.30,f));}
c*=mix(.95,g,k);diffuseColor.rgb=c;}}`;
export const roofMat=(u,st=2)=>mat({vh:'attribute float aW;varying vec2 vR;'+GV,fh:GV+'uniform float uFd,uSt;varying vec2 vR;',f0:'if(uFd>b4(gl_FragCoord.xy)*.98+.01)discard;',fc:RF,fe:GF,vb:'#include <begin_vertex>\nvG=color.a;vR=vec2(aW,aW<0.?position.z:position.x);',wrap:.24,side:T.DoubleSide,see:true,u:{uFd:u,uSt:{value:st}}});
