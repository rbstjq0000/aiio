// 동네 사람들. 색이 빠진 동안은 사진처럼 굳어 있고, 색이 돌아오면 움직인다
import T from'./three.js';import{G,fire}from'./g.js';import{Avatar}from'./avatar.js';import{clamp,damp,angDiff,lerp,TAU}from'./base.js';import{el,TM,sub}from'./talk.js';import{U}from'./gfx.js';
const R=Math.random;
export const LOOK={
 mom:{s:0,hr:'ppo',hc:'#3a2a2a',top:'flower',c1:'#e8a0a8',c2:'#fff3e0',bot:'mompe',bc:'#6a5a8a',sh:'#e8e4da',ex:'apron'},
 dad:{s:1,hr:'ibal',hc:'#2c2428',top:'suit',c1:'#6f7560',c2:'#a04a38',bot:'pants',bc:'#565a4c',sh:'#4a3a32',mu:1},
 sis:{s:0,hr:'yang',hc:'#33262a',rb:'#5f86c8',top:'school',c1:'#4a5a8a',c2:'#ffffff',bot:'skirt',bc:'#4a5a8a',sh:'#ffffff'},
 sang:{s:1,hr:'baga',hc:'#4a342a',top:'stripe',c1:'#f0a53a',c2:'#fff6e0',bot:'half',bc:'#7a6a4a',sh:'#e8e4da'},
 deok:{s:2,hr:'ggakka',hc:'#2c2428',top:'nanning',c1:'#ffffff',c2:'#ffffff',bot:'half',bc:'#3f6fa8',sh:'#3a3a42'},
 eun:{s:0,hr:'yang',hc:'#4a2f28',rb:'#ff7a8a',top:'bib',c1:'#fff0c8',c2:'#fff0c8',bot:'skirt',bc:'#e8708a',sh:'#ff8a9a'},
 mak:{s:3,hr:'mung',hc:'#5a4030',top:'tee',c1:'#8fc8a0',c2:'#fff6e0',bot:'half',bc:'#c89a5a',sh:'#f2cf5a'},
 grand:{s:1,hr:'baek',hc:'#e8e4de',bd:1,top:'durumagi',c1:'#f2ecdc',c2:'#ffffff',bot:'pants',bc:'#e0d8c4',sh:'#e8e4da'},
 shop:{s:1,hr:'ppo',hc:'#5a3a30',top:'cardi',c1:'#c8544a',c2:'#ffe8c0',bot:'mompe',bc:'#4a6a5a',sh:'#8a6a5a',gl:2},
 barb:{s:0,hr:'ibal',hc:'#3a3036',top:'suit',c1:'#f4f7f6',c2:'#4f86b8',bot:'pants',bc:'#4a5a6a',sh:'#3a3036',mu:1,ex:'towel'},
 rice:{s:2,hr:'ibal',hc:'#2c2428',top:'nanning',c1:'#f0ece0',c2:'#ffffff',bot:'pants',bc:'#6a5a4a',sh:'#4a3a32',ex:'towel',cap:'cap',cc:'#5a6a4a'},
 dal:{s:2,hr:'ibal',hc:'#8a8480',top:'coat',c1:'#a8764a',c2:'#f0e0c0',bot:'pants',bc:'#5a4a42',sh:'#4a3a32',cap:'cap',cc:'#8a5a3a'},
 fix:{s:0,hr:'ibal',hc:'#33262a',top:'cardi',c1:'#7a8ab0',c2:'#e8e0d0',bot:'pants',bc:'#5a5a62',sh:'#4a3a32',gl:1},
 baby:{s:3,hr:'dan',hc:'#5a3a30',top:'flower',c1:'#9ac0d8',c2:'#ffffff',bot:'dress',bc:'#9ac0d8',sh:'#e8b8a8'},
 tong:{s:1,hr:'ibal',hc:'#5a5450',top:'suit',c1:'#7a6a4a',c2:'#c8433a',bot:'pants',bc:'#4a4a42',sh:'#3a3036',gl:1},
 aj1:{s:2,hr:'ppo',hc:'#2c2428',top:'flower',c1:'#7fb88a',c2:'#fff3e0',bot:'mompe',bc:'#8a5a7a',sh:'#e8e4da'},
 aj2:{s:0,hr:'ppo',hc:'#4a2f28',top:'cardi',c1:'#e0a13f',c2:'#fff6e0',bot:'mompe',bc:'#4a5a7a',sh:'#c8544a'},
 hal:{s:1,hr:'jjok',hc:'#d8d4ce',top:'cardi',c1:'#8a7ab0',c2:'#f2ecdc',bot:'skirt',bc:'#6a5a6a',sh:'#e8e4da'},
 yj:{s:0,hr:'ppo',hc:'#8a4a3a',top:'check',c1:'#a85a8a',c2:'#f0c8e0',bot:'skirt',bc:'#4a3a52',sh:'#d85a7a'}};
