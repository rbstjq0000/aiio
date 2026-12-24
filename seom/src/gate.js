// 들어가는 화면과 내 것 저장. 같이 쓰는 섬이 열리면 그리로, 안 열리면 이 기기에만
import{G,on}from'./g.js';import{my,setMy,save}from'./my.js';import{el,bt}from'./ui.js';import{BR,TOP,HAT}from'./avatar.js';import{LocalStore,DbStore}from'./store.js';import{clean,packLook}from'./net.js';import{ourLand,LANDING}from'./alley.js';import{free}from'./solid.js';import{news,log,uid}from'./town.js';
const COLS=['land','bag','soup','pals','isle','log','trip','sea'],K='seom1:my:',R=Math.random,pickN=n=>Math.floor(R()*n);
const lget=k=>{try{return JSON.parse(localStorage.getItem(K+k)||'null')}catch(e){return null}},lput=(k,s)=>{try{localStorage.setItem(K+k,s);return true}catch(e){return false}};
const q=f=>Promise.resolve().then(f).catch(()=>null);
export class Gate{
  constructor(){this.st='wait';this.kind='';this.key='';this.rows=[];this.hold=Date.now()-(lget('at')||0)<25e3;G.hour=17.9;G.wet=0;this.view();this.cam();on('save',()=>this.keep());addEventListener('pagehide',()=>this.keep(true));setInterval(()=>this.done&&this.local(),20000);addEventListener('resize',()=>this.side());this.hot();this.link()}
  /* ───── 화면 ───── */
  cam(){const V=G.V,p=V.w/V.h<1.2;V.fly={t:1,d:1,span:p?6.6:6.2,pitch:p?.36:.34};this.lift=p?-1.05:.45;G.me.want=V.yaw;this.side();V.off=V.offTo}
  /* 넓은 화면에서는 창이 오른쪽에 있으니 캐릭터를 왼쪽 빈 데 가운데로 */
  side(){const V=G.V,w=V.w;V.offTo=this.done||w/V.h<1.2?0:.5-(w-Math.max(24,w*.07)-Math.min(370,w*.38))/2/w}
  view(){const t=this.el=el('div','keep');t.id='ti';const nm=this.nm=el('input','in');nm.maxLength=10;nm.placeholder='이름을 적어요';nm.setAttribute('aria-label','이름');nm.autocomplete='off';nm.oninput=()=>{this.typed=1;nm.classList.remove('bad')};nm.onkeydown=e=>{e.stopPropagation();if(e.key==='Enter'&&!e.isComposing){nm.blur();this.hit?.()}};
    const row=(k,A,f,n)=>{const s=el('span','j lv'),go=()=>{s.textContent=f(A[my.look[k]]||A[0])},b=(d,c,l)=>{const e=bt('',()=>{my.look[k]=(my.look[k]+d+A.length)%A.length;this.dress()},c);e.setAttribute('aria-label',l);return e};this.rows.push(go);go();return el('div','lk',b(-1,'ab',`앞 ${n}`),s,b(1,'ab r',`다음 ${n}`))};
    this.bs=el('div','bs c');this.net=el('div','net');const rnd=bt('아무렇게나',()=>{my.look={...my.look,b:pickN(BR.length),t:pickN(TOP.length),h:pickN(HAT.length)};this.dress()},'b lt s');
    t.append(el('div','cen',el('h1','','떠내려온 동네'),el('div','sub','바다에 떠내려간 우리 동네 찾으러 가요')),el('div','box',nm,el('div','lks',row('b',BR,e=>e[0],'종'),row('t',TOP,e=>e[0],'옷'),row('h',HAT,e=>e,'모자'),el('div','bs c',rnd)),this.bs,this.net));G.ui.root.append(t);my.look={...my.look,b:pickN(BR.length),t:pickN(TOP.length),h:1+pickN(HAT.length-1)};this.dress(1);this.btns()}
  dress(s){for(const f of this.rows)f();G.me.body.dress(my.look);if(!s){this.touched=1;G.fx.spark(G.me.x,G.me.y+.9,G.me.z,9);if(R()<.4){G.me.emo=['wave','cheer','shy','clap'][pickN(4)];G.me.et=0;clearTimeout(this.et);this.et=setTimeout(()=>{if(!this.done)G.me.emo=null},1500)}}}
  set(s){this.st=s;this.btns();this.again();this.quick();if(!this.done)this.hold=0}
  /* 방금까지 하던 사람이면(새로고침했거나 새 판이 올라와 다시 열렸을 때) 묻지 않고 이어서 */
  quick(){if(this.done||this.typed||this.touched||this.auto||!my.name||Date.now()-(my.t||0)>25e3)return;if(this.st==='db'||this.st==='see'||this.st==='solo')this.go(this.st)}
  btns(){if(this.done)return;const B=[],s=this.st,old=my.cnt.join,go=(k,t,c)=>{const b=bt(t,()=>this.go(k),c||'b gr');B.push(b);return b};let n='';this.hit=null;
    if(s==='wait'){const b=go('db','섬 찾는 중');b.disabled=true;if(this.late){go('solo','혼자 해보기','b lt');n='섬 찾는 게 좀 걸리네요'}}
    if(s==='db'){go('db',old?'이어서 하기':'들어가기');this.hit=()=>this.go('db');n='같이 쓰는 섬이에요. 다 같이 한 이야기가 그대로 이어져요'}
    if(s==='see'){go('see','놀러 가기');go('solo','혼자 해보기','b lt');this.hit=()=>this.go('see');n='초대받은 사람만 같이 할 수 있어요. 구경은 그냥 해도 돼요'}
    if(s==='solo'){go('solo',old?'이어서 하기':'들어가기');this.hit=()=>this.go('solo');n=window.claude?'같이 쓰는 섬은 로그인하면 보여요. 지금은 이 기기에만 저장돼요':'이 기기에만 저장돼요'}
    if(s==='fail'){go('solo','혼자 해보기');n='섬을 못 불러왔어요. 조금 있다 다시 열어 봐요'}
    this.bs.replaceChildren(...B);this.nt=n;this.count()}
  count(){if(this.done)return;const c=[...G.net.P.values()].filter(p=>!p.where.startsWith('solo')).length;this.net.textContent=c&&(this.st==='db'||this.st==='see')?`지금 ${c}명 있어요. ${this.nt}`:this.nt;clearTimeout(this.ct);this.ct=setTimeout(()=>this.count(),1500)}
  /* ───── 연결 ───── */
  async link(){const C=window.claude,W=()=>{G.useStore(new LocalStore('a'));G.own=true;this.kind='local';this.load('local:me')};if(typeof C?.use!=='function'){W();G.net.tabs();this.fresh();this.set('solo');return}
    q(()=>C.use('room')).then(r=>{if(r)G.net.use(r)});setTimeout(()=>{if(this.st==='wait'){this.late=1;this.btns()}},9000);const[u,d]=await Promise.all([q(()=>C.use('user')),q(()=>C.use('db'))]);if(this.done)return;if(!d){W();this.fresh();this.set('solo');return}
    const[id,can,own]=u?await Promise.all([q(()=>u.id()),q(()=>u.can('data.write')),q(()=>u.isOwner())]):[null,null,null];this.raw=typeof id==='string'?id:'';this.uid=(this.raw.replace(/[^\w-]/g,'')||lget('uid')||my.id).slice(0,40);if(!this.raw)lput('uid',JSON.stringify(this.uid));
    const st=new DbStore(d,this.uid);st.onErr=e=>this.err(e);const[ok,mine]=await Promise.all([st.open(COLS),this.raw?q(async()=>{const s=await d.doc(`data/users/${this.raw}/me`).get();return s.exists?s.data():null}):null]);if(this.done)return;if(!ok){this.set('fail');return}
    this.db=d;st.can=can!==false;G.own=!!own;this.kind='db';G.net.uid=this.uid;G.useStore(st);this.load('db:'+this.uid,mine);this.fresh();this.set(st.can?'db':'see')}
  /* 진짜 섬을 뒤에 깐다 */
  fresh(){G.enter(ourLand(G.SEED),'home','land');const o=G.tale.open;G.me.spawn(o?142.5:LANDING[0],o?127.6:LANDING[1],G.V.yaw);G.me.want=G.V.yaw;G.me.body.dress(my.look);G.V.cam(.016,G.me.x,G.me.y,G.me.z,{snap:1});G.W.settle()}
  /* 이 기기 것과 저장소 것 가운데 나중 것 */
  load(key,rem){this.key=key;let o=lget(key);if(rem&&typeof rem.m==='string')try{const r=JSON.parse(rem.m);if(!o||(r.t||0)>(o.t||0))o=r}catch(e){}const n=this.typed?clean(this.nm.value,10):'',l=this.touched||!o?{...my.look}:null;setMy(o||{});if(n)my.name=n;if(l)my.look=l;if(!this.typed)this.nm.value=my.name||'';for(const f of this.rows)f()}
  err(e){if(e==='gone'&&G.st.kind==='db'){if(this.cut)return;this.cut=1;G.st.can=false;G.ui.toast(this.wrote?'섬이랑 연결이 끊겼어요. 다시 열어 주세요':'구경만 할 수 있는 섬이에요. 초대받으면 같이 지어요','ic_house',6000)}else if(e==='full')G.ui.toast('저장할 자리가 꽉 찼어요','chest',6000);else if(e==='deny')G.ui.toast('방금 바꾼 건 저장이 안 됐어요','chest',5000)}
  /* ───── 새 판이 올라와 다시 열려도 이어서 ───── */
  hot(){try{const h=window.claude?.hot;if(!h)return;h.snapshot?.(()=>this.done?{m:JSON.stringify(my),k:this.kind==='db'?'db':'solo'}:null);const f=d=>{if(d&&typeof d.m==='string'&&!this.done){this.auto=d;this.again()}};if(typeof h.ready==='function')h.ready(f);else f(h.data)}catch(e){}}
  again(){const a=this.auto;if(!a||this.done||this.st==='wait')return;if(a.k==='db'?(this.st==='db'||this.st==='see'):this.st==='solo'){this.auto=null;try{setMy(JSON.parse(a.m));this.nm.value=my.name}catch(e){return}this.go(a.k==='db'?this.st:'solo')}}
  /* ───── 들어가기 ───── */
  go(kind){if(this.done)return;const n=clean(this.nm.value,10);if(!n){this.nm.classList.add('bad');this.nm.focus();this.net.textContent='이름부터 적어 주세요';return}this.nm.blur();
    if(kind==='solo'&&this.kind!=='local'){this.typed=1;G.net.mute();G.net.uid='';G.useStore(new LocalStore('a'));G.own=true;this.kind='local';this.load('local:me');this.fresh()}
    this.done=1;my.name=n;const L=G.L,me=G.me,V=G.V,ui=G.ui,op=G.tale.open;let x=op?142.5:LANDING[0],z=op?127.6:LANDING[1];const p=my.pos;if(Array.isArray(p)&&p[2]==='home'&&L.in(Math.floor(p[0]),Math.floor(p[1]))&&L.h(Math.floor(p[0]),Math.floor(p[1]))>=0&&free(L,Math.floor(p[0]),Math.floor(p[1]),G.now())){x=p[0];z=p[1]}
    const v=el('div','sp keep');v.style.cssText='opacity:0;transition:opacity .28s;z-index:30';ui.root.append(v);requestAnimationFrame(()=>v.style.opacity=1);G.snd.start();G.snd.play('done');
    setTimeout(()=>{delete G.hour;delete G.wet;if(G.st.can&&!G.st.get('isle/town')?.t0)G.st.put('isle/town',{t0:G.now()});this.el.remove();me.spawn(x,z,V.yaw);me.want=null;me.emo=null;me.body.dress(my.look);V.fly={...V.fly,t:0,d:1.3,out:1};V.offTo=0;V.cam(.016,me.x,me.y,me.z,{snap:1});G.W.settle();if(my.set.q!=null){V.fixed=1;V.k=1;V.apply(my.set.q);G.W.dirtyAll()}G.snd.vol();ui.root.classList.remove('off');G.booting=false;G.tale.start();this.hold=0;G.t0=performance.now();ui.trip(false);
      G.net.set({n:my.name,k:packLook(my.look),u:uid(),w:'home',m:0});v.style.opacity=0;setTimeout(()=>v.remove(),420);const away=G.now()-(my.last||0),was=my.last||0;if(!my.cnt.join){my.cnt.join=1;log('join')}else if(was&&away>10*60e3&&my.st?.op&&G.tale.open){const N=news(was,false).slice(0,8),P=G.pals.all().filter(e=>!e.f&&G.pals.pocket(e).length).slice(0,10);if(N.length||P.length)setTimeout(()=>{if(!ui.sheet)ui.open('back',N,P)},1500)}else if(kind!=='solo'&&!my.cnt.hi){my.cnt.hi=1}my.last=G.now();save()},300)}
  /* ───── 내 것 저장 ───── 이 기기에는 바로, 저장소에는 가끔 */
  local(){const m=G.me;my.t=Date.now();my.last=G.now();if(G.where==='home'&&m&&!m.sit)my.pos=[+m.x.toFixed(1),+m.z.toFixed(1),'home'];const s=JSON.stringify(my);lput(this.key,s);lput('at',''+my.t);return s}
  keep(now){if(!this.done)return;const s=this.local();if(this.kind!=='db'||!this.raw)return;const wait=(this.dt||0)+15000-Date.now();if(!now&&wait>0){if(!this.tm)this.tm=setTimeout(()=>{this.tm=0;this.keep(true)},wait);return}if(this.busy){this.more=1;return}this.busy=1;this.dt=Date.now();q(()=>this.db.doc(`data/users/${this.raw}/me`).set({m:s,t:my.t})).then(()=>{this.busy=0;this.wrote=1;if(this.more){this.more=0;this.keep()}})}
}
