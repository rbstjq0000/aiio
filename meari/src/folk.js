// 화면에 보이는 사람들과 메아리. 이름표와 말풍선도 여기서
import T from'./three.js';import{Avatar}from'./avatar.js';import{clamp}from'./base.js';import{now}from'./clock.js';import{crestEl}from'./camp.js';
const V=new T.Vector3();
export class Folk{constructor(scene,box){this.s=scene;this.box=box;this.A=new Map();this.T=new Map();this.max=36}
  tag(id,name,kind){let t=this.T.get(id);if(!t){const e=document.createElement('div');e.className='tag '+(kind||'');const b=document.createElement('p'),n=document.createElement('span'),r=document.createElement('div');r.className='nm';r.append(n);e.append(b,r);this.box.append(e);t={e,b,n,r,bk:'',name:null,till:0};this.T.set(id,t)}if(t.name!==name){t.name=name;t.n.textContent=name}return t}
  /* 악단 문장을 이름 앞에 */
  badge(id,q){const t=this.T.get(id),k=q?q.s+','+q.c:'';if(!t||t.bk===k)return;t.bk=k;t.c&&t.c.remove();t.c=null;if(q){t.c=crestEl(q.s,q.c,18);t.r.prepend(t.c)}}
  /* 꿈에 들 때 섬의 이름표를 모두 감춘다. 섬으로 돌아오면 put이 다시 켠다 */
  hush(){for(const t of this.T.values())t.e.style.display='none'}
  say(id,text,sec){const t=this.T.get(id);if(!t)return;t.b.textContent=text;t.b.className='on';t.till=performance.now()+(sec||Math.min(9,3.2+text.length*.09))*1000}
  drop(id){const a=this.A.get(id);if(a){a.dispose();this.A.delete(id)}const t=this.T.get(id);if(t){t.e.remove();this.T.delete(id)}}
  av(id,look,ghost){let a=this.A.get(id);if(!a){a=new Avatar(this.s,look,false);if(ghost)a.ghost(true);this.A.set(id,a)}return a}
  /* 한 사람을 그린다 */
  draw(o,dt,ph,cam,opt={}){const c=cam.position,d=Math.hypot(o.x-c.x,o.y-c.y,o.z-c.z);if(d>(opt.far||170)){const a=this.A.get(o.id);if(a)a.hide(true);const t=this.T.get(o.id);if(t)t.e.style.display='none';return d}const a=this.av(o.id,o.look,opt.ghost);if(o.dress){a.dress(o.look);o.dress=0}a.hide(false);a.m.castShadow=!opt.ghost&&d<34;a.sk=(a.sk||0)+dt;if(d<45||a.sk>.05){a.update(a.sk,{mode:o.mode,sp:o.sp,vy:o.mode==='walk'?0:o.vy,turn:o.turn||0,emo:o.emo,et:o.et,play:o.play?o.ins:null,beat:ph.beat,bar:ph.bar,note:o.nt||0,note2:o.nt2||0,hand:o.hs,tool:o.fish?1:0,cast:o.fish===1?.6:0});a.sk=0}o.nt=Math.max(0,(o.nt||0)-dt*5);o.nt2=Math.max(0,(o.nt2||0)-dt*5);a.place(o.x,o.y,o.z,o.yaw);return d}
  /* 이름표 자리 */
  put(o,cam,w,h,show,kind,name){const t=this.tag(o.id,name||o.n,kind);const y=o.y+(o.sat?1.15:1.45)+(o.mode==='glide'?.55:0);V.set(o.x,y,o.z).project(cam);const d=Math.hypot(o.x-cam.position.x,o.y-cam.position.y,o.z-cam.position.z);if(V.z>1||V.z<-1||Math.abs(V.x)>1.15||Math.abs(V.y)>1.2||d>90||!show){t.e.style.display='none';return t}t.e.style.display='';const s=clamp(1.15-d/90,.62,1);t.e.style.transform=`translate(${((V.x*.5+.5)*w).toFixed(1)}px,${((-V.y*.5+.5)*h).toFixed(1)}px) translate(-50%,-100%) scale(${s.toFixed(2)})`;t.e.style.opacity=d>70?String((90-d)/20):'1';t.e.style.zIndex=String(1000-Math.round(d*5));if(t.till&&performance.now()>t.till){t.till=0;t.b.className=''}return t}
  has(id){return this.A.has(id)}}
