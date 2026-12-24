// 시작하는 곳. 한 장면씩 돌린다
import T from'./three.js';import{U,mat}from'./gfx.js';import{G,on,fire}from'./g.js';import{View,Q}from'./view.js';import{Fx,Rain}from'./fx.js';import{Snd}from'./snd.js';import{I,bind,read,onKey,typing}from'./input.js';import{UI}from'./ui.js';import{SPOT}from'./avatar.js';import{S,load,save,localOld}from'./state.js';import{tick,build,veil,next,talking,TM}from'./talk.js';import{bubbles}from'./folk.js';import{clamp,damp,lerp,smooth}from'./base.js';import{start}from'./story.js';import*as api from'./api.js';
const cv=document.getElementById('c');window.G=G;G.api=api;
const V3=new T.Vector3(),W3=new T.Vector3();
await load();localOld();
const auto=()=>{const m=matchMedia('(pointer:coarse)').matches,c=navigator.hardwareConcurrency||4;return m?(c>=8?1:1):(c>=8?2:1)};
G.V=new View(cv,window.Q0??S.set.q??auto());G.V.s.background=null;G.fx=new Fx(G.V.s);G.rain=new Rain(G.V.s);G.snd=new Snd();G.ui=new UI();build(G.ui.root);veil(G.ui.root);bind(cv);G.ui.lay();
SPOT.at=(x,z,y)=>{const f=G.L?.floor(x,z,(y??99)+.1)??0;return f<-50?0:f};SPOT.on=!Q[G.V.q].sh;
addEventListener('resize',()=>{G.V.size();G.ui.lay()});document.addEventListener('visibilitychange',()=>{G.snd.hide(document.hidden);if(document.hidden)save(1)});addEventListener('pagehide',()=>save(1));
const wake=()=>{G.snd.start()};addEventListener('pointerdown',wake,true);addEventListener('keydown',wake,true);
onKey.push(e=>{if(talking()&&['Space','Enter','KeyE'].includes(e.code)){next();return true}if(e.code==='Escape'){if(G.ui.sh){G.ui.close();return true}}if(G.key?.(e)===true)return true});
G.V.onQ=()=>{SPOT.on=!Q[G.V.q].sh};
/* 눌러서 걷기 */
function pickAt(px,py){const o=V3,d=W3,L=G.L;G.V.ray(px,py,o,d);let t=G.V.c.near;for(let i=0;i<900;i++){const x=o.x+d.x*t,y=o.y+d.y*t,z=o.z+d.z*t;if(L.in(Math.floor(x),Math.floor(z))){const f=L.floor(x,z,y);if(f>-50&&y<=f+.03)return[x,f,z]}if(y<-6)return null;t+=.09}return null}
function tap(p){if(G.busy||(G.game&&!G.game.walk)||G.me?.lock)return;const o={};let b=null,bd=64;for(const q of G.spots){if(q.when&&!q.when())continue;G.V.to(q.x,(q.y??0)+.8,q.z,o);const d=Math.hypot(o.x-p[0],o.y-p[1]);if(o.z<1&&d<bd){bd=d;b=q}}
  if(b){if(near(b))use(b);else G.me.go(b.x,b.z,(b.r||1.5)*.75,()=>{if(near(b,1.3))use(b)});return}const h=pickAt(p[0],p[1]);if(h&&!G.noTap){if(G.me.go(h[0],h[2],.25))G.fx.add(3,h[0],h[1]+.05,h[2],{l:.45,s:.12,e:.42,c:'#fff3d0',a:.9,flat:1,add:.5})}}