/* 키 차이만큼 올려다보고 내려다본다 */
export const gaze=(a,b)=>{const d=Math.hypot(a.x-b.x,a.z-b.z);if(d>3||d<.3)return 0;const h=o=>(o.y||0)+(o.dy||0)+(o.emo==='sit'?.92:1.2)*(o.sc||1);return clamp((h(a)-h(b))/Math.max(d,.8)*.55,-.34,.34)};
/* 장면 찍을 때 카메라가 어느 쪽인지 */
const HUG={hugk:1,hugd:1,piggy:1,back:1,sleep:1,bow:1};
export const tocam=o=>{if(!G.busy||!G.shot||o.path||o.sp>.3||HUG[o.emo]||o.hand)return 0;const c=G.V.c.position;return angDiff(o.yaw,Math.atan2(c.x-o.x,c.z-o.z))};
export class Folk{
  constructor(k,o){Object.assign(this,{k,y:0,yaw:0,vy:0,sp:0,turn:0,emo:null,et:R()*9,fz:true,sc:1,talk:0,act:null,path:null,home:null,t:R()*9,own:0,hide:false},o);this.a=new Avatar(G.V.s,{hu:LOOK[o.look||k],u:o.u||0});this.y=o.y??G.L.floor(this.x,this.z,G.L.ground(this.x,this.z)+.1);this.home=[this.x,this.y,this.z,this.yaw];this.yaw0=this.yaw;this.a.u.uOwn.value=0;this.pose()}
  pose(){this.a.g.scale.setScalar(this.sc);for(let i=0;i<24;i++)this.a.update(.05,{mode:'walk',sp:this.fsp||0,emo:this.emo,et:.6,beat:.2,bar:.1,act:this.act,face:this.ff,idle:false});this.a.place(this.x,this.y,this.z,this.yaw)}
  thaw(q){if(!this.fz)return;this.fz=false;if(!q){G.fx?.spark(this.x,this.y+1.1,this.z,7);this.jolt=.5}this.a.u.uOwn.value=1;fire('thaw',this)}
  face(o){this.want=Math.atan2(o.x-this.x,o.z-this.z)}
  back(){this.want=this.yaw0}
  walk(x,z,o={}){return new Promise(ok=>{const P=o.line?[[x,z]]:G.L.route(this.x,this.z,x,z,o.r||.25)||[];if(!P.length){ok();return}this.path={P,i:0,ok,v:o.v||2.4,t:0}})}
  at(x,z,yaw,y){this.x=x;this.z=z;this.y=y??G.L.floor(x,z,G.L.ground(x,z)+.1);if(yaw!=null){this.yaw=yaw;this.yaw0=yaw}this.want=null;this.path=null;this.a.place(this.x,this.y,this.z,this.yaw)}
  show(v){this.hide=!v;this.a.hide(!v)}
  update(dt){const a=this.a;a.g.visible=!this.hide&&Math.hypot(this.x-G.V.at.x,this.z-G.V.at.z)<30;if(!a.g.visible){if(this.path)this.step(dt);return}if(this.fz)return;this.t+=dt;this.et+=dt;this.talk=Math.max(0,this.talk-dt);this.step(dt);if(this.want!=null){const d=angDiff(this.yaw,this.want);this.yaw+=d*(1-Math.exp(-9*dt));if(Math.abs(d)<.02&&!this.path)this.want=null}
    const mv=this.talk>0&&(!this.emo||this.emo==='sit'||this.emo==='smile')&&Math.sin(this.t*17)+Math.sin(this.t*11.3)*.6>0?12:this.ff,y=this.jolt>0?(this.jolt-=dt,Math.sin(clamp(1-this.jolt/.5)*Math.PI)*.28):0;a.update(dt,{mode:'walk',sp:this.sp,emo:this.emo||(this.sp<.1?this.idle:null),et:this.et,beat:G.beat||0,bar:G.bar||0,act:this.act,face:mv,lift:this.lift,umb:this.umb,hand:this.hand,hx:G.busy&&G.me&&this.nod!==0?gaze(this,G.me):0,tc:tocam(this)});a.place(this.x,this.y+y+(this.dy||0),this.z,this.yaw);if(this.sc!==1)a.g.scale.setScalar(this.sc)}
  step(dt){const p=this.path;if(!p){this.sp=damp(this.sp,0,12,dt);return}const q=p.P[p.i],dx=q[0]-this.x,dz=q[1]-this.z,d=Math.hypot(dx,dz);if(d<.12||(p.i<p.P.length-1&&d<.3)){if(++p.i>=p.P.length){this.path=null;p.ok()}return}const v=Math.min(p.v,d/dt);this.sp=p.v;this.x+=dx/d*v*dt;this.z+=dz/d*v*dt;this.want=Math.atan2(dx,dz);const f=G.L.floor(this.x,this.z,this.y+.3);this.y=damp(this.y,f,14,dt)}
  bub(s,d=2.6){bubble(this,s,d,1.5*this.sc)}
  gone(){this.a.dispose()}
}
/* 머리 위 말풍선 */
const BB=[];export function bubble(o,s,d=2.4,h=1.5){for(const b of BB)if(b.o===o)b.t=99;const e=el('div','bub',sub(s));G.ui.wo.append(e);BB.push({o,e,t:0,d,h})}
const Q={};export function bubbles(dt){for(let i=BB.length-1;i>=0;i--){const b=BB[i];b.t+=dt;if(b.t>b.d){b.e.remove();BB.splice(i,1);continue}G.V.to(b.o.x,b.o.y+b.h,b.o.z,Q);const off=Q.z>1||Q.x<-60||Q.x>G.V.w+60;b.e.style.display=off?'none':'';b.e.style.transform=`translate(${Q.x.toFixed(1)}px,${Q.y.toFixed(1)}px) translate(-50%,-100%) scale(${Math.min(1,b.t*7,(b.d-b.t)*7).toFixed(2)})`}}
export const noBubbles=()=>{for(const b of BB)b.t=99};
