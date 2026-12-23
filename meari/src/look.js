// 풍경만 보는 시험용
import T from'./three.js';import*as I from'./island.js';import*as W from'./world.js';import{U}from'./gfx.js';
const c=document.getElementById('c'),r=new T.WebGLRenderer({canvas:c,antialias:true,preserveDrawingBuffer:true});r.setPixelRatio(1);r.setSize(innerWidth,innerHeight,false);r.toneMapping=T.NeutralToneMapping;r.toneMappingExposure=1;r.shadowMap.enabled=true;r.shadowMap.type=T.PCFSoftShadowMap;
const s=new T.Scene(),cam=new T.PerspectiveCamera(58,innerWidth/innerHeight,.4,9000);const t0=performance.now();for(const p of W.survey());const t1=performance.now();
const land=new W.Land(s),sky=W.makeSky(),sea=W.makeSea(),sun=new W.Sun(s);s.add(sky,sea);
let ext=[];const P=await import('./places.js');ext.push(await P.start(s));const F=await import('./flora.js');ext.push(await F.start(s,{}));for(const l of P.LEAF)F.bigLeaf(s,l);
window.LOOK={T,s,cam,I,W,U,r,land,sun,ext,go(x,z,up,yaw,pit,t,fov=58){const y=Math.max(I.height(x,z),0)+up;cam.fov=fov;cam.updateProjectionMatrix();cam.position.set(x,y,z);cam.rotation.set(pit,yaw,0,'YXZ');cam.updateMatrixWorld();const a=performance.now();land.settle(x,z);U.uT.value=40;const fx=x-Math.sin(yaw)*45,fz=z-Math.cos(yaw)*45;sun.set(t,fx,Math.max(I.height(fx,fz),0),fz,sea,99);sea.position.set(x,0,z);for(const f of P.LIVE)f(U.uT.value,.016,.2);for(const e of ext)e.update?.(cam,99,true);const b=performance.now();r.render(s,cam);return{land:Math.round(b-a),draw:Math.round(performance.now()-b),calls:r.info.render.calls,tri:r.info.render.triangles}}};
window.READY={survey:Math.round(t1-t0)};
