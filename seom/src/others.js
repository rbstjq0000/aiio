// 같이 있는 다른 사람들. 걷고 앉고 일하는 모습, 이름, 말풍선
import{G,on}from'./g.js';import{my}from'./my.js';import{Body}from'./body.js';import{clamp}from'./base.js';import{EMO}from'./net.js';
/* 일하는 모습은 짧은 글자 하나로 보낸다 */
const W=['chop','dig','pick','ham','water','take','stir','rod','eat','give','tend'],SND={chop:'chop',dig:'dig',pick:'mine',ham:'hammer',water:'water'};
export const packWork=o=>[Math.max(0,W.indexOf(o.act)),Math.min(9,o.n||1),Math.round((o.dur||.5)/(o.fast||1)*100),o.tool||''].join('.');
const openWork=s=>{const[a,n,d,t]=String(s).split('.');const k=W[+a];if(!k)return null;return{k,n:clamp(+n||1,1,9),dur:clamp((+d||50)/100,.15,3),tool:/^[ti]_[a-z]+$/.test(t||'')?t:'',u:0,i:0}};
export class Others{
  constructor(){this.B=new Map()}
  act(o,kind,x,z,extra){const b=this.B.get(o.id);if(kind==='work'){o.wk=openWork(extra);return}
    if(o.where!==G.where)return;const y=o.y;if(kind==='pet'){const r=G.pals.rt.get(extra);if(r){r.hop=1;r.look=o;G.fx.hearts(r.x,r.y+1,r.z,4)}}
    else if(kind==='wake'){G.fx.spark(x,y+.8,z,30);G.snd?.at('wake',x,z)}else if(kind==='fish'){G.fx.splash(x,y+.3,z,8);G.snd?.at('catch',x,z)}else if(kind==='town'){G.fx.spark(x,y+1,z,30)}}
  update(dt){const me=G.me;let shown=0;const L=[...G.net.P.values()];if(L.length>16)L.sort((a,b)=>Math.hypot(a.x-me.x,a.z-me.z)-Math.hypot(b.x-me.x,b.z-me.z));
    for(const o of L){const on=o.where===G.where&&shown<26;let b=this.B.get(o.id);if(!on){if(b){b.dispose();this.B.delete(o.id)}continue}shown++;if(!b){b=new Body(o.look||{},true);this.B.set(o.id,b);o.dress=0}else if(o.dress){o.dress=0;b.dress(o.look)}
      const vis=G.V.sees(o.x-1,o.z-1,o.x+1,o.z+1,o.y-1,o.y+3);b.a.g.visible=vis;if(b.a.sd)b.a.sd.visible=vis;
      const w=o.wk;if(w){w.u+=dt/w.dur;if(!w.h&&w.u>.54){w.h=1;if(SND[w.k])G.snd?.at(SND[w.k],o.x,o.z,.7);const fx=o.x+Math.sin(o.yaw)*.7,fz=o.z+Math.cos(o.yaw)*.7;if(w.k==='chop')G.fx.chips(fx,o.y+.6,fz,5);else if(w.k==='pick')G.fx.chips(fx,o.y+.4,fz,5,['#a49c92','#d2cabf']);else if(w.k==='dig')G.fx.chips(fx,o.y+.1,fz,4,['#8b5f41','#a87a57'])}if(w.u>=1){w.u=0;w.h=0;if(++w.i>=w.n)o.wk=null}}
      const s=o.sit|0,lie=s===2,f=o.fish|0,j=o.wk;b.set(j?.tool??(f?'t_rod':o.hold||''));
      b.update(dt,{mode:o.mode,sp:s?0:o.sp,vy:0,turn:clamp((o.turn||0),-1,1),emo:o.emo||(s&&!lie?'sit':null),et:o.et||0,beat:G.beat||0,bar:G.bar||0,act:j?{k:j.k,u:j.u}:f?{k:'rod',u:f===2?.2:.72}:null,lift:0,face:lie?1:s===3?2:undefined,idle:!j&&!s},o.x,o.y+(lie?.16:0),o.z,o.yaw);if(lie)b.a.g.rotation.x=-1.5;
      const d=Math.hypot(o.x-me.x,o.z-me.z);G.ui.tag(o.id,o.x,o.y+(lie?1:s?1.75:2.05),o.z,o.n,0,d<34&&!G.ui.root.classList.contains('off'))}
    for(const[id,b]of this.B)if(!G.net.P.has(id)){b.dispose();this.B.delete(id)}}
  clear(){for(const b of this.B.values())b.dispose();this.B.clear()}
}
/* ───── 내 모습 보내기 ───── */
export class Send{
  constructor(){this.t=0;this.n=0;this.q=[];this.qt=0;on('work',o=>{if(o.act)this.act('work',0,0,packWork(o))});on('emote',()=>{this.en=(this.en||0)+1});G.net.act=(k,x,z,e)=>this.act(k,x,z,e)}
  act(k,x,z,e){if(this.q.length<6)this.q.push([k,Math.round((x||0)*10)/10,Math.round((z||0)*10)/10,e||''])}
  say(t){this.cn=(this.cn||0)+1;G.net.set({c:[this.cn+Math.floor(performance.now()),t,Date.now()]})}
  update(dt){const N=G.net,m=G.me;this.qt-=dt;if(this.q.length&&this.qt<=0){this.qt=.14;const a=this.q.shift();N.set({a:[++this.n+Math.floor(performance.now()),...a]})}if((this.t-=dt)>0)return;this.t=.1;const s=m.sit,f=G.fish?.s;
    N.set({p:[Math.round(m.x*20),Math.round(m.z*20),Math.round(m.y*20),Math.round(m.yaw*100),m.air?1:m.mode==='swim'?2:0,Math.round(m.sp*10)],w:G.where==='sea'?'sea'+String(N.id).replace(/[^a-z0-9]/gi,'').slice(-12):G.where,g:G.tale.big(),s:s?[{sit:1,sleep:2,bath:3}[s.kind]||1]:0,f:f?(f.st==='bite'||f.st==='pull'?2:1):0,h:m.hold||'',e:m.emo?[EMO.indexOf(m.emo),this.en||0]:0})}
}
