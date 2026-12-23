// 같은 모양 여러 개를 한 번에 그린다. 보이는 묶음만 추려서 채운다
import T from'./three.js';import{poolMat,poolDepth,wallMat,wallDepth}from'./gfx.js';
class Pool{constructor(s,g,cast,wall){this.s=s;this.g0=g;this.cast=cast;this.wall=wall;this.cap=0;this.c=0;this.m=null;this.grow(16)}
  grow(n){const old=this.m,g=this.g0.clone();const ai=new T.InstancedBufferAttribute(new Float32Array(n*4),4);ai.setUsage(T.DynamicDrawUsage);g.setAttribute('aI',ai);const m=new T.InstancedMesh(g,this.wall?wallMat():poolMat(),n);m.instanceMatrix.setUsage(T.DynamicDrawUsage);m.customDepthMaterial=this.wall?wallDepth():poolDepth();m.castShadow=this.cast;m.receiveShadow=true;m.frustumCulled=false;m.count=0;if(old){m.instanceMatrix.array.set(old.instanceMatrix.array);ai.array.set(this.ai.array);this.s.remove(old);old.geometry.dispose();old.dispose()}this.s.add(m);this.m=m;this.ai=ai;this.cap=n}}
export class Pools{constructor(scene,lib){this.s=new T.Group();scene.add(this.s);this.lib=lib;this.p=new Map()}
  get(k){let p=this.p.get(k);if(!p){const d=this.lib(k);if(!d)return null;p=new Pool(this.s,d.g,d.cast!==false,d.wall);this.p.set(k,p)}return p}
  /* lists: [[{k,m,a}...]...] */
  draw(lists){for(const p of this.p.values())p.c=0;for(const L of lists)for(const e of L){const p=this.get(e.k);if(!p)continue;if(p.c>=p.cap)p.grow(p.cap*2);p.m.instanceMatrix.array.set(e.m,p.c*16);p.ai.array.set(e.a,p.c*4);p.c++}
    for(const p of this.p.values()){p.m.count=p.c;p.m.visible=p.c>0;if(p.c){p.m.instanceMatrix.needsUpdate=true;p.ai.needsUpdate=true}}}
  dispose(){this.s.parent?.remove(this.s);for(const p of this.p.values()){p.m.geometry.dispose();p.m.dispose()}}}
const M=new T.Matrix4(),P=new T.Vector3(),Q=new T.Quaternion(),S=new T.Vector3(),UP=new T.Vector3(0,1,0);
export const place=(k,x,y,z,ry=0,s=1,tint=0,sy)=>{Q.setFromAxisAngle(UP,ry);M.compose(P.set(x,y,z),Q,S.set(s,sy??s,s));return{k,m:new Float32Array(M.elements),a:[0,0,Math.abs(Math.sin(x*12.9+z*78.2))%1,tint]}};
