// 이야기. 상자 타고 떠내려와서 우산 깨우고, 불 피우고, 국밥집 찾아서 문 여는 데까지
import T from'./three.js';import{G,on,fire}from'./g.js';import{my,give,take,cnt,save}from'./my.js';import{IT,PAL,info}from'./data.js';import{lib}from'./world.js';import{propMat,U}from'./gfx.js';import{palGeo}from'./stuff.js';import{floorAt,free}from'./solid.js';import{el,bt}from'./ui.js';import{clamp,damp,lerp,rng,hstr,smooth,TAU,J}from'./base.js';import{gookLand,roadLand,seaLand,dock,GK,FIRE,LANDING}from'./alley.js';import{uid,log}from'./town.js';import{dayOf}from'./land.js';
const R=Math.random,UMB=[123.3,126.4],FP=[FIRE[0]+.5,FIRE[1]+.5],NEED=6,WOOD=5,FOOD=5;
/* ───── 잠든 물건. h 잠꼬대, v 단추, how 어떻게 깨우나, say 깨고 나서 하는 말 ───── */
export const DZ={
 kettle:{h:['목말라… 물…','수돗가가 어디더라…'],v:'들어 주기',how:'carry',d:'목마르대요. 수돗가에 데려가 봐요',say:'할머니가 새벽마다 나한테 보리차 끓였어. 골목에 냄새가 쫙 퍼졌는데'},
 teapot:{h:['따뜻한 물 한 모금만…','목이 칼칼하네…'],v:'들어 주기',how:'carry',d:'목이 마른가 봐요. 수돗가로 가 봐요',say:'나 복덕방에 있었어. 다들 집은 안 보고 차만 마시고 갔다니까'},
 radio:{h:['지지직… 신나는 거…','누가 춤 좀 춰 봐…'],v:'앞에서 춤추기',how:'dance',d:'앞에서 춤추면 좋아할 것 같은데요',say:'구멍가게 아저씨가 맨날 야구만 틀었어. 난 사실 트로트가 좋은데'},
 broom:{h:['낙엽… 쓸어야 되는데…','저기 또 떨어졌네…'],v:'들고 쓸기',how:'sweep',d:'들고 낙엽 위로 지나가 봐요',say:'아침마다 이 골목 쓸던 게 나야. 지나가는 사람들이 다 인사해 줬어'},
 cart:{h:['밀어 줘… 앞으로…','아직 배달 남았는데…'],v:'밀어 주기',how:'push',d:'밀고 달려 봐요',say:'언덕 꼭대기까지 연탄 나른 게 누군데. 내리막은 지금도 좀 무서워'},
 ladder:{h:['높은 데… 올라가고 싶다…','저 가로등 꺼졌던데…'],v:'들어 주기',how:'carry',d:'꺼진 가로등 밑에 세워 줘요',say:'간판 불 나가면 다 나부터 찾았어. 이 골목에서 내가 제일 컸거든'},
 clock:{h:['지금 몇 시야…','배고파… 태엽 좀…'],v:'태엽 감기',how:'tap',n:4,s:'tick',d:'태엽을 몇 번 감아 줘요',say:'세탁소 벽에 걸려 있었어. 맨날 오 분 빠르다고 욕먹었지'},
 lamp:{h:['깜깜해… 불 좀…','심지는 아직 있는데…'],v:'불 붙여 주기',how:'tap',n:2,s:'match',d:'불을 붙여 줘요',say:'정전만 되면 다들 나 찾았어. 요샌 정전도 잘 안 되더라'},
 bell:{h:['딸랑… 해 줘…','손님 왔나…'],v:'흔들어 주기',how:'tap',n:3,s:'bell',d:'몇 번 흔들어 줘요',say:'문방구 문에 달려 있었어. 애들 하교하면 정신이 하나도 없었는데'},
 guitar:{h:['줄이 다 풀렸네…','한 곡만…'],v:'뚱땅거리기',how:'tap',n:4,s:'twang',d:'아무렇게나 쳐 봐요',say:'옥탑방 형이 나 매일 쳤어. 실력은 영 안 늘더라'},
 bear:{h:['안아 줘…','이불 어디 갔지…'],v:'안아 주기',how:'tap',n:1,s:'hug',d:'꼭 안아 줘요',say:'이사 가는 날 나만 깜빡했나 봐. 뭐, 그럴 수도 있지'},
 umbrella:{h:['비 온다… 비…','나 좀 펴 줘…'],v:'펴 주기',how:'tap',n:3,s:'cloth',d:'펴 줘요',say:'버스 종점에 두고 내렸더라. 그것도 세 번이나'}};