const near=(q,k=1)=>{const m=G.me;return Math.hypot(q.x-m.x,q.z-m.z)<(q.r||1.5)*k&&Math.abs((q.y??m.y)-m.y)<(q.dy||1.3)};
function use(q){G.me.stop();if(!q.noface)G.me.face(q.x,q.z);G.snd.play('tap');q.do(q)}
G.spots=[];G.use=use;G.near=near;
let last=performance.now();
export function step(dt){U.uT.value+=dt;const V=G.V;read();if(!G.pause){tick(dt);G.game?.update?.(dt)}
  if(I.zoom||I.turn){if(!G.shot){V.zoomTo=clamp(V.zoomTo+I.zoom,.12,.9);if(!G.noTurn)V.yawTo+=0}I.zoom=I.turn=0}
  G.beat=G.snd.beat||0;G.bar=((G.snd.pos||0)/64)%1;const me=G.me;
  if(me&&G.L&&!G.pause){if(!G.game?.own){me.hop=I.hop;if(I.jump&&!G.game?.nojump)me.jump();me.update(dt,I)}else me.draw(dt);for(const f of G.folk)f.update(dt);let i=0;for(const b of G.pals){b.update(dt,i);if(b.st==='follow')i++}G.tick?.(dt);
    if(!G.busy&&(!G.game||G.game.walk)){let b=null,bd=9;for(const q of G.spots){if(q.when&&!q.when())continue;const d=Math.hypot(q.x-me.x,q.z-me.z);if(near(q)&&d<bd){bd=d;b=q}}G.aim=b;G.ui.spot(b);G.ui.act(b?b.label:'');if(I.act&&b)use(b);if(I.item)G.item?.(I.item,1);if(I.itemUp)G.item?.(0,0)}else{G.aim=null;G.ui.spot(null)}
    if(I.tap)tap(I.tap)}
  I.act=0;I.jump=0;I.tap=null;I.item=0;I.itemUp=0;
  G.ui.aim(!G.busy&&(!G.game||G.game.walk)&&G.goal?.x!=null&&!(me&&Math.hypot(G.goal.x-me.x,G.goal.z-me.z)<(G.goal.r||2.4)&&Math.abs((G.goal.y??me.y)-me.y)<1.6)?G.goal:null);
  if(me){const lead=G.shot?0:.35;V.cam(dt,me.x+me.vx*lead*.5,me.y+(me.gl?.3:0),me.z+me.vz*lead*.5,{shot:G.shot,snap:G.snap,k:me.gl?5:9});if(G.L?.wires)G.L.wires.visible=!(G.shot&&(G.shot.span||9)<13);G.snap=0;const see=!G.shot&&!G.game&&!G.nosee?1:0;U.uSee.value.set(me.x,me.y+.75,me.z,damp(U.uSee.value.w,see,8,dt))}
  hues(dt);V.dim=damp(V.dim,U.uPow.value<.5?.6:1,3,dt);V.light(G.hour,G.wet);U.uWet.value=damp(U.uWet.value,G.wetG??G.wet,1.2,dt);G.rain.update(G.wet,V.at);if(G.L?.poles){const L=[...(G.lampX||[])];if(U.uPow.value>.5)L.push(...G.L.poles,...(G.L.wins||[]));V.lamps(L)}else V.lamps([...(G.lampX||[])]);
  bubbles(dt);G.fx.update(dt);G.snd.tick(dt);if(!G.dark3d)V.draw()}
/* 색 돌아오는 동그라미들 */
G.hues=[];function hues(dt){const H=U.uHue.value;let mv=0;for(let i=0;i<H.length;i++){const h=G.hues[i];if(!h){H[i].w=0;continue}if(h.R<h.to){h.t+=dt;const u=clamp(h.t/h.d);h.R=lerp(h.from,h.to,1-Math.pow(1-u,2.4));mv=1}H[i].set(h.x,h.y||0,h.z,h.R)}U.uEdge.value=damp(U.uEdge.value,mv?.55:0,mv?6:2,dt);if(U.uPale.value>.5)for(const f of G.folk)if(f.fz&&!f.keep)for(const h of G.hues)if(Math.hypot(f.x-h.x,f.z-h.z)<h.R*.92-.4){f.thaw();break}}
G.hue=(x,z,to,d=3)=>{const o=G.hues.find(h=>Math.hypot(h.x-x,h.z-z)<1);if(o){o.from=o.R;o.to=Math.max(o.to,to);o.t=0;o.d=d}else G.hues.push({x,z,R:.1,from:.1,to,t:0,d})};
/* 다른 데로 */
G.enter=(L,o={})=>{if(G.L){G.V.s.remove(G.L.g);if(!G.L.keep)G.L.dispose?.()}for(const f of G.folk)f.gone();G.folk=[];G.spots=[];G.goal=null;G.tick=null;G.item=null;G.L=L;G.V.s.add(L.g);G.hues=[];U.uPale.value=o.pale||0;U.uAll.value=0;U.uPow.value=1;G.hour=o.hour??13;G.wet=o.wet||0;G.lampX=[];G.water=[];const v=o.void||(o.inn?[-60,-60,90,90]:[0,0,L.w,L.d]);U.uVoid.value.set(...v);G.inn=o.inn||0;G.old=o.pale||0;G.shot=null;G.snap=1;fire('enter',L)};
const loop=t=>{const dt=Math.min(.05,(t-last)/1000);last=t;if(!G.stopped){step(dt);G.V.pace(dt)}requestAnimationFrame(loop)};
window.step=step;try{await document.fonts?.load?.("20px 'Jua'",'가')}catch(e){}
await start();window.READY=1;const B=document.getElementById('boot');if(B){B.style.opacity=0;setTimeout(()=>B.remove(),400)}requestAnimationFrame(loop);
