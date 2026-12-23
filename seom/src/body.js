// 사람 한 명: 몸, 손에 든 것, 머리 위 이름과 말풍선
import T from'./three.js';import{Avatar}from'./avatar.js';import{propMat}from'./gfx.js';import{lib}from'./world.js';import{G}from'./g.js';import{clamp,lerp,smooth}from'./base.js';
const M=new T.Matrix4(),O=new T.Matrix4(),Q=new T.Quaternion(),E=new T.Euler(),P=new T.Vector3(),S=new T.Vector3(1,1,1);
const GEO={};export const toolGeo=k=>GEO[k]||(GEO[k]=lib(k)?.g);
/* 손에 쥔 각도. 연장마다 조금씩 다르다 */
const GRIP={t_can:[-.1,0,0,1.0],t_rod:[1.15,0,0,1],t_shovel:[2.9,0,0,1],t_torch:[1.5,0,0,1],i:[1.2,0,0,.5]};
export class Body{
  constructor(look,cast=true){this.a=new Avatar(G.V.s,{...look,i:99},cast);this.a.g.scale.setScalar(1.12);this.tool=null;this.hold='';this.el=null;this.s={mode:'walk',sp:0}}
  dress(l){this.a.dress({...l,i:99})}
  set(k){if(k===this.hold)return;this.hold=k;if(this.tool){this.a.g.remove(this.tool);this.tool=null}const g=k&&toolGeo(k);if(g){const m=this.tool=new T.Mesh(g,propMat());m.castShadow=true;m.matrixAutoUpdate=false;m.frustumCulled=false;this.a.g.add(m)}}
  update(dt,s,x,y,z,yaw){const a=this.a;a.update(dt,s);a.bn[11].makeScale(0,0,0);a.place(x,y,z,yaw);if(this.tool){const g=GRIP[this.hold]||(this.hold[0]==='i'?GRIP.i:[1.35,0,0,1]);O.compose(P.set(.047,-.255,.03),Q.setFromEuler(E.set(g[0]+(s.tilt||0),g[1],g[2])),S.setScalar(g[3]*.92));this.tool.matrix.multiplyMatrices(a.bn[5],O);this.tool.matrixWorldNeedsUpdate=true}this.x=x;this.y=y;this.z=z}
  dispose(){this.a.dispose();this.el?.remove()}}
