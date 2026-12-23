// 기획 한 장에 쓸 그림. 게임이 아니라 그림판이다
import T from '/src/three.js';
import{prop,U}from'/src/gfx.js';
const P=new URLSearchParams(location.search),K=P.get('k'),W=+P.get('w'),H=+P.get('h'),SS=2;
const r=new T.WebGLRenderer({antialias:true,alpha:true,preserveDrawingBuffer:true});r.setPixelRatio(1);r.setSize(W*SS,H*SS,false);r.setClearColor(0,0);r.toneMapping=T.NeutralToneMapping;r.shadowMap.enabled=true;r.shadowMap.type=T.PCFSoftShadowMap;
const s=new T.Scene(),c=new T.PerspectiveCamera(24,W/H,1,900);U.uFog.value=0;U.uShade.value=0;U.uMute.value.w=0;U.uNight.value=.25;
const sun=(col,i,x,y,z,R,size=4096)=>{const l=new T.DirectionalLight(col,i);l.position.set(x,y,z);l.castShadow=true;const q=l.shadow;q.mapSize.set(size,size);q.bias=-.0006;q.normalBias=.06;q.camera.near=1;q.camera.far=R*8;q.camera.left=q.camera.bottom=-R;q.camera.right=q.camera.top=R;s.add(l,l.target);U.uSun.value.set(x,y,z).normalize();return l};
const look=(tx,ty,tz,d,pitch,yaw=0,fov=24)=>{c.fov=fov;c.position.set(tx+Math.sin(yaw)*Math.cos(pitch)*d,ty+Math.sin(pitch)*d,tz+Math.cos(yaw)*Math.cos(pitch)*d);c.lookAt(tx,ty,tz);c.updateProjectionMatrix();c.updateMatrixWorld()};
const V=new T.Vector3(),at=(x,y,z)=>{V.set(x,y,z).project(c);return[+((V.x*.5+.5)*100).toFixed(1),+((-V.y*.5+.5)*100).toFixed(1)]};
const ctx={T,s,c,r,U,sun,look,at,W,H,pt:{}};
await (await import(K==='world'?'/world.js':'/scene.js')).default(ctx,K);
r.compile(s,c);r.render(s,c);const cv=document.createElement('canvas');cv.width=W;cv.height=H;const g=cv.getContext('2d');g.imageSmoothingQuality='high';g.drawImage(r.domElement,0,0,W,H);
window.OUT={img:cv.toDataURL('image/webp',.9),pt:ctx.pt,tri:r.info.render.triangles};window.DONE=1;
