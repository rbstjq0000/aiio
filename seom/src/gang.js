// 졸졸 따라오는 애들. 줄 서서 따라오기, 누르면 우르르 가서 하기, 물어 오기, 큰 거 같이 들기
import T from'./three.js';import{G,fire}from'./g.js';import{uid}from'./town.js';import{NODE,PICKN,ready}from'./live.js';import{floorAt}from'./solid.js';import{lib}from'./world.js';import{propMat}from'./gfx.js';import{clamp,damp,lerp,angDiff,TAU,hstr}from'./base.js';
const R=Math.random,WORK={tree:[6,9],rock:[6,11],fruit:[3,3],cut:[2,2],dig:[4,5]};
export class Gang{
  constructor(P){this.P=P;this.tr=new Map();this.J=[];this.ca=null;this.n=0}
  clear(){this.ch=null;for(const j of this.J)if(j.tag)j.tag=0;this.J.length=0;this.tr.clear();this.ca=null;for(const r of this.P.rt.values()){r.j=null;r.ld=null}}
  /* 나를 따라다니고 지금 이 섬에 있는 애들 */
  list(){return this.P.all().filter(q=>q.f===uid()&&this.P.rt.has(q.id))}
  mine(){return this.P.all().filter(q=>q.f===uid())}
  /* 다른 사람이 데려온 애들까지 */
  every(){return this.P.all().filter(q=>q.f&&this.P.rt.has(q.id))}
  /* ───── 발자국 따라가기 ───── */
  mark(id,o){if(G.sail&&id===uid())o=G.sail;let t=this.tr.get(id);if(!t)this.tr.set(id,t=[]);const l=t[t.length-1];if(!l||Math.hypot(l[0]-o.x,l[1]-o.z)>9)t.length=0;if(!t.length){const a=o.yaw||0;for(let k=14;k>=0;k--)t.push([o.x-Math.sin(a)*k*.3,o.z-Math.cos(a)*k*.3])}if(!l||Math.hypot(l[0]-o.x,l[1]-o.z)>.1){t.push([o.x,o.z]);if(t.length>260)t.splice(0,60)}return t}
  /* 뒤로 d 만큼 간 자리. 옆으로 lat */
  slot(t,d,lat=0){let i=t.length-1,s=0;while(i>0){const a=t[i],b=t[i-1],l=Math.hypot(a[0]-b[0],a[1]-b[1]);if(s+l>=d){const u=(d-s)/(l||1),dx=(b[0]-a[0])/(l||1),dz=(b[1]-a[1])/(l||1);return[a[0]+dx*l*u-dz*lat,a[1]+dz*l*u+dx*lat]}s+=l;i--}const a=t[0],b=t[1]||[a[0],a[1]-1],l=Math.hypot(a[0]-b[0],a[1]-b[1])||1;return[a[0]+(a[0]-b[0])/l*(d-s)*.4+lat*.8,a[1]+(a[1]-b[1])/l*(d-s)*.4]}
  /* ───── 시키기 ───── */
  order(t){if(!G.st.can||!t||t.idle)return false;const L=this.list();if(!L.length)return false;const l=G.L;
    if(t.k==='pick'&&t.i!=null){if(Math.hypot(t.x-G.me.x,t.z-G.me.z)<1.5)return false;const p=l.P.get(t.i);if(!p||p.k==='bottle'||this.J.some(j=>j.i===t.i))return!!p&&p.k!=='bottle';return this.fetch({i:t.i,x:t.x,z:t.z,k:PICKN[p.k]?.[0]||p.k,ok:()=>l.P.get(t.i)===p,take:()=>{G.act.unground(t.i,p)},give:at=>G.act.gain(p,at)})}
    const w=WORK[t.k];if(!w||t.i==null)return false;if(this.J.some(j=>j.i===t.i))return true;const o=l.O.get(t.i),N=NODE[o?.k];if(!N||!ready(o,G.now()))return false;this.J.push({id:++this.n,type:'hit',i:t.i,x:t.x,z:t.z,r:t.k==='tree'||t.k==='rock'?1:.75,max:w[0],hp:w[1],hp0:w[1],who:[],need:1,kind:t.k,o,ok:()=>{const c=l.O.get(t.i);return c&&c.k===o.k&&ready(c,G.now())},hit:()=>G.act.knock(t.i,o,N,t.x,t.z),done:()=>G.act.fell(t.i)});this.shout(t.x,t.z);return true}
  /* 하나가 가서 물어 온다. k 는 입에 문 모양 */
  fetch(o){this.J.push({id:++this.n,type:'get',max:1,hp:1,who:[],need:1,...o});this.shout(o.x,o.z,1);return true}
  /* 여럿이 있어야 되는 일. 모자라면 끙끙대기만 한다 */
  big(o){const j=this.J.find(e=>e.key===o.key);if(j)return j;const q={id:++this.n,type:'hit',max:14,who:[],need:1,r:1.2,hp0:o.hp,...o};this.J.push(q);this.shout(o.x,o.z);return q}
  shout(x,z,q){const m=G.me;m.face(x,z);if(!m.job&&!m.sit){m.emo='point';m.et=0}G.snd?.play(q?'pop':'hello',q?.5:.8,1.2);G.fx.add(3,x,floorAt(G.L,x,z)+.06,z,{l:.6,s:.2,e:1.1,c:'#fff0b0',a:.9,flat:1})}
  drop(j){for(const r of this.P.rt.values())if(r.j===j){r.j=null;r.ld=null}const i=this.J.indexOf(j);if(i>=0)this.J.splice(i,1)}
  /* ───── 매번. 일감 나눠 주기 ───── */
  update(dt){const F=this.list().map(q=>[q,this.P.rt.get(q.id)]).filter(e=>!e[1].j&&!(this.ca&&this.ca.who.includes(e[0].id)));for(const j of[...this.J]){if(j.ok&&!j.ok()){this.drop(j);continue}while(j.who.length<j.max&&F.length&&!(j.type==='get'&&j.got)){let b=0,bd=1e9;F.forEach((e,i)=>{const d=Math.hypot(e[1].x-j.x,e[1].z-j.z);if(d<bd){bd=d;b=i}});const[q,r]=F.splice(b,1)[0];r.j=j;r.jt=R()*.3;r.js=j.who.length;j.who.push(q.id)}
      if(j.need>1)G.ui.tag('job'+j.id,j.x,floorAt(G.L,j.x,j.z)+(j.top||2.1),j.z,`${Math.min(j.who.length+this.near(j),99)}/${j.need}`,0,true)}}
  /* 자리 하나 정해 주기. 돌려주는 건 [x, z, 빠르기] */
  /* 딴 사람이 들고 가는 솥. 옆에 있으면 우리 애들도 붙는다 */
  rem(){for(const o of G.net.P.values())if(o.where===G.where&&o.big?.st===1)return o;return null}
  goal(q,r,ow,i,dt){const me=uid();if(q.f===me&&r.j){const j=r.j,m=G.me;
      if(j.type==='get'){if(!j.got){const d=Math.hypot(j.x-r.x,j.z-r.z);if(d<.34){if(j.ok&&!j.ok()){this.drop(j);return null}j.got=1;j.take?.();r.ld=j.k;r.hop=.6;G.snd?.at('pick',r.x,r.z,.7)}return[j.x,j.z,6.6]}const d=Math.hypot(m.x-r.x,m.z-r.z);if(j.to?Math.hypot(j.to[0]-r.x,j.to[1]-r.z)<(j.tr||1.4):d<1.35){j.give?.([r.x,r.y+.9,r.z]);r.hop=.8;this.drop(j);return null}return j.to?[j.to[0],j.to[1],5.8]:[m.x,m.z,5.8]}
      const N=Math.max(3,j.who.length),a=j.arc?j.arc[0]+(j.arc[1]-j.arc[0])*(j.who.length>1?r.js/(j.who.length-1):.5):r.js/N*TAU+.3,rr=(j.r||1)+(r.js%2)*(j.arc?.7:.34),x=j.x+Math.cos(a)*(j.rx?j.rx+(r.js%2)*.3:rr),z=j.z+Math.sin(a)*rr,d=Math.hypot(x-r.x,z-r.z);if(d>.3)return[x,z,7];r.want=Math.atan2(j.x-r.x,j.z-r.z);r.hit=1;if((r.jt-=dt)<=0){r.jt=.4+R()*.18;r.bump=1;const en=j.who.filter(id=>{const e=this.P.rt.get(id);return e&&Math.hypot(e.x-j.x,e.z-j.z)<Math.max(rr,j.rx||0)+1.4}).length+(j.need>1?this.near(j):0);if(en>=j.need){j.hp--;j.hit?.(r)}else if(R()<.3)G.fx.dust(r.x,r.y,r.z,2);if(j.hp<=0){const f=j.done;this.drop(j);f?.()}}return[x,z,0]}
    if(this.ch&&q.f===me){const h=this.ch,a=i*2.4;return[h.x-(h.dx||0)*(1.9+(i%3)*.7)+Math.cos(a)*.8,h.z-(h.dz||0)*(1.9+(i%3)*.7)+Math.sin(a)*.8,6.4]}
    const h0=q.f===me?null:this.ca,o0=this.ca?null:this.rem(),b0=o0?.big||h0;if(b0){if(o0&&q.f===(o0.uid||''))return[b0.x+Math.cos(i/6*TAU+.22)*1.38,b0.z+Math.sin(i/6*TAU+.22)*1.38,7,b0.yaw];if(Math.hypot(ow.x-b0.x,ow.z-b0.z)<8){const a=i/6*TAU+.74;return[b0.x+Math.cos(a)*1.8,b0.z+Math.sin(a)*1.8,7,b0.yaw]}}
    const c=this.ca;if(c&&c.who.includes(q.id)){const k=c.who.indexOf(q.id),n=Math.min(c.who.length,c.ring),a=k/n*TAU+.22;if(k<c.ring){const x=c.x+Math.cos(a)*c.rx,z=c.z+Math.sin(a)*c.rz;r.lift=c.up;return[x,z,7,c.yaw]}const s=k%2?1:-1;return[c.x+s*2.3,c.z+(k-n)*.6,5]}
    const t=this.mark(q.f,ow),d=1.05+Math.floor(i/3)*.8+((i*37)%10)*.03,lat=((i%3)-1)*.84+(((i*53)%10)/10-.5)*.35,p=G.sail&&q.f===me?this.slot(t,1.75+(G.sail.pad||0)+i*1.12,Math.sin(i*2.1)*.35):this.slot(t,d,lat);return[p[0],p[1],-1]}
  /* 같이 붙어 있는 사람 수 */
  near(j){let n=Math.hypot(G.me.x-j.x,G.me.z-j.z)<5?1:0;for(const o of G.net.P.values())if(o.where===G.where&&Math.hypot(o.x-j.x,o.z-j.z)<5)n++;for(const q of this.every())if(q.f!==uid()){const r=this.P.rt.get(q.id);if(r&&Math.hypot(r.x-j.x,r.z-j.z)<7)n++}return n}
  /* 서로 안 겹치게 */
  apart(dt){if(G.sail)return;const A=this.every().map(q=>this.P.rt.get(q.id)).filter(r=>r&&!r.j);for(let i=0;i<A.length;i++)for(let k=i+1;k<A.length;k++){const a=A[i],b=A[k],dx=a.x-b.x,dz=a.z-b.z,d=Math.hypot(dx,dz);if(d>.62||d<.001)continue;const s=(.62-d)*.35;a.x+=dx/d*s;a.z+=dz/d*s;b.x-=dx/d*s;b.z-=dz/d*s}}
}