/* 따라다니면서 한마디씩 */
const CHAT={home:['여기 볕 잘 든다','아까 갈매기가 나 쪼았어','배 안 고파?','저 불 안 꺼지겠지?','자리 내가 먼저 맡았어'],alley:['이 계단 진짜 오랜만이다','여기 맨날 애들이 공 차던 데야','우리 집 저기 있었는데','조심해, 여기 미끄러워','누구 있어요?'],sea:['멀미 나','물 들어왔어, 물!','저거 우리 동네 거 아니야?','꽉 잡아!'],pot:['와, 진짜 무거워','누가 힘 안 주는 거야?','거의 다 왔어!','내 발 밟았어'],night:['깜깜하니까 붙어 다녀','저기 뭐 움직인 거 같은데','추워']};
/* 골목 게시판 */
export const NOTICE=['국밥집 이번 주까지만 해요. 오셔서 한 그릇씩 들고 가세요','장독은 무거워서 두고 가요. 쓰실 분 가져가세요. 파란 대문','고양이 밥그릇 치우지 마세요. 옥탑방','공 넘어가면 벨 누르지 말고 그냥 넘어오세요. 단, 화분 조심','목욕탕 때수건 가져가신 분, 그거 제 거예요','마지막 반상회 겸 고기 구워 먹기. 공터에서 여섯 시','사진관에서 동네 사진 찍어 드려요. 다 같이 한 장 남겨요','우리 집 시계 고쳐 주신 분 고마웠어요. 여전히 오 분 빨라요'];
/* 물건 이름으로 모양 찾기 */
export const mdl=k=>k==='wood'?'drift':IT[k]?.m||k;
let SG=null;
/* 국밥 간판 */
const signMesh=()=>{const c=document.createElement('canvas');c.width=512;c.height=128;const g=c.getContext('2d'),t=new T.CanvasTexture(c);t.colorSpace=T.SRGBColorSpace;const dr=()=>{g.fillStyle='#f6ead2';g.fillRect(0,0,512,128);g.fillStyle='#c8402c';g.font="104px 'Jua','Black Han Sans',sans-serif";g.textAlign='center';g.textBaseline='middle';g.fillText('국 밥',256,68);t.needsUpdate=true};dr();document.fonts?.load?.("100px 'Jua'",'국밥').then(dr).catch(()=>{});const m=new T.Mesh(new T.PlaneGeometry(3.9,.94),new T.MeshBasicMaterial({map:t,toneMapped:false}));m.renderOrder=1;return m};
export class Tale{
  constructor(){this.g=new T.Group();G.V.s.add(this.g);this.M=new Map();this.Z=[];this.lo=[];this.ts=[];this.sc=null;this.wt=0;this.wf=null;this.lit=[];this.fl=[FP[0],1.1,FP[1],0];this.dim=1;this.wet=0;this.ct=12;this.pot=null;this.ho=null;this.bl=0;
    on('woke',q=>{const e=this.wk;this.wk=null;if(q.k==='umbrella'&&!this.p.u){this.p.u=1;save()}setTimeout(()=>0,0);this.late=[1.1,()=>G.pals.say(q.id,e?.say||DZ[q.k]?.say||'잘 잤다')]});
    on('boil',i=>{const o=G.L.O.get(i);if(o?.k!=='bigpot')return;const s=G.act.soupS(G.st.get(G.act.soupP(i)));if(s.L.length<FOOD)return G.ui.toast('국거리 다섯 개는 넣어야 불빛이 커져요','ic_talk',4200);this.grow()});
    this.bind()}
  bind(){this.un?.();this.un=G.st.on('isle/story',()=>{})}
  /* 다 같이 쓰는 진행이랑 내 진행 */
  get S(){const s=G.st.get('isle/story');return s&&typeof s==='object'?s:{}}
  set(x){if(G.st.can)G.st.put('isle/story',x)}
  get p(){return my.st&&typeof my.st==='object'?my.st:(my.st={})}
  get open(){return!!this.S.op}
  /* 솥에 들어간 국거리. 여럿이 같이 넣는다 */
  get inL(){const f=this.S.fd;return f&&typeof f==='object'?Object.values(f).filter(k=>IT[k]).slice(0,FOOD):[]}
  get fun(){return this.open&&!!this.p.u}
  /* ───── 장면 돌리기 ───── yield 숫자는 쉬는 초, 함수는 참이 될 때까지 */
  play(g){this.sc=g;this.wt=0;this.wf=null}
  tick(dt){for(let n=0;this.sc&&n<30;n++){if(this.wf){if(!this.wf(dt))return;this.wf=null}else if(this.wt>0&&(this.wt-=dt)>0)return;const c=this.sc,r=c.next();if(this.sc!==c)continue;if(r.done){this.sc=null;return}if(typeof r.value==='function')this.wf=r.value;else this.wt=r.value||0;dt=0}}
  cut(v){const m=G.me;m.lock=!!v;if(v){m.stop();m.cancel();G.ui.close(true);if(G.mode!=='hand')G.ui.mode('hand')}else{G.focus=null;this.cap('');this.sk?.remove();this.sk=null}G.ui.root.classList.toggle('off',!!v)}
  cap(t){if(!this.cp){this.cp=el('div','keep cap');G.ui.root.append(this.cp)}this.cp.textContent=t;this.cp.classList.toggle('on',!!t)}
  black(v,quick){if(!this.bk){this.bk=el('div','keep blk');G.ui.root.append(this.bk)}this.bk.style.transition=quick?'none':'opacity .4s';if(quick)void this.bk.offsetWidth;this.bk.style.opacity=v?1:0}
  skip(f){this.sk?.remove();this.sk=el('div','keep skp',bt('건너뛰기',()=>{this.sk?.remove();this.sk=null;f()},'b lt s'));G.ui.root.append(this.sk)}
  cam(x,y,z,o){G.focus=[x,y,z];if(o?.snap)G.V.cam(.016,x,y,z,{snap:1})}
  /* ───── 모형 ───── */
  m(id,k,x,z,o={}){let m=this.M.get(id);if(!m){const g=typeof k==='string'?lib(mdl(k)).g:k;m=new T.Mesh(g,propMat());m.castShadow=o.cast!==false;m.receiveShadow=true;this.g.add(m);this.M.set(id,m)}m.position.set(x,o.y??floorAt(G.L,x,z),z);m.rotation.set(0,o.r||0,0);m.scale.setScalar(o.s||1);return m}
  rm(id){const m=this.M.get(id);if(m){this.g.remove(m);this.M.delete(id)}}
  clear(){for(const m of this.M.values())this.g.remove(m);this.M.clear();for(const e of this.lo)this.g.remove(e.m);for(const e of this.ts)this.g.remove(e.m);this.lo=[];this.ts=[];this.Z=[];this.lit=[];this.pot=null;this.ho=null;G.me&&(G.me.lift=0);if(SG)SG.visible=false;G.gang?.clear();this.rubJ=null}
  sign(x,y,z,s=1){if(!SG){SG=signMesh();G.V.s.add(SG)}SG.visible=true;SG.position.set(x,y,z);SG.rotation.x=-.06;SG.scale.setScalar(s);this.sg=[x,y-.4,z+.9,5]}
  /* 던져 넣기 */
  toss(k,a,b,cb,d=.55){const m=new T.Mesh(lib(mdl(k)).g,propMat());m.castShadow=true;this.g.add(m);this.ts.push({m,a,b,t:0,d,cb})}
  /* ───── 섬에 들어올 때마다 ───── */
  enter(where){this.clear();G.sail=null;const L=G.L,S=this.S;this.w=where;
    if(where==='home'){if(S.op)dock(L);if(S.f)this.fireOn(0);else this.fl[3]=0;this.home()}
    else if(where==='tgook'){this.alley();if(S.rb)this.clearRub(1);const s=L.spots.sign;this.sign(s[0],s[1],s[2]+.02);const p=L.spots.pot;if(!S.pt)this.pot={x:p[0],z:p[1],y:floorAt(L,p[0],p[1])+.62,st:'seat',yaw:.5,sh:0};else if(S.pt===1){const e=L.spots.roll.at(-1);this.pot={x:e[0],z:e[1],y:floorAt(L,...e)+.1,st:'land',yaw:1.2,sh:0}}}
    else if(L.spots.doze)this.alley()}
  alley(){const L=G.L,gk=G.where==='tgook',d=gk?this.S.dz:G.st.get('trip/'+G.trip.id)?.dz;L.spots.doze.forEach((e,n)=>{const id=gk?e.k:'d'+n;if(d?.[id])return;const z={...DZ[e.k],...e,id,y:floorAt(L,e.x,e.z),ph:n*1.7,t:R()*3,c:0,sh:0};z.m=this.m('z'+id,palGeo(e.k,{s:1}),e.x,e.z,{r:e.a||0,s:1.08});if(e.k==='ladder')z.to=this.dark(e.x,e.z);else if(e.pump)z.to=e.pump;if(e.leaf)z.lf=e.leaf.map((q,i)=>{const id2=`lf${n}_${i}`;this.m(id2,'lpile',q[0],q[1],{r:i*1.3});return{id:id2,x:q[0],z:q[1]}});this.Z.push(z)});
    for(const[i,o]of L.O)if(o.k==='stybox'&&my.day['sb'+G.where+i])L.O.set(i,{...o,c:0})}
  /* 꺼진 가로등 찾기 */
  dark(x,z){const L=G.L;let b=null,bd=1e9;for(const[i,o]of L.O){if(o.k!=='pole')continue;const X=i%L.n+.5,Z=((i/L.n)|0)+.5,d=Math.hypot(X-x,Z-z)+(o.lit?40:0)+Math.abs(L.H[i]-L.h(Math.floor(x),Math.floor(z)))*9;if(d<bd){bd=d;b=[X,Z,i]}}return b}
  home(){const L=G.L,S=this.S,p=this.p;
    if(!p.u&&G.st.can)this.m('umb','umb0',...UMB,{r:.4});
    if(!S.f){this.pit();if(G.st.can)this.woods()}
    if(S.f&&!S.op&&S.pt!==2)this.far();
    if(S.pt===2&&!S.op)this.potHome();
    if(S.op){const s=L.spots.sign,q=L.spots.pot;this.sign(s[0],s[1],s[2]+.02);this.pot={x:q[0],z:q[1],y:floorAt(L,141.5,126.8)+.62,st:'cook',yaw:.35,sh:0};this.chim()}
    if(!p.u||!S.f)L.spots.camp=[Math.floor(LANDING[0]),Math.floor(LANDING[1])-3];else L.spots.camp=[FIRE[0]-1,FIRE[1]]}
  chim(){const m=this.m('chim','chim',158,98,{y:-.6,s:1.5});m.castShadow=false}
  /* ───── 불 자리 ───── */
  pit(){for(let k=0;k<9;k++){const a=k/9*TAU;this.m('ps'+k,'pebble',FP[0]+Math.cos(a)*.62,FP[1]+Math.sin(a)*.62,{r:a*3,s:1.1})}this.wn=0}
  stack(){const k=this.wn++,a=k*1.26,y=floorAt(G.L,...FP),m=this.m('pw'+k,'wood',FP[0]+Math.cos(a)*.2,FP[1]+Math.sin(a)*.2,{y:y+.05+k*.045,r:a,s:.95});m.rotation.z=.5;G.fx.dust(FP[0],y,FP[1],5);G.snd?.play('drop',1,1+k*.06);if(this.wn===WOOD){G.ui.toast(G.I.touch?'다 모였어요. 불 자리를 톡톡톡 눌러서 불어 봐요':'다 모였어요. E 톡톡톡 눌러서 불어 봐요','fire',4600);G.pals.sayK('umbrella','이제 불어! 후후!')}}
  fireOn(live){const L=G.L,i=L.i(...FIRE);for(let k=0;k<9;k++){this.rm('ps'+k);this.rm('pw'+k)}if(!(this.S.pt===2&&!this.S.op)&&!L.O.has(i)){L.O.set(i,{k:'fire',r:0});L.b0.O.set(i,{k:'fire',r:0});G.W.dirty(...FIRE,false)}this.fl[1]=floorAt(L,FP[0]+1.4,FP[1])+1.2;if(!live)this.fl[3]=this.S.op?9:17}
  /* 모래밭에 떠내려온 것들 */
  beach(n,seed,near,r0,r1){const L=G.L,Q=rng(seed),o=[];for(let e=0;e<900&&o.length<n;e++){const x=Math.floor(near[0]+(Q()*2-1)*r1),z=Math.floor(near[1]+(Q()*2-1)*r1);if(!L.in(x,z))continue;const i=L.i(x,z),d=Math.hypot(x+.5-near[0],z+.5-near[1]);if(d<r0||d>r1||L.H[i]<0||L.H[i]>1||L.W[i]||L.O.has(i)||L.F.has(i)||L.B.has(i)||L.U.has(i)||L.T[i]===6||Math.hypot(x+.5-UMB[0],z+.5-UMB[1])<1.4||o.some(p=>Math.hypot(p[0]-x-.5,p[1]-z-.5)<2.1))continue;o.push([x+.5,z+.5])}return o}
  loose(k,x,z,o){const e={k,x,z,ph:R()*6,...o};e.m=new T.Mesh(lib(mdl(k)).g,propMat());e.m.castShadow=true;e.m.rotation.y=R()*6;this.g.add(e.m);this.lo.push(e);return e}
  unloose(e){const i=this.lo.indexOf(e);if(i<0)return false;this.lo.splice(i,1);this.g.remove(e.m);return true}
  woods(){for(const[x,z]of this.beach(8,41,FP,3.6,10))this.loose('wood',x,z,{s:1.15,lb:'나무 줍기',to:FP,give:from=>this.toss('wood',from,[FP[0],floorAt(G.L,...FP)+.3,FP[1]],()=>{if(this.wn<WOOD)this.stack()}),ok:()=>this.wn+this.J('wood')<WOOD+1})}
  J(k){return(G.gang?.J||[]).filter(j=>j.k===k&&j.got).length}
  /* 물 건너 국밥집 */
  far(){const y=-.1;this.m('gkb',lib('gook').g,153.5,113,{y:y+.62,r:0});this.sign(153.5,y+.62+3.28,114.63)}
  /* ───── 아궁이에 솥 올린 뒤 ───── */
  potHome(){const L=G.L,i=L.i(...FIRE);L.O.delete(i);L.b0.O.delete(i);G.W.dirty(...FIRE,false);const y=floorAt(L,...FP);this.m('ag','agung',FP[0],FP[1],{y});this.m('agf','agungf',FP[0],FP[1],{y,cast:false});this.pot={x:FP[0],z:FP[1],y:y+.62,st:'home',yaw:.6,sh:0};this.stir=0;this.solid(1);const K=['onion','radish','cabbage','mush','potato','chili','carrot'];this.beach(7,57,FP,3.8,10).forEach(([x,z],n)=>this.loose(K[n],x,z,{s:.95,lb:`${info(K[n]).n} 줍기`,to:FP,give:from=>this.food(K[n],from),ok:()=>this.pot?.st==='home'&&this.inL.length<FOOD}))}
  solid(v){const L=G.L;for(let a=-1;a<=1;a++)for(let b=-1;b<=1;b++){const i=L.i(FIRE[0]+a,FIRE[1]+b);if(v){if(!L.O.has(i)&&!L.F.has(i)&&!L.P.has(i)||L.P.delete(i))L.O.set(i,{k:'ghostb',r:0})}else if(L.O.get(i)?.k==='ghostb')L.O.delete(i)}}
  food(k,from){const p=this.pot;if(!p)return;this.set({fd:{[uid()+'_'+R().toString(36).slice(2,8)]:k}});const n=this.inL.length;this.toss(k,from,[p.x,p.y+1.7,p.z],()=>{G.fx.splash(p.x,p.y+1.7,p.z,8);G.snd?.play('plop',1,.9+n*.06);p.sh=.5;for(let q=0;q<4;q++)G.fx.steam(p.x,p.y+1.9,p.z,.4);if(n===2)this.potSay('…음? 대파?');if(n===FOOD)this.potSay('…이 냄새… 어디서 맡아 봤는데…')})}
  potSay(t){this.ps=[t,4+t.length*.1,1]}
  /* 누가 잃어버린 걸 주웠을 때 */
  lost(k){const t=IT[k];if(!t)return;const n=Object.keys(IT).filter(i=>IT[i].k==='잃어버린 것'),h=n.filter(i=>my.got[i]).length;G.ui.toast(`${t.n}. ${t.d}`,k,4800);G.fx.spark(G.me.x,G.me.y+1.4,G.me.z,12);if(h===n.length&&!my.seen.lostall){my.seen.lostall=1;G.ui.banner('잃어버린 거 다 찾았어요','도감 한 줄이 꽉 찼어요')}}
  /* ───── 할 수 있는 것 ───── */
  helpers(r=9){const m=G.me,q=this.pot||m;let n=1;for(const e of G.gang.every()){const t=G.pals.rt.get(e.id);if(t&&Math.hypot(t.x-q.x,t.z-q.z)<r+3)n++}for(const o of G.net.P.values())if(o.where===G.where&&Math.hypot(o.x-m.x,o.z-m.z)<r)n++;return n}
  get left(){return this.Z.length}
  extra(){const o=[],m=G.me,S=this.S,p=this.p;if(this.sc||!G.st.can)return o;
    if(this.ho){o.push({x:m.x+Math.sin(m.yaw)*.4,z:m.z+Math.cos(m.yaw)*.4,y:m.y,top:2.6,reach:3,k:'put',label:'내려놓기',icon:'ic_paw',stay:1,run:()=>this.lay()});return o}
    if(G.where==='home'&&!p.u)o.push({x:UMB[0],z:UMB[1],reach:1.5,top:1.7,k:'doze',label:'펴 주기',icon:'pal:umbrella:0',run:()=>this.umb()});
    for(const e of this.lo)if(!e.ok||e.ok())o.push({x:e.x,z:e.z,reach:1.15,top:.9,k:'loose',lo:e,label:e.lb||'줍기',icon:e.k,run:()=>this.grab(e)});
    if(G.where==='home'&&!S.f&&p.u&&this.wn>=WOOD)o.push({x:FP[0],z:FP[1],w:1,h:1,reach:1.7,top:1.3,k:'blow',label:'후후 불기',icon:'fire',stay:0,run:()=>this.blow()});
    const q=this.pot;if(q?.st==='home'){const n=this.inL.length;if(n<FOOD)o.push({x:q.x,z:q.z,w:2.2,h:2.2,reach:1.6,top:2.9,k:'food',label:`넣기 ${n}/${FOOD}`,icon:'onion',run:()=>this.feed()});else o.push({x:q.x,z:q.z,w:2.2,h:2.2,reach:1.6,top:2.9,k:'stir',label:'휘휘 젓기',icon:'i_bowl',run:()=>this.mix()})}
    if(q?.st==='seat')o.push({x:q.x,z:q.z,w:2.2,h:2.2,reach:1.7,top:2.7,k:'lift',label:`다 같이 들기 ${Math.min(NEED,this.helpers())}/${this.need}`,icon:'pal:pot:0',run:()=>this.liftPot()});
    if(q?.st==='land')o.push({x:q.x,z:q.z,w:2,h:2,reach:2,top:2.6,k:'ship',label:'솥 데리고 돌아가기',icon:'ic_boat',run:()=>this.ship()});
    for(const z of this.Z)if(z.up==null)o.push({x:z.x,z:z.z,y:z.y,reach:1.45,top:1.5,k:'doze',label:z.v,icon:`pal:${z.k}:0`,live:()=>this.Z.includes(z)?this.extra().find(t=>t.dz===z):null,dz:z,run:()=>this.rouse(z)});
    if(G.where==='tgook'&&!S.rb&&!this.rubG){const r=G.L.spots.rub;o.push({x:r.x,z:r.z,w:5,h:2,reach:2.2,top:2.4,k:'rub',label:'다 같이 치우기',icon:'ic_people',run:()=>this.rub()})}
    return o}
  /* 멀리 있는 걸 누르면 애들이 물어 온다 */
  order(t){if(t.k!=='loose'||!t.lo)return false;const e=t.lo,m=G.me;if(Math.hypot(e.x-m.x,e.z-m.z)<1.6)return false;const F=G.gang.list().filter(q=>!G.pals.rt.get(q.id).j);if(!F.length)return false;if(G.gang.J.some(j=>j.lo===e))return true;const to=e.to||null;return G.gang.fetch({lo:e,x:e.x,z:e.z,k:e.k,to,tr:to?(this.pot?2.1:1.25):0,ok:()=>this.lo.includes(e)||G.gang.J.some(j=>j.lo===e&&j.got),take:()=>this.unloose(e),give:at=>e.give?e.give(at):give(e.k,1,at)})}
  grab(e){G.me.work({act:'take',tool:'',dur:.36,at:.5,x:e.x,z:e.z,hit:()=>{if(!this.unloose(e))return;G.snd?.play('pick');const m=G.me,a=[e.x,floorAt(G.L,e.x,e.z)+.6,e.z];if(e.give)e.give(a);else give(e.k,1,a)}})}
  /* ───── 1장 ───── */
  umb(){this.uk=(this.uk||0)+1;const m=this.M.get('umb'),k=this.uk;G.snd?.play('cloth',1,.8+k*.15);G.fx.spark(UMB[0],1,UMB[1],4+k*3);this.us=1;G.me.face(...UMB);G.me.work({act:'give',tool:'',dur:.26,n:1});if(k>=3)this.play(this.umbS());else if(k===1)G.ui.bubble('umb','으응… 살살…')}
  *umbS(){this.cut(1);G.V.fly={t:0,d:.8,span:5.6,pitch:.36};this.cam(UMB[0]+.2,floorAt(G.L,...UMB)+1.35,UMB[1]-.2);yield .3;this.rm('umb');const m=this.m('umb',palGeo('umbrella',{off:1}),...UMB,{s:.2});G.snd?.play('swish');G.me.spawn(UMB[0]+.4,UMB[1]-.4,G.V.yaw);G.me.want=G.V.yaw;let t=0;yield d=>{t+=d;const u=clamp(t/.4);m.scale.setScalar(1.9*(1-Math.exp(-7*u)*Math.cos(11*u)));m.position.y=floorAt(G.L,...UMB)+lerp(.2,.72,smooth(0,1,u));return t>.9};G.fx.burst(6,UMB[0],1.9,UMB[1],16,{v:2.2,up:.4,g:7,l:.7,s:.05,c:'#c4f0f8',r:0,w:0});
    G.me.emo='sit';G.me.et=0;this.dry=1;this.cap('찢어진 우산이지만 둘이 쓰기엔 넉넉했어요');yield 3;this.cap('');G.focus=null;this.rm('umb');this.dry=0;G.me.emo=null;this.wk={say:'살 하나 부러졌다고 버리고 가더라. 아직 멀쩡한데. 근데 춥다, 불 피울까?'};this.uk=0;this.sc=null;G.pals.wake('umbrella',UMB,0,{f:1})}
  blow(){const m=G.me;this.bl=Math.min(1.05,this.bl+.17);m.face(...FP);G.snd?.play('swish',.8,1+this.bl*.5);this.pf=.18;const y=m.y+.7;for(let k=0;k<5;k++)G.fx.add(5,lerp(m.x,FP[0],.35),y,lerp(m.z,FP[1],.35),{vx:(FP[0]-m.x)*1.9+(R()-.5)*.5,vz:(FP[1]-m.z)*1.9+(R()-.5)*.5,vy:-.35,d:1.4,l:.5,s:.09,e:.26,c:'#ffffff',a:.55,wait:k*.02});for(let k=0;k<3+this.bl*7;k++)G.fx.add(1,FP[0],floorAt(G.L,...FP)+.4,FP[1],{vx:(R()-.5)*1.1,vz:(R()-.5)*1.1,vy:1+R()*1.4,l:.9,s:.08,c:'#ffb04a',add:1});if(this.bl>=1)this.play(this.lightS())}
  *lightS(){this.cut(1);this.bl=1;const y=floorAt(G.L,...FP);G.snd?.play('match');G.V.shake=.35;G.fx.spark(FP[0],y+.6,FP[1],40,['#ffd35f','#ff9a3a','#fff3b0']);G.fx.add(3,FP[0],y+.06,FP[1],{l:1.6,s:.4,e:11,c:'#ffd890',a:.8,flat:1,add:.7});this.set({f:G.now()});this.bl=0;this.fireOn(1);this.cam(FP[0],y+.6,FP[1]);G.V.fly={t:0,d:3.2,span:19,pitch:.72};G.me.emo='cheer';G.me.et=0;let t=0;yield d=>{t+=d;this.fl[3]=lerp(3,17,smooth(0,1,t/2.6));return t>3};G.snd?.play('fan');this.cap('불이 붙으니까 섬이 다 보였어요');yield 2.2;this.cap('');G.me.emo=null;log('fire');
    /* 물 건너 간판 */
    this.far();this.cam(150,1.6,114);G.V.fly={t:0,d:2.2,span:15,pitch:.5};yield 2.4;this.cap('어, 저기 간판 불이 깜빡거려요. 국밥집 같은데?');yield 3;this.cap('');this.cut(0);G.V.fly={...G.V.fly,t:0,d:1.2,out:1};G.pals.sayK('umbrella','저기 우리 골목 국밥집 맞지? 상자 타고 가 보자. 내가 돛 할게')}
  /* ───── 들어오는 장면 ───── */
  start(){const p=this.p;if(!G.st.can){this.p.in=this.p.u=1;return}/* 딴 기기로 들어왔는데 내 우산이 이미 깨어 있으면 처음부터 다시 안 시킨다 */if(!p.u&&G.pals.all().some(q=>q.k==='umbrella'&&(q.f===uid()||q.by===uid()))){p.in=p.u=1;save()}if(!p.in){this.play(this.intro());return}if(!p.u)this.land_()}
  land_(){const m=G.me;m.spawn(LANDING[0],LANDING[1],-1.2);G.V.cam(.016,m.x,m.y,m.z,{snap:1});G.W.settle()}
  *intro(){const m=G.me,V=G.V,f=G.fx;this.cut(1);this.black(1,1);const done=()=>{this.sc=null;this.black(1);this.play(this.ashore())};this.skip(done);G.enter(roadLand(),'road','x','road');const tz=29.4;let x=9,v=5.6,t=0,by=0,bx,bv=0,off=0;const tr=this.m('tr','truck',x,tz),b=this.m('bx','mybox',x,tz);this.hr=22.8;this.wr=1;this.dimTo=.62;this.dim=.62;m.seat({kind:'sit',hard:1,x,z:tz,y:2,yaw:.6});
    const put=()=>{const s=m.sit;if(s){s.x=s.fx=b.position.x;s.z=s.fz=b.position.z;s.y=s.fy=b.position.y+.12;s.t=Math.max(s.t,.5)}};const ride=d=>{t+=d;x+=v*d;const j=Math.abs(Math.sin(t*9))*.035;tr.position.set(x,floorAt(G.L,30,tz)+j,tz);if(R()<d*14)f.add(6,x-2.4,.9,tz+(R()-.5)*1.8,{vx:-2,vy:1.2,g:7,l:.4,s:.05,c:'#c4f0f8'});if(!off){b.position.set(x-1.72,tr.position.y+1.02+j,tz);b.rotation.set(0,.12,Math.sin(t*3)*.02)}put();this.lit=[[x+3.4,1.2,tz,6],[x-2.9,1.3,tz,2.6]]};
    ride(0);V.fly={t:1,d:1,span:9.5,pitch:.42};this.cam(x,1.6,tz,{snap:1});G.W.settle();this.black(0);const go=s=>{let e=0;return d=>{e+=d;ride(d);this.cam(x-.6,1.6,tz);return e>s}};
    yield go(.5);this.cap('우리 동네 없어지던 날이었어요');yield go(2.5);this.cap('이삿짐 상자에 들어가서 졸고 있었는데');yield go(2.4);this.cap('덜컹!');V.shake=.8;G.snd?.play('drum',1.2,.7);G.snd?.play('rattle');off=1;bx=x-1.72;by=b.position.y;bv=3.4;let e=0,hit=0;const g=floorAt(G.L,30,tz);
    yield d=>{e+=d;ride(d);v=Math.min(9,v+d*1.5);bv-=11*d;by+=bv*d;bx+=(hit?0:-.9)*d;if(by<g+.02){by=g+.02;if(!hit){hit=1;bv=1.6;V.shake=.5;G.snd?.play('drop',1.3,.7);f.splash(bx,g,tz,14);m.emo='cry';m.et=0}else bv=0}b.position.set(bx,by,tz);b.rotation.set(hit?0:Math.sin(e*9)*.35,.12+Math.min(e,.8)*.7,hit?0:Math.sin(e*7)*.25);put();this.cam(lerp(x,bx,clamp(e*1.6)),1.4,tz);if(e>1.1)this.cap('어… 어? 나 아직 여기 있는데');return e>4.2};
    this.cap('');this.black(1);yield .45;m.emo=null;
    /* 바다 */
    G.enter(seaLand(),'road','x','sea0');const c=64;this.lit=[];const b2=this.m('bx','mybox',c,c),cu=this.m('cu','cushion',c+1.2,c+.7);this.hr=23.3;m.seat({kind:'sit',hard:1,x:c,z:c,y:0,yaw:.8});V.fly={t:1,d:1,span:8.5,pitch:.5};this.cam(c,.4,c,{snap:1});G.W.settle();this.black(0);t=0;const bob=s=>{let q=0;return d=>{q+=d;t+=d;b2.position.set(c+Math.sin(t*.7)*.15,.0+Math.sin(t*1.6)*.09,c);b2.rotation.set(Math.sin(t*1.3)*.09,.5+t*.05,Math.sin(t*1.7)*.11);const s0=m.sit;if(s0){s0.x=s0.fx=b2.position.x;s0.z=s0.fz=c;s0.y=s0.fy=b2.position.y+.12;s0.t=Math.max(s0.t,.5);s0.yaw=.8}const w=t*t*.16;cu.position.set(c+1.2+w,.02+Math.sin(t*2+1)*.06,c+.7+w*.35);cu.rotation.set(Math.sin(t*2)*.1,t*.3,0);if(R()<d*2)f.add(3,c+(R()-.5)*3,.05,c+(R()-.5)*3,{l:1.2,s:.2,e:.9,c:'#ffffff',a:.3,flat:1});return q>s}};
    yield bob(.6);this.cap('눈 떠 보니까 바다 한가운데였고');yield bob(2.7);this.cap('깔고 자던 방석은 벌써 저만치 떠내려가고 있었어요');yield bob(3.2);this.cap('');this.black(1);yield bob(.45);yield*this.ashore()}
  *ashore(){const m=G.me,V=G.V;this.p.in=1;save();G.focus=null;m.emo=null;if(m.sit)m.sit=null;this.hr=null;this.wr=null;this.lit=[];this.bk&&(this.bk.style.opacity=1);this.cap('');this.sk?.remove();this.sk=null;m.body.dress(my.look);G.enter(G.L0,'home','land');this.land_();V.fly={t:1,d:1,span:7.5,pitch:.5};m.emo='cry';m.et=0;yield .5;this.black(0);yield .7;this.cap('떠밀려 온 데는 처음 보는 섬이었어요');yield 2.2;this.cap('');m.emo=null;this.cut(0);V.fly={...V.fly,t:0,d:1.1,out:1};G.net.set({w:'home'});this.t0=0}
  /* ───── 배 타고 나가기 ───── trip 이 불러 쓴다 */
  /* ───── 골목: 자는 애들 깨우기 ───── */
  rouse(z){const m=G.me;if(z.up!=null)return;if(z.how==='dance'){m.emo='dance'+(1+Math.floor(R()*3));m.et=0;G.snd?.play('static',.8);return}
    if(z.how==='tap'){z.c++;z.sh=1;m.work({act:'give',tool:'',dur:.24,n:1,x:z.x,z:z.z,loose:1});G.snd?.play(z.s,1,.85+z.c*.12);G.fx.spark(z.x,z.y+.8,z.z,4+z.c*3);if(z.s==='twang'||z.s==='bell')G.fx.notes(z.x,z.y+1.2,z.z);if(z.s==='hug')G.fx.hearts(z.x,z.y+1,z.z,5);if(z.c>=z.n){z.up=.55}return}
    this.ho=z;z.d=0;z.lx=m.x;z.lz=m.z;m.lift=z.how==='carry'?1:0;G.snd?.play('pick');G.ui.toast(z.d_||DZ[z.k].d,`pal:${z.k}:0`,3600)}
  lay(){const z=this.ho;if(!z)return;this.ho=null;const m=G.me;m.lift=0;z.x=m.x+Math.sin(m.yaw)*.9;z.z=m.z+Math.cos(m.yaw)*.9;if(!free(G.L,Math.floor(z.x),Math.floor(z.z),G.now())){z.x=m.x;z.z=m.z}z.y=floorAt(G.L,z.x,z.z);z.m.rotation.set(0,z.a||0,0);G.snd?.play('drop')}
  carry(dt){const z=this.ho,m=G.me,L=G.L;if(!z)return;const t=U.uT.value,fx=Math.sin(m.yaw),fz=Math.cos(m.yaw),mv=m.sp>1;if(m.mode==='swim'){this.lay();return}
    if(z.how==='carry'){z.m.position.set(m.x,m.y+1.32+(mv?Math.abs(Math.sin(t*11))*.07:0),m.z);z.m.rotation.set(z.k==='ladder'?1.35:0,m.yaw,Math.sin(t*9)*.05);const g=z.to;if(g&&Math.hypot(g[0]-m.x,g[1]-m.z)<(z.k==='ladder'?1.9:2.2)){this.ho=null;m.lift=0;m.stop();const a=Math.atan2(g[0]-m.x,g[1]-m.z);z.x=m.x+Math.sin(a+1.2)*1;z.z=m.z+Math.cos(a+1.2)*1;if(!free(L,Math.floor(z.x),Math.floor(z.z),G.now())){z.x=m.x;z.z=m.z}z.y=floorAt(L,z.x,z.z);z.m.rotation.set(0,z.a||0,0);m.face(...g);
        if(z.k==='ladder'){const o=L.O.get(g[2]);z.x=g[0]+Math.sin(a+Math.PI)*.55;z.z=g[1]+Math.cos(a+Math.PI)*.55;z.y=floorAt(L,z.x,z.z);G.snd?.play('squeak');this.late=[.5,()=>{if(o){L.O.set(g[2],{...o,lit:1.1});G.W.dirty(g[2]%L.n,(g[2]/L.n)|0,false)}G.snd?.play('match');G.fx.spark(g[0],z.y+3.3,g[1],20);G.ui.toast('가로등 켜졌다!','ic_talk')}]}else{G.snd?.play('water');G.fx.splash(z.x,z.y+.7,z.z,16);G.fx.splash(g[0],z.y+.5,g[1],10)}z.up=z.k==='ladder'?1.5:.7}}
    else{const d=Math.hypot(m.x-z.lx,m.z-z.lz);z.lx=m.x;z.lz=m.z;if(d<1)z.d+=d;const r=z.how==='push'?1.0:.75;z.x=m.x+fx*r;z.z=m.z+fz*r;z.y=Math.max(floorAt(L,m.x,m.z),floorAt(L,z.x,z.z)-.4);z.m.position.set(z.x,z.y+(mv?Math.abs(Math.sin(t*16))*.05:0),z.z);
      if(z.how==='push'){z.m.rotation.set(0,m.yaw,mv?Math.sin(t*21)*.05:0);if(mv&&(z.sq=(z.sq||0)-dt)<=0){z.sq=.32;G.snd?.play('squeak',.5,.9+R()*.3);G.fx.dust(z.x,z.y,z.z,2)}if(z.d>13){this.ho=null;z.up=.35}}
      else{z.m.rotation.set(-.35,m.yaw,Math.sin(t*(mv?13:3))*.28);for(const l of[...z.lf||[]])if(Math.hypot(l.x-z.x,l.z-z.z)<1.15){z.lf.splice(z.lf.indexOf(l),1);this.rm(l.id);G.snd?.play('brush',1,1+(4-z.lf.length)*.1);G.fx.burst(4,l.x,z.y+.3,l.z,22,{v:2.6,up:2.4,g:3,d:1.2,l:1.6,s:.09,j:.6,c:['#e8a04a','#d8683a','#f0c860'],w:5});give('leaf',1,[l.x,z.y+.4,l.z])}if(!z.lf?.length){this.ho=null;z.up=.4}}}}
  wake(z){const i=this.Z.indexOf(z);if(i<0)return;this.Z.splice(i,1);this.rm('z'+z.id);for(const l of z.lf||[])this.rm(l.id);if(G.where==='tgook')this.set({dz:{[z.k]:1}});else G.st.put('trip/'+G.trip.id,{dz:{[z.id]:1}});G.me.emo=null;this.wk={say:DZ[z.k].say};G.act.count('rouse');G.pals.wake(z.k,[z.x,z.z],0,{f:1,q:1})}
  /* ───── 막힌 계단 ───── */
  rub(){const r=G.L.spots.rub,T0=r.T.slice();this.rubJ=G.gang.big({key:'rub',x:r.x,z:r.z+.6,rx:2.1,r:1.1,arc:[.12,Math.PI-.12],need:this.S.rb?1:4,hp:r.hp,top:2.6,ok:()=>!this.S.rb&&G.where==='tgook',hit:e=>{G.V.shake=Math.max(G.V.shake,.12);G.fx.chips(e.x,e.y+.6,e.z-.6,6,['#c98d58','#b8553f','#e6b47c']);G.snd?.play(R()<.5?'chop':'crack',.7,.8+R()*.4);const j=this.rubJ,n=j?Math.floor((1-j.hp/j.hp0)*T0.length):0;while(T0.length-n<r.T.length&&r.T.length>1){const i=r.T.shift(),x=i%G.L.n,z=(i/G.L.n)|0;G.L.O.delete(i);G.W.dirty(x,z,false);G.fx.dust(x+.5,floorAt(G.L,x+.5,z+.5),z+.5,9);G.snd?.play('fall',.7,1.2)}},done:()=>{this.rubJ=null;this.set({rb:1});this.clearRub();G.V.shake=.5;G.snd?.play('fan');for(const q of G.gang.list())G.pals.rt.get(q.id).hop=1;G.me.emo='cheer';G.me.et=0;this.late=[1.4,()=>{if(G.me.emo==='cheer')G.me.emo=null;G.pals.sayAny('뚫렸다! 국밥집 저 위야')}]}});if(G.gang.list().length+1<4)G.ui.toast('넷은 붙어야 꿈쩍할 것 같아요. 자는 애들부터 더 깨워요','ic_people',4200)}
  clearRub(q){const L=G.L,r=L.spots.rub;for(const i of r.T){L.O.delete(i);G.W.dirty(i%L.n,(i/L.n)|0,false);if(!q)G.fx.dust(i%L.n+.5,L.top(i%L.n,(i/L.n)|0),((i/L.n)|0)+.5,6)}r.T=[];this.rubG=1}
  /* ───── 솥 ───── */
  get need(){const n=this.helpers();return this.left?NEED:Math.min(NEED,Math.max(2,n))}
  liftPot(){const q=this.pot,n=this.helpers();q.sh=.6;G.snd?.play('rattle',1,.7);if(n<this.need){G.me.emo='cheer';G.me.et=0;this.late=[.7,()=>{G.me.emo=null}];G.ui.toast(`꿈쩍도 안 해요. 여섯은 있어야겠어요. 지금은 ${n}`,'pal:pot:0',4200);this.potSay('쿠울…');return}
    q.st='carry';q.v=0;const F=G.gang.list().map(e=>e.id);G.gang.ca={who:F,ring:Math.max(4,Math.min(7,F.length)),rx:1.38,rz:1.38,x:q.x,z:q.z,yaw:0,up:0};G.snd?.play('hello');G.fx.dust(q.x,q.y-.6,q.z,10);G.pals.sayAny('하나, 둘, 영차!');G.ui.toast('앞장서서 걸어요. 다 같이 들고 따라와요','ic_people',3600)}
  *rollS(){const q=this.pot,P=G.L.spots.roll,m=G.me;q.st='roll';G.gang.ca=null;G.gang.ch=q;G.snd?.play('no');G.V.shake=.4;this.potSay('음냐?');this.cap('어어어! 솥 굴러간다!');G.focus=[q.x,q.y,q.z];let i=0,v=1.5,vy=3,y=q.y,bt=0,t=0;
    yield d=>{t+=d;const e=P[i];if(!e)return true;v=Math.min(i<1?7.6:6.4,v+d*7);const dx=e[0]-q.x,dz=e[1]-q.z,l=Math.hypot(dx,dz)||1;if(l<v*d+.05){i++;G.V.shake=.35;G.snd?.play('drum',1,.7+R()*.3);G.fx.dust(q.x,floorAt(G.L,q.x,q.z),q.z,10);return i>=P.length}q.x+=dx/l*v*d;q.z+=dz/l*v*d;q.dx=dx/l;q.dz=dz/l;q.rl=(q.rl||0)+v*d*.95;const f=floorAt(G.L,q.x,q.z)+.95;vy-=22*d;y+=vy*d;if(y<f){y=f;vy=2.2+R()*2.6;G.snd?.at('drum',q.x,q.z,.7);G.fx.dust(q.x,f-.9,q.z,4);if(R()<.4)G.V.shake=.2}q.y=y;G.focus=[lerp(m.x,q.x,.62),q.y,lerp(m.z,q.z,.62)];if(t>1.8)this.cap('');return false};
    this.cap('');G.focus=null;let u=0;const y0=floorAt(G.L,q.x,q.z)+.1;yield d=>{u+=d;q.y=lerp(q.y,y0,1-Math.exp(-9*d));q.rl=lerp(q.rl%TAU,0,1-Math.exp(-6*d));q.sp=Math.max(0,1-u)*14;q.yaw+=q.sp*d;if(R()<d*10)G.fx.dust(q.x,y0,q.z,2);return u>1.2};q.rl=0;q.st='land';G.gang.ch=null;this.set({pt:1});G.snd?.play('drop',1.2,.6);this.potSay('누가 밀었어… 쿨쿨…');G.act.count('roll')}
  ship(){if(G.trip.busy)return;G.trip.home({pot:1})}
  /* ───── 우리 섬에서 끓이기 ───── */
  feed(){const m=G.me,p=this.pot;let k=['onion','radish','cabbage','mush','potato','chili','carrot'].find(k=>cnt(k));if(!k)k=Object.keys(my.bag).find(i=>{const t=info(i);return t.e&&!t.dish&&!IT[i]?.rare&&lib(t.m)});if(!k){G.ui.toast('넣을 게 없어요. 모래밭에 떠내려온 것부터 주워 와요','onion',3800);return}if(this.inL.length>=FOOD||!take(k,1))return;m.work({act:'give',tool:'',dur:.3,n:1,x:p.x,z:p.z});this.food(k,[m.x,m.y+1.2,m.z])}
  mix(){const m=G.me,p=this.pot;this.stir++;p.sh=.5+this.stir*.2;m.work({act:'stir',tool:'',dur:.34,n:1,x:p.x,z:p.z});G.snd?.play('boil',1,.8+this.stir*.1);for(let k=0;k<4+this.stir*2;k++)G.fx.steam(p.x+(R()-.5)*1.2,p.y+1.7,p.z+(R()-.5)*1.2,.5);if(this.stir===3)this.potSay('…간은 봤어?');if(this.stir>=6)this.play(this.dawnS())}
  /* 솥이 깨고, 아침 되고, 국밥집이 떠내려온다 */
  *dawnS(){const p=this.pot,L=G.L,V=G.V,f=G.fx,m=G.me;if(!p||p.st!=='home')return;this.cut(1);this.hr=23.4;this.wr=.3;this.hold=1;p.st='wake';V.fly={t:0,d:1,span:6.6,pitch:.42};this.cam(p.x,p.y+.7,p.z);m.want=Math.atan2(p.x-m.x,p.z-m.z);let t=0;yield d=>{t+=d;p.sh=.3+t*.6;if(R()<d*30){const e=R()*TAU;f.add(1,p.x+Math.cos(e)*2.4,p.y+R()*1.6,p.z+Math.sin(e)*2.4,{vx:-Math.cos(e)*2.4,vz:-Math.sin(e)*2.4,vy:.3,l:.7,s:.15,c:'#ffe58a',add:.9})}if(R()<d*9)G.snd?.play('rattle',.6,.8+t*.2);return t>2.2};
    p.st='up';p.ut=0;p.sh=0;G.snd?.play('wake',1.2);V.shake=.7;f.spark(p.x,p.y+1.3,p.z,54);f.add(3,p.x,p.y-.5,p.z,{l:1.3,s:.6,e:8,c:'#fff0b0',a:.9,flat:1,add:.6});for(const q of G.gang.list())G.pals.rt.get(q.id).hop=1;m.emo='cheer';m.et=0;this.set({op:G.now(),pt:3,lt:0});yield 1.5;for(let k=0;k<14;k++)f.steam(p.x+(R()-.5),p.y+1.9,p.z+(R()-.5),.6);this.cap('어우, 잘 잤다. 벌써 국이 다 됐네');yield 2.6;this.cap('다들 밥은 먹었고?');yield 2.2;this.cap('');
    /* 불빛이 바다까지 */
    m.emo=null;this.cam(p.x,p.y,p.z);V.fly={t:0,d:3.4,span:26,pitch:.8};t=0;const r0=this.fl[3];yield d=>{t+=d;const u=smooth(0,1,t/3.6);this.fl[3]=lerp(r0,46,u);this.wr=.3*(1-u);this.hr=t<1.2?23.4:lerp(4.4,5.7,smooth(1.2,3.8,t));return t>4};this.cap('비가 그치고 날이 밝았어요');
    /* 국밥집이 온다 */
    this.rm('gkb');if(SG)SG.visible=false;const sl=this.slab();t=0;const D=7;this.cam(GK.c[0]-2,1,GK.c[1]+1);V.fly={t:0,d:2,span:17,pitch:.55};G.snd?.play('wave');yield d=>{t+=d;const u=clamp(t/D),e=1-Math.pow(1-u,2.2),x=GK.c[0]+18*(1-e),z=GK.c[1]-6*(1-e),b=Math.sin(t*1.5)*.10*(1-u);sl.position.set(x-1,.72+b,z+3);sl.rotation.z=Math.sin(t*1.2)*.02*(1-u);this.sign(x,.72+b+3.28,z+1.65);this.hr=lerp(5.6,6.9,u);if(t>2.4&&t<5.6)this.cap('어라, 국밥집이 통째로 떠내려오는데요');if(R()<d*9)f.splash(x-3.6,0,z+(R()-.5)*8,5);return u>=1};this.cap('');
    G.snd?.play('drum',1.3,.6);G.snd?.play('stone');V.shake=.8;this.rm('slab');const had=G.pals.all().some(q=>!q.f);this.pot=null;for(const k of['ag','agf'])this.rm(k);this.solid(0);dock(L);G.W.dirtyAll();G.W.deep();G.W.settle();this.fl[3]=9;L.O.set(L.i(...FIRE),{k:'fire',r:0});G.W.dirty(...FIRE,false);for(const e of[...this.lo])this.unloose(e);this.home();this.serve();for(let k=0;k<12;k++)f.dust(GK.x0+R()*12,.8,GK.z0+R()*12,3);yield 1;
    m.spawn(142.5,127.6,0);m.want=Math.PI*.75;for(const q of G.gang.list()){const r=G.pals.rt.get(q.id);r.x=142.5+(R()-.5)*3;r.z=128+R();r.y=.72}G.gang.tr.clear();this.cam(142.5,1.6,123.5);V.fly={t:0,d:1.4,span:12.5,pitch:.46};yield .8;G.party(142.5,4.4,122.6,70);G.snd?.play('fan',1.2);this.cap('국밥집 문 열었어요!');m.emo='cheer';m.et=0;for(const q of G.gang.list())G.pals.rt.get(q.id).hop=1;yield 3.4;m.emo=null;
    this.hold=0;if(had){yield .05}if(had){const O=G.pals.all().filter(q=>!q.f).slice(0,8);O.forEach((q,k)=>{const r=G.pals.rt.get(q.id);if(r){r.x=129.5+(k%3)*.9;r.z=124.6+Math.floor(k/3)*.9;r.y=.3;r.path=null;r.pet=3.5;r.hop=1}});this.cam(130.4,.8,125);V.fly={t:0,d:1.2,span:7.5,pitch:.45};yield 1.2;for(const q of O.slice(0,3))f.splash(130+R()*2,.2,125+R(),10);this.cap(`${J(O.slice(0,3).map(q=>q.n).join(', '),'이','가')} 냄새 맡고 떠내려왔어요!`);G.snd?.play('hello');yield 3.2}
    this.cap('');G.st.put('isle/town',{t0:G.now()});this.hr=null;this.wr=null;this.cut(0);V.fly={...V.fly,t:0,d:1.2,out:1};log('gook');G.act.count('gook');this.p.op=1;save();this.late=[.6,()=>{if(!G.ui.sheet)G.ui.open('chap')}]}
  /* 국밥집이 얹힌 바위 */
  slab(){const g=new T.Group(),S='#8f7a5e',bx=(w,h,d,y,c)=>{const m=new T.Mesh(new T.BoxGeometry(w,h,d),new T.MeshStandardMaterial({color:c,roughness:1}));m.position.y=y;m.receiveShadow=true;g.add(m)};bx(13,1.6,13,-.86,S);bx(12.7,.12,12.7,-.02,'#d2c6a8');const X=GK.x0+6.5,Z=GK.z0+6.5;for(const[k,x,z,r]of[['gook',142.5,121,0],['agung',140.5,124.5,0],['table',144.5,125.5,0],['table',144.5,128.5,0],['stool',143.5,125.5,0],['stool',145.5,128.5,0],['pyeong',137,123,0],['pole',137.5,119.5,0],['meju',146.5,120.5,0]]){const m=new T.Mesh(lib(k).g,propMat());m.castShadow=m.receiveShadow=true;m.position.set(x-X,.04,z-Z);m.rotation.y=r;g.add(m)}this.g.add(g);this.M.set('slab',g);return g}
  /* 첫 국은 바로 떠먹게 */
  serve(){const i=G.L.i(139,123),sid=Date.now(),u=uid(),inn={},L0=this.inL.length?this.inL:['onion','radish','cabbage','mush','potato'];L0.forEach((k,n)=>inn[`${u}_${n}`]=[k,u,my.name||'나',G.now(),sid]);G.st.set('soup/h'+i,{sid,in:inn,go:G.now()-G.act.BOIL-36e5,gs:sid,inn:1,more:6,star:1})}
  /* ───── 국밥집 연 뒤 ───── */
  grow(){const n=(this.S.lt||0)+1;this.set({lt:n});const q=this.pot;if(q)G.fx.add(3,q.x,q.y,q.z,{l:2,s:1,e:20,c:'#ffe2a0',a:.8,flat:1,add:.6});G.snd?.play('fan');G.ui.banner('불빛이 더 멀리 가요',G.trip.piece(n).n+'까지 보여요',4600);log('light',G.trip.piece(n).n)}
  what(i,o){const L=G.L,x0=i%L.n,z0=(i/L.n)|0;
    if(o.k==='bigpot'){const s=G.act.soupS(G.st.get(G.act.soupP(i)));return{i,x:x0+1.5,z:z0+1.5,w:2.6,h:2.6,reach:1.3,top:2.9,k:'cook',label:s.st==='done'?'한 그릇 뜨기':s.st==='boil'?'끓는 중':s.L.length?'국거리 넣기':'국 끓이기',icon:'i_bowl',run:()=>G.ui.open('pot',i)}}
    const x=x0+.5+(o.dx||0),z=z0+.5+(o.dz||0),b={i,x,z,reach:1.35,top:1.7};
    if(o.k==='stybox'){if(!o.c)return null;return{...b,top:1.2,k:'stybox',label:`${info(o.c).n} 뽑기`,icon:o.c,run:()=>G.me.work({act:'tend',tool:'',dur:.4,x,z,hit:()=>{const c=L.O.get(i);if(!c?.c)return;L.O.set(i,{...c,c:0});G.W.play(x0,z0,2);G.W.dirty(x0,z0,false);my.day['sb'+G.where+i]=dayOf(G.now());give(c.c,2,[x,floorAt(L,G.me.x,G.me.z)+.5,z]);G.snd?.play('pop');save()}})}}
    if(o.k==='pump')return{...b,x:x0+1,z:z0+1,w:1.6,h:1.6,k:'pump',label:'물 틀기',icon:'ic_paw',run:()=>G.me.work({act:'stir',tool:'',dur:.5,x:x0+1,z:z0+1,hit:()=>{G.snd?.play('water');G.fx.splash(x0+1,L.top(x0,z0)+.5,z0+1.2,14)}})};
    if(o.k==='notice')return{...b,top:2,k:'note',label:'게시판 보기',icon:'signpost',run:()=>G.ui.open('ask2',{t:'골목 게시판',i:'signpost',big:NOTICE[(i+hstr(G.where))%NOTICE.length],d:'비에 젖어서 글씨가 좀 번졌어요',b:'닫기',f:()=>0})};
    if(o.k==='bike')return{...b,k:'bike',label:'따르릉',icon:'p_bell',run:()=>{G.snd?.play('bell');G.W.play(x0,z0,2);G.fx.notes(x,L.top(x0,z0)+1,z)}};
    if(o.k==='meju')return{...b,k:'meju',label:'항아리 두드리기',icon:'ic_paw',run:()=>{G.snd?.play('drum',.8,1+R()*.5);G.W.play(x0,z0,2)}};
    return null}
  /* ───── 지금 할 일 ───── */
  task(){if(!G.st.can)return null;const S=this.S,p=this.p,L=G.L,m=G.me,w=G.where,at=(x,z,h=1.6)=>[x,floorAt(L,x,z)+h,z],near=A=>{let b=null,bd=1e9;for(const e of A){const d=Math.hypot(e.x-m.x,e.z-m.z);if(d<bd){bd=d;b=e}}return b};if(this.sc)return null;
    if(w==='home'){if(!p.u)return{i:'pal:umbrella:0',t:'저 우산 뭐라고 하는데?',d:'모래밭에 꽂힌 우산한테 가 봐요',at:at(...UMB,2.7)};
      if(!S.f){if(this.wn<WOOD){const e=near(this.lo);return{i:'wood',t:`떠내려온 나무 모으기 ${this.wn}/${WOOD}`,d:G.I.touch?'나무를 톡 누르면 우산이 물어 와요':'나무를 누르면 우산이 물어 와요',at:e&&at(e.x,e.z,.9)}}return{i:'fire',t:'불 피우기',d:'후후 불어요. 쉬면 꺼져요',at:at(...FP,1.3)}}
      if(!S.op){if(S.pt===2){const n=this.inL.length;if(n<FOOD){const e=near(this.lo);return{i:'onion',t:`국거리 넣기 ${n}/${FOOD}`,d:'모래밭에 있는 걸 누르면 애들이 물어다 넣어요',at:e?at(e.x,e.z,.9):at(this.pot.x,this.pot.z,3)}}return{i:'i_bowl',t:'국 휘휘 젓기',d:'솥이 뭐라고 중얼거려요',at:[this.pot?.x??FP[0],3.4,this.pot?.z??FP[1]]}}const b=L.spots.boat;return S.pt===1?{i:'pal:pot:0',t:'솥 데리러 가기',d:'골목 아래에 두고 왔어요. 상자 타요',at:at(b[0],b[1],1.6)}:{i:'ic_boat',t:'국밥집 불빛 따라가기',d:'상자 타면 돼요',at:at(b[0],b[1],1.6)}}
      if(!my.cnt.bowl&&G.act.soupS(G.st.get('soup/h'+L.i(139,123))).st==='done')return{i:'i_bowl',t:'국밥 한 그릇 먹기',d:'솥을 누르면 떠 줘요',at:[L.spots.pot[0],3.6,L.spots.pot[1]]};
      const n=Object.keys(my.bag).reduce((a,k)=>a+(info(k).e&&!info(k).dish&&my.bag[k]>0?my.bag[k]:0),0),b=L.spots.boat;if(!my.cnt.trip2)return{i:'ic_boat',t:`${G.trip.piece(S.lt||0).n} 가 보기`,d:'불빛 끝에 골목이 하나 더 떠 있어요',at:[b[0],1.8,b[1]]};
      if(n>=FOOD&&G.act.soupS(G.st.get('soup/h'+L.i(139,123))).st!=='done')return{i:'onion',t:'국 또 끓이기',d:'국거리 다섯 개 넣으면 불빛이 커져요',at:[L.spots.pot[0],3.6,L.spots.pot[1]]};
      return{i:'ic_boat',t:(S.lt||0)<5?`목욕탕 굴뚝까지 불빛 ${S.lt||0}/5`:'목욕탕 굴뚝이 코앞이에요',d:(S.lt||0)<5?'국 끓여서 불빛을 키워요. 국거리는 골목에도 있어요':'목욕탕은 아직 짓는 중이에요. 그동안 골목 더 다녀와요'}}
    if(w==='tgook'){const q=this.pot,n=this.helpers(99);if(this.ho){const z=this.ho,g=z.to||(z.lf&&near(z.lf)&&[near(z.lf).x,near(z.lf).z]);return{i:`pal:${z.k}:0`,t:DZ[z.k].d,d:`"${z.h[0]}"`,at:g?at(g[0],g[1],z.k==='ladder'?3.6:1.4):null}}
      if(q?.st==='land')return{i:'pal:pot:0',t:'솥 데리고 돌아가기',d:'우리 섬 불에 올려 봐요',at:[q.x,q.y+2.7,q.z]};if(q?.st==='rem')return{i:'pal:pot:0',t:'솥 같이 들기',d:'옆에 붙어서 같이 내려가요',at:[q.x,q.y+2.7,q.z]};if(q?.st==='carry')return{i:'pal:pot:0',t:'계단 아래로 앞장서기',d:'천천히요, 천천히',at:at(20.5,30,1.6)};
      if(!S.rb){if(n<4){const e=near(this.Z);return{i:e?`pal:${e.k}:0`:'ic_talk',t:`잠꼬대하는 애들 깨우기 ${n-1}/3`,d:'뭘 하고 싶다는지 들어 봐요',at:e&&[e.x,e.y+2.7,e.z]}}return{i:'ic_people',t:'막힌 계단 뚫기',d:'누르면 다 같이 달려들어요',at:at(20.5,30.4,1.8)}}
      if(q?.st==='seat'){if(n<NEED&&this.left){const e=near(this.Z);return{i:`pal:${e.k}:0`,t:`솥 들 애들 모으기 ${n}/${NEED}`,d:'아직 자는 애들이 있어요',at:[e.x,e.y+2.7,e.z]}}return{i:'pal:pot:0',t:'솥 들기',d:'다 같이 들어요',at:[q.x,q.y+2.7,q.z]}}
      return{i:'ic_boat',t:'우리 섬으로 돌아가기',d:'솥은 벌써 갔어요',at:at(L.spots.boat[0],L.spots.boat[1]-2,1.8)}}
    if(L.spots.doze){if(this.ho)return{i:`pal:${this.ho.k}:0`,t:DZ[this.ho.k].d,d:`"${this.ho.h[0]}"`,at:this.ho.to?at(this.ho.to[0],this.ho.to[1],this.ho.k==='ladder'?3.6:1.4):null};const e=near(this.Z);if(e)return{i:`pal:${e.k}:0`,t:`잠꼬대하는 애 깨우기 · ${this.Z.length} 남음`,d:'누가 잃어버린 것도 찾아봐요',at:[e.x,e.y+2.7,e.z]};let k=0;for(const q of L.P.values())if(q.lost)k++;return{i:'ic_boat',t:k?`누가 잃어버린 것 찾기 · ${k} 남음`:'다 둘러봤어요',d:k?'바닥에 반짝거리는 게 있어요':'국거리 챙겨서 돌아가요'}}
    return null}
  /* ───── 매번 ───── */
  update(dt){this.tick(dt);/* 여기서 섬이 바뀔 수 있으니 땅은 그다음에 잡는다 */const S=this.S,p=this.p,L=G.L,f=G.fx,m=G.me,t=U.uT.value,play=!G.booting;if(this.late&&(this.late[0]-=dt)<=0){const g=this.late[1];this.late=null;g()}
    /* 시간이랑 비 */
    if(play){let h=null,w=null,d=1;if(this.hr!=null){h=this.hr;w=this.wr??0;d=this.sc&&G.where==='road'?.62:this.dimTo2??1}else if(!p.u){h=23.2;w=1;d=S.f?.85:.58}else if(!S.f){h=23.2;w=.75;d=.58}else if(!S.op){h=23.4;w=.3;d=1}if(this.dry)w=.25;if(h==null){if(this.ov){delete G.hour;delete G.wet;this.ov=0;this.wet=0}}else{this.ov=1;this.wet=damp(this.wet,w,this.hr!=null?6:1.6,dt);G.hour=h;G.wet=this.wet}this.dim=damp(this.dim,d,1.3,dt);G.V.dim=this.dim;G.ui.root.classList.toggle('pre',!this.fun);
      if(S.op&&G.where==='home'&&!L.gk&&!this.sc){dock(L);G.W.dirtyAll();G.W.deep();this.clear();this.fireOn(0);this.home();G.ui.banner('국밥집이 열렸어요','누가 솥을 깨웠나 봐요',4600)}
      if(S.f&&this.M.has('ps0')&&!this.sc){this.fireOn(0);this.far();for(const e of[...this.lo])this.unloose(e)}if((this.sy=(this.sy||0)-dt)<0){this.sy=.5;this.sync()}if(S.rb&&G.where==='tgook'&&L.spots.rub.T.length&&!this.rubJ)this.clearRub()}
    else this.dim=G.V.dim=1;
    /* 불 */
    const L0=this.lt=[];if(G.where==='home'){if(this.bl>0){this.bl=Math.max(0,this.bl-dt*.16);this.fl[3]=S.f?this.fl[3]:.6+this.bl*4}else if(!S.f)this.fl[3]=0;if(this.fl[3]>.1)L0.push(this.fl);if(!S.f&&this.bl>.1&&R()<dt*this.bl*26)f.add(0,FP[0]+(R()-.5)*.4,floorAt(L,...FP)+.35,FP[1]+(R()-.5)*.4,{vy:.8+R()*.6,l:.5,s:.16,e:.03,c:R()<.5?'#ff9a3a':'#ffd35f',add:.8,a:this.bl});if(!S.f&&p.u&&this.wn>=WOOD&&this.bl>0&&(this.pf=(this.pf||0)-dt)<-.7){this.pf=.2;this.bl+=.05;const r=G.pals.byK('umbrella');if(r){r.hop=.7;f.add(5,r.x,r.y+.8,r.z,{vx:(FP[0]-r.x)*1.5,vz:(FP[1]-r.z)*1.5,l:.5,s:.1,e:.3,c:'#fff',a:.5})}}}
    for(const e of this.lit)L0.push(e);
    /* 간판 */
    if(SG?.visible){const b=S.op&&G.where==='home'?1:Math.sin(t*2.1)>-.72&&Math.sin(t*23)>-.9&&Math.sin(t*7.3)>-.93?1:.22;SG.material.color.setScalar(lerp(.35,1.15,b)*(U.uNight.value>.4?1:.92));if(U.uNight.value>.2)L0.push([this.sg[0],this.sg[1],this.sg[2],this.sg[3]*b*(S.op?1:1.5)])}
    /* 우산 */
    const um=this.M.get('umb');if(um&&!this.sc){this.us=Math.max(0,(this.us||0)-dt*2.4);um.rotation.set(Math.sin(t*1.1)*.05,.4,Math.sin(t*30)*.22*this.us+Math.sin(t*1.4)*.05);const d=Math.hypot(m.x-UMB[0],m.z-UMB[1]);G.ui.tag('umb',UMB[0],floorAt(L,...UMB)+1.7,UMB[1],'',0,play&&d<16);if(play&&(this.uh=(this.uh??.6)-dt)<0){this.uh=5.2;const A=['비 오는데… 나 좀 펴 줘…','쿨… 춥다…','거기 누구 있어…?'];G.ui.bubble('umb',A[this.ui_=((this.ui_??-1)+1)%A.length])}}
    /* 자는 애들 */
    for(const z of[...this.Z]){z.sh=Math.max(0,z.sh-dt*3);const h=this.ho===z;if(!h){const s=1+Math.sin(t*1.5+z.ph)*.028;z.m.position.set(z.x,z.y+z.sh*Math.abs(Math.sin(t*24))*.12,z.z);z.m.scale.set(1.08/Math.sqrt(s),1.08*s,1.08/Math.sqrt(s));z.m.rotation.z=Math.sin(t*34)*.14*z.sh;const d=Math.hypot(m.x-z.x,m.z-z.z);if(R()<dt*.6&&d<18)f.add(0,z.x+.2,z.y+1.1,z.z,{vy:.45,vx:.15,l:1.8,s:.06,e:.15,c:'#ffffff',a:.8});G.ui.tag('z'+z.id,z.x,z.y+1.45,z.z,'',0,play&&!this.sc&&d<11);if(d<9&&(z.t-=dt)<0){z.t=6+R()*3;G.ui.bubble('z'+z.id,z.h[z.hi=((z.hi??-1)+1)%z.h.length])}
        if(z.how==='dance'&&d<3.6&&m.emo?.startsWith('dance')&&!z.up){z.dt=(z.dt||0)+dt;z.sh=.4;if((z.nt=(z.nt||0)-dt)<0){z.nt=.42;f.notes(z.x,z.y+1.2,z.z,['#e8683f','#2f9296','#d9a22c'][Math.floor(R()*3)]);G.snd?.play('twang',.5,.9+R()*.4);for(const q of G.gang.list()){const r=G.pals.rt.get(q.id);if(R()<.5)r.hop=.7}}if(z.dt>2.8)z.up=.1}}
      if(z.up!=null&&(z.up-=dt)<=0&&!G.pals.wk&&!this.sc){this.wake(z)}}
    if(this.ho)this.carry(dt);
    /* 바닥에 떨어진 것들 */
    for(const e of this.lo){const y=floorAt(L,e.x,e.z);e.m.position.set(e.x,y+.05+Math.abs(Math.sin(t*2+e.ph))*.05,e.z);e.m.scale.setScalar(e.s||1);if(R()<dt*.5)f.add(1,e.x+(R()-.5)*.5,y+.5,e.z+(R()-.5)*.5,{vy:.4,l:.9,s:.1,c:'#fff0b0',add:1})}
    for(let i=this.ts.length-1;i>=0;i--){const e=this.ts[i];e.t+=dt/e.d;if(e.t>=1){this.g.remove(e.m);this.ts.splice(i,1);e.cb?.();continue}const u=e.t;e.m.position.set(lerp(e.a[0],e.b[0],u),lerp(e.a[1],e.b[1],u)+Math.sin(u*Math.PI)*1.5,lerp(e.a[2],e.b[2],u));e.m.rotation.set(u*7,u*5,0);e.m.scale.setScalar(.9)}
    if(this.pot)this.potUp(dt,t,play);
    if(G.where==='home'&&S.op){const c=this.M.get('chim');if(c&&R()<dt*1.2)f.add(5,158,11.5,98,{vy:.8,vx:.4,l:5,s:.5,e:1.8,c:'#ffffff',a:.45})}
    /* 물에 빠지면 */
    if(play&&L.trip&&!G.sail&&!this.sc){if(m.mode==='swim'||!m.air&&L.h(Math.floor(m.x),Math.floor(m.z))<1){this.sw=(this.sw||0)+dt;if(this.sw>1&&this.ok){this.sw=0;const o=this.ok;m.spawn(o[0],o[1],m.yaw);f.splash(o[0],m.y,o[1],14);m.path=null;G.ui.toast(G.gang.list().length?'첨벙! 애들이 건져 줬어요':'첨벙! 겨우 올라왔어요','ic_paw')}}else{this.sw=0;if(!m.air&&L.h(Math.floor(m.x),Math.floor(m.z))>0&&(this.kt=(this.kt||0)-dt)<0){this.kt=.6;this.ok=[m.x,m.z]}}}
    /* 따라오면서 한마디 */
    if(play&&!this.sc&&(this.ct-=dt)<0){this.ct=17+R()*16;const A=G.sail?CHAT.sea:this.pot?.st==='carry'?CHAT.pot:G.where==='home'?(U.uNight.value>.6?CHAT.night.concat(CHAT.home):CHAT.home):CHAT.alley;G.pals.sayAny(A[Math.floor(R()*A.length)])}}
  /* 들고 가는 솥 자리. 옆 사람 화면에도 보이게 보낸다 */
  big(){const q=this.pot;if(!q||G.where!=='tgook'||q.st!=='carry'&&q.st!=='roll')return 0;const r=q.st==='roll';return[Math.round(q.x*20),Math.round(q.z*20),Math.round(q.y*20),Math.round((r?Math.atan2(q.dx||0,q.dz||1):q.yaw)*100),r?Math.round((q.rl||0)*100):0,r?2:1]}
  follow(q,dt){if(G.where!=='tgook'||q.st!=='seat'&&q.st!=='rem')return;let o=null;for(const e of G.net.P.values())if(e.where===G.where&&e.big){o=e;break}if(o){const b=o.big;q.lr=b.st;if(q.st==='seat'){q.st='rem';G.snd?.play('hello');G.ui.toast(`${o.n} 솥 들었어요. 옆에 붙어요!`,'pal:pot:0',3600)}const k=1-Math.exp(-9*dt);q.x+=(b.x-q.x)*k;q.z+=(b.z-q.z)*k;q.y+=(b.y-q.y)*k;if(b.st===2){q.rl=(q.rl||0)+(b.rl-(q.rl||0))*k;q.dx=Math.sin(b.yaw);q.dz=Math.cos(b.yaw)}else q.yaw=b.yaw}else if(q.st==='rem'){const L=G.L,p=L.spots.pot;q.rl=0;if(this.S.pt||q.lr===2){const e=L.spots.roll.at(-1);Object.assign(q,{x:e[0],z:e[1],y:floorAt(L,...e)+.1,st:'land'})}else Object.assign(q,{x:p[0],z:p[1],y:floorAt(L,p[0],p[1])+.62,st:'seat',yaw:.5})}}
  potUp(dt,t,play){const q=this.pot;this.follow(q,dt);const f=G.fx,L=G.L,up=q.st==='up'||q.st==='cook',bk=up&&(this.pb=(this.pb??3)-dt)<.12;if(this.pb<=0)this.pb=2.5+R()*3;const g=palGeo('pot',up?{b:bk?1:0,t:0}:{s:1});let m=this.M.get('pot');if(!m)m=this.m('pot',g,q.x,q.z,{});m.geometry=g;q.sh=Math.max(0,(q.sh||0)-dt*.9);const s=2.65;let y=q.y,rz=Math.sin(t*38)*.05*q.sh,sq=1;
    if(q.st==='carry'){const c=G.gang.ca,me=G.me;if(!c){q.st='seat';return}const tr=G.gang.mark(uid(),me),g0=G.gang.slot(tr,2.7),dx=g0[0]-q.x,dz=g0[1]-q.z,d=Math.hypot(dx,dz),far=Math.hypot(me.x-q.x,me.z-q.z);q.v=damp(q.v,d>.25&&far>2.3?2.5:0,4,dt);if(q.v>.05&&d>.05){q.x+=dx/d*Math.min(d,q.v*dt);q.z+=dz/d*Math.min(d,q.v*dt);q.yaw+=0}const fl=Math.max(floorAt(L,q.x,q.z),floorAt(L,q.x-.9,q.z-.9)-.3,floorAt(L,q.x+.9,q.z+.9)-.3);y=damp(q.y,fl+.72,7,dt);q.y=y;y+=q.v>.4?Math.abs(Math.sin(t*7))*.07:0;rz=Math.sin(t*3.4)*.05;c.x=q.x;c.z=q.z;c.yaw=d>.3?Math.atan2(dx,dz):c.yaw;if(q.v>.4&&(q.st_=(q.st_||0)-dt)<0){q.st_=.44;G.snd?.at('drum',q.x,q.z,.25,1.5)}
      if(far>7&&(q.cl=(q.cl||0)-dt)<0){q.cl=5;G.pals.sayAny('같이 가! 무겁단 말이야')}if(q.z>27.4&&q.x>17&&q.x<24&&!this.sc)this.play(this.rollS())}
    if(q.st==='home'||q.st==='cook'||q.st==='up'){if(R()<dt*(this.stir||up?5:1.2))f.steam(q.x+(R()-.5)*1.3,q.y+1.85,q.z+(R()-.5)*1.3,.45)}
    if(q.st==='up'||q.st==='cook'){q.ut=(q.ut??9)+dt;const u=q.ut;sq=1+Math.exp(-4*u)*Math.cos(13*u)*.24+Math.sin(t*2.2)*.018}else if(q.st!=='roll')sq=1+Math.sin(t*1.4)*.014;
    m.position.set(q.x,y,q.z);if(q.st==='roll'||q.rl){m.rotation.set(0,Math.atan2(q.dx||0,q.dz||1),0);m.rotateX(q.rl||0)}else m.rotation.set(0,q.yaw,rz);m.scale.set(s/Math.sqrt(sq),s*sq,s/Math.sqrt(sq));
    const d=Math.hypot(G.me.x-q.x,G.me.z-q.z);G.ui.tag('pot',q.x,y+2.75,q.z,'',0,play&&d<16);if(q.st==='seat'&&d<9&&(q.zt=(q.zt??1)-dt)<0){q.zt=7;this.potSay(['쿨… 국물이 끝내줘요…','고기는 넉넉히…','쿠우울…'][q.zi=((q.zi??-1)+1)%3])}if(this.ps){if(this.ps[2]){this.ps[2]=0;G.ui.bubble('pot',this.ps[0],1)}if((this.ps[1]-=dt)<0)this.ps=null}}
  /* 딴 사람이 해 놓은 것 따라잡기 */
  sync(){const S=this.S,w=G.where,L=G.L;if(this.sc)return;const d=w==='tgook'?S.dz:L.spots.doze?G.st.get('trip/'+G.trip.id)?.dz:null;if(d)for(const z of[...this.Z])if(d[z.id]&&z.up==null){this.Z.splice(this.Z.indexOf(z),1);this.rm('z'+z.id);for(const l of z.lf||[])this.rm(l.id);if(this.ho===z){this.ho=null;G.me.lift=0}}
    const q=this.pot;if(w==='tgook'&&q){if(S.pt>=2){this.rm('pot');this.pot=null;G.gang.ca=null}else if(S.pt===1&&q.st==='seat'){const e=L.spots.roll.at(-1);Object.assign(q,{x:e[0],z:e[1],y:floorAt(L,...e)+.1,st:'land'})}}
    if(w==='home'&&S.pt===2&&!S.op&&!q){this.rm('gkb');if(SG)SG.visible=false;this.potHome();G.ui.toast('누가 솥을 들고 왔어요!','pal:pot:0',4200)}}
  lamps(){return this.lt||[]}
}
