// 여기서 다 묶는다. 섬 열기, 매번 돌리기, 저장, 있었던 일 알리기
import T from'./three.js';import{G,on,fire}from'./g.js';import{U}from'./gfx.js';import{View,hourAt}from'./view.js';import{yOf,dayOf}from'./land.js';import{World}from'./world.js';import'./models.js';import'./stuff.js';import'./things.js';import'./props.js';import{ourLand,LANDING}from'./alley.js';import{Tale}from'./tale.js';import{Gang}from'./gang.js';import{Homes}from'./build.js';import{Isle}from'./isle.js';import{Net,packLook,EMO}from'./net.js';import{Me}from'./me.js';import{bind,read,I,typing}from'./input.js';import{Fx,Rain}from'./fx.js';import{my,save,rest,buff}from'./my.js';import{rainAt,NODE,clockFrom}from'./live.js';import*as act from'./act.js';import{clamp,damp,lerp,J,TAU}from'./base.js';
import{Ui,el}from'./ui.js';import'./sheets.js';import{Town,log,uid}from'./town.js';import{Make}from'./make.js';import{Farm}from'./farm.js';import{Fish}from'./fish.js';import{Pals}from'./pals.js';import{Trip}from'./trip.js';import{Guide}from'./guide.js';import{Others,Send}from'./others.js';import{Snd}from'./snd.js';import{IT,CROP,info}from'./data.js';import{floorAt}from'./solid.js';import{drawMap}from'./map.js';import{Gate}from'./gate.js';import{HAT}from'./avatar.js';
export const SEED=7;const R=Math.random,cv=document.getElementById('c');
Object.assign(G,{T,I,act,packLook,story:(i,o)=>G.tale.what(i,o),drawMap,booting:true,beat:0,bar:0,em:[],near:{can:[],well:[],crow:[]}});
const V=G.V=new View(cv,I.touch?1:2);V.onQ=()=>G.W?.dirtyAll();const fit=()=>{V.size();G.ui?.base();if(G.booting)G.gate?.cam()};addEventListener('resize',fit);V.size();
G.net=new Net();
/* ───────── 섬 열기 ───────── */
let un=[],quiet=0;
export function useStore(st){for(const f of un)f();G.st=st;clockFrom(0);un=[st.on('soup/',p=>{const m=/^soup\/([ht])(\d+)$/.exec(p),L=G.L;if(m&&L&&G.W&&(m[1]==='h')===(G.where==='home')&&+m[2]<L.n*L.n)G.W.dirty(+m[2]%L.n,(+m[2]/L.n)|0,false)}),st.on('isle/town',(p,v)=>clockFrom(v?.t0))];G.pals?.bind();G.tale?.bind()}
/* 솥 안 국물 빛깔 */
const HOT=new Set(['chili','firechili','tomato','glasstomato']),PALE=new Set(['rice','clam']),PINK=new Set(['berry','strawberry','duskberry']);
const soup=i=>{const s=G.st.get(act.soupP(i));if(!s)return 0;const q=act.soupS(s),L=q.L.map(e=>e.i);if(!L.length)return 0;const g=L.map(k=>IT[k].g);return L.some(k=>HOT.has(k))?2:L.some(k=>PALE.has(k))?3:L.some(k=>PINK.has(k))?6:g.includes('과일')||L.some(k=>/umpkin/.test(k))?5:g.includes('나물')||g.includes('잎')?4:1};
G.enter=(L,where,col,one)=>{if(G.fish?.s)G.fish.end();if(G.ui&&G.mode!=='hand')G.ui.mode('hand');G.ui?.close(true);if(G.H)for(const b of G.H.list)if(b.mesh){b.mesh.geometry.dispose();b.mesh.material.dispose()}G.isle?.dispose();G.W?.dispose();G.L=L;G.where=where;if(where==='home')G.L0=L;
  const W=G.W=new World(V,L);W.env=act.env;W.soup=soup;const H=G.H=new Homes(W);H.onDoor=(x,z,o)=>{if(o)G.snd?.at('door',x+.5,z+.5,.8)};H.onRoof=b=>{if(!quiet){G.snd?.at('step',b.c[0],b.c[1]);for(let k=0;k<10;k++){const a=k/10*TAU;G.fx.dust(b.c[0]+Math.cos(a)*2,b.top-.4,b.c[1]+Math.sin(a)*2,2)}}};
  G.isle=new Isle(L,col,G.st,one);G.isle.tick(G.now());quiet=1;H.fast=1;H.scan();H.fast=0;quiet=0;kinds.clear();houses(true);
  if(G.pals){for(const r of G.pals.rt.values())if(r.m)G.pals.g.remove(r.m);G.pals.rt.clear();G.pals.nk=null}G.near={can:[],well:[],crow:[]};G.others?.clear();if(where==='home')G.trip?.hide();G.ui?.trip(where!=='home');G.em=[];G.lit=[];G.tale?.enter(where)};
G.useStore=useStore;G.SEED=SEED;
/* ───────── 집이 뭐가 됐나 ───────── */
const kinds=new Map(),KD={국밥집:'솥에 각자 하나씩 넣고 끓여요',목욕탕:'씻고 자면 다음 날 기운이 더 차요',빵집:'화덕에 세 가지까지 넣고 구워요',도자기집:'벽돌이랑 기와를 구워요',공방:'연장이랑 살림을 만들어요',책방:'앉을 데도 하나 놔 봐요',가게:'좌판에 나눠줄 걸 올려놔요',놀이방:'북 치고 춤추고',집:'이제 여기서 자면 돼요'};
let mine=0;on('did',k=>{if(k==='room'||k==='door'||k.startsWith('put:'))mine=performance.now()});
function houses(q){if(G.where!=='home')return;for(const b of G.H.list){if(!b.ok)continue;const k=Math.min(...b.door),w=kinds.get(k);if(w===b.kind)continue;kinds.set(k,b.kind);if(q||!b.kind||G.booting)continue;if(performance.now()-mine>5000)continue;G.ui.banner(J(b.kind,'이','가')+' 됐어요!',KD[b.kind]||'');G.snd?.play('fan');const i=b.door[0],x=i%G.L.n+.5,z=((i/G.L.n)|0)+.5;party(x,G.L.y(x,z)+1.6,z);log('house',J(b.kind,'을','를'))}}
export function party(x,y,z,n=44){for(let i=0;i<n;i++){const e=R()*TAU;G.fx.add(7,x,y,z,{vx:Math.cos(e)*R()*3.2,vz:Math.sin(e)*R()*3.2,vy:3+R()*3,g:5.4,d:.9,l:2.4,s:.07,c:['#ff8a6a','#ffd35f','#7fd6f4','#9be86a','#d8a8ff'][i%5],w:(R()-.5)*18,r:R()*6,y0:y-1.6})}}
/* ───────── 한 번만 만드는 것들 ───────── */
useStore(Object.assign(new(class{constructor(){this.D=new Map();this.kind='';this.can=false}get(){return undefined}on(){return()=>{}}put(){}set(){}del(){}flush(){}})(),{}));
G.fx=new Fx(V.s);G.rain=new Rain(V.s);G.town=new Town();const ui=G.ui=new Ui();ui.root.classList.add('off');
G.enter(ourLand(SEED),'home','land');const me=G.me=new Me();
G.make=new Make();G.farm=new Farm();G.fish=new Fish();G.pals=new Pals();G.gang=new Gang(G.pals);G.tale=new Tale();G.trip=new Trip();G.extra=()=>[...G.trip.extra(),...G.tale.extra()];G.guide=new Guide();G.others=new Others();G.send=new Send();G.snd=new Snd();bind(cv);
/* 겨눈 것 밑에 뜨는 테두리 */
const ring=new T.Mesh(new T.RingGeometry(.86,1,40).rotateX(-Math.PI/2),new T.MeshBasicMaterial({color:'#fff3c8',transparent:true,opacity:.85,depthWrite:false,toneMapped:false}));ring.renderOrder=6;ring.visible=false;V.s.add(ring);
/* ───────── 있었던 일마다 ───────── */
on('bag',(id,n,at)=>{if(n>0&&at)G.fx.fly(info(id).m,at[0],at[1],at[2],()=>[me.x,me.y,me.z],n)});
on('splash',()=>{G.fx.splash(me.x,0,me.z,16);G.snd.play('splash')});on('land',v=>{if(v>4)G.fx.dust(me.x,me.y,me.z,Math.min(9,2+v))});on('foot',k=>{if(k==='wade'||k==='swim')G.fx.splash(me.x,k==='swim'?0:G.L.water(Math.floor(me.x),Math.floor(me.z)),me.z,3)});
on('edge',()=>ui.toast('더 멀리는 상자 타고 가야 해요','ic_boat'));on('noway',()=>ui.toast('거기까지 가는 길이 없어요'));
on('work',o=>{if(o.tool?.startsWith('t_')){me.hold=o.tool;held=7}});on('mode',m=>{if(m!=='hand')me.hold=''});
on('lost',k=>G.tale.lost(k));on('wear',(k,u)=>{const t=IT[k].need,a=Math.floor(u);if(a===Math.floor(t*.5)||a===Math.floor(t*.85))ui.toast(a>t*.7?`${J(IT[k].n,'이','가')} 꿈틀거려요`:`${IT[k].n}에 손때가 제법 탔어요`,k)});
on('wearJ',(i,k,u,left)=>{const t=IT[k].need;ui.toast(left>0?`손때 ${Math.floor(u)}번. 오늘 ${left}번 더 쓸 수 있어요`:`손때 ${Math.floor(u)}번. ${Math.max(1,Math.ceil(t-u))}번 안에 꼭 눈을 떠요`,k)});
on('ate',(id,t)=>{if(t.dish)ui.toast(`${t.n}, 기운 ${t.e}`,t.m)});
/* 탕에서는 수건 양머리, 누우면 모자 벗기 */
const hat=h=>{const k=h==null?my.look:{...my.look,h};me.body.dress(k);G.net.set({k:packLook(k)})};let hs=0;on('sit',o=>{const h=o.kind==='bath'?HAT.indexOf('수건 양머리'):o.kind==='sleep'?0:-1;if(h>=0){hs=1;hat(h)}});on('stand',()=>{if(hs){hs=0;hat(null)}});
let held=0,ONE=new Set(['wave','laugh','clap','bow','cry','cheer','shy','angry','point']);
/* ───────── 말하기 ───────── */
let lone=0;G.chat=t=>{if(!G.net.on&&G.st.kind==='db'&&!lone){lone=1;ui.toast(G.st.can?'연결이 끊겨서 지금은 나한테만 보여요':'지금은 나한테만 보여요. 초대받으면 같이 얘기할 수 있어요','ic_talk',5000)}ui.bubble('me',t);ui.line(my.name||'나',t);G.send.say(t);G.snd.play('pop',.6)};
G.net.ev=(k,o,...a)=>{if(k==='chat'){if(G.booting)return;ui.line(o.n+(o.where!==G.where?' (다른 섬)':''),a[0]);if(o.where===G.where)ui.bubble(o.id,a[0]);G.snd.play('pop',.7,1.2)}else if(k==='act')G.others.act(o,...a);else if(k==='join'){if(!G.booting&&performance.now()-G.t0>4000){ui.line('',`${J(o.n,'이','가')} 왔어요`);G.snd.play('hello')}}else if(k==='leave'){if(!G.booting)ui.line('',`${J(o.n,'이','가')} 갔어요`)}else if(k==='off'&&!G.booting)ui.toast('다른 사람들이랑 연결이 끊겼어요')};
/* ───────── 자기 ───────── */
function sleep(dt){const s=me.sit;if(s?.kind!=='sleep'){if(nz.on){nz.on=0;nz.style.opacity=0}return}if(s.t>1.6&&!nz.on){nz.on=1;nz.style.opacity=.62}if(R()<dt*.9)G.fx.add(0,me.x+.2,me.y+1,me.z,{vy:.45,vx:.18,l:1.8,s:.06,e:.14,c:'#ffffff',a:.8});
  if(s.t>5.4&&!s.ok){s.ok=1;const d=dayOf(G.now()),f=my.rest.food,w=my.rest.bath,F=f&&d-f[0]<=1?f[1]:0,B=w!=null&&d-w<=1,mx=100+F*6+(B?15:0);if(mx>=my.mx||my.rest.at!==d){my.mx=mx}my.rest={at:d};my.gi=my.mx;fire('gi');nz.style.opacity=0;act.count('slept');G.snd.play('step');G.me.emo=null;ui.toast(F&&B?`든든히 먹고 씻고 잤더니 기운이 ${mx}까지 차요`:F?`든든히 먹고 잤더니 기운이 ${mx}까지 차요`:B?`씻고 잤더니 개운해요. 기운이 ${mx}까지 차요`:'푹 잤어요. 국 먹고 씻고 자면 기운이 더 차요','ic_heart',4200);save()}}
const nz=el('div','nz');ui.root.append(nz);
/* ───────── 불, 김, 연기 ───────── */
function emits(){const L=G.L,a=V.at,o=[],h=G.hour??hourAt(G.now());const gl=i=>{const x=i%L.n+.5,z=((i/L.n)|0)+.5;if(Math.hypot(x-a.x,z-a.z)<24)o.push({k:'gl',x,y:L.top(x|0,z|0),z})};if(!L.trip)for(const[i,q]of L.P)if(q.k==='digspot'&&!L.O.has(i)&&!L.F.has(i)&&!L.B.has(i)&&!L.room?.[i]&&L.T[i]!==6)gl(i);for(const[i,q]of L.O){const k=q.k;if(k==='digspot'){gl(i);continue}if(k==='bigpot'){o.push({k:'fire',x:i%L.n+1.5,y:L.top(i%L.n,(i/L.n)|0)-.1,z:((i/L.n)|0)+1.5});if(act.soupS(G.st.get(act.soupP(i))).st==='boil')o.push({k:'boil',x:i%L.n+1.5,y:L.top(i%L.n,(i/L.n)|0)+2.2,z:((i/L.n)|0)+1.5});continue}if(k!=='fire'&&k!=='pot'&&k!=='kiln'&&k!=='tub'&&k!=='stove'&&k!=='oven')continue;const x=i%L.n+.5,z=((i/L.n)|0)+.5;if(Math.hypot(x-a.x,z-a.z)>30)continue;const y=L.top(x|0,z|0),r=L.room?.[i],hid=r&&!(G.H.inB&&G.H.cur?.rooms.some(e=>e.id===r))&&!(G.H.ok_>.5);if(hid)continue;if(k==='fire')o.push({k:'fire',x,y,z});if(k==='pot'){const s=act.soupS(G.st.get(act.soupP(i)));if(s.st!=='open')o.push({k:s.st==='boil'?'boil':'steam',x,y:y+.8,z})}if(k==='kiln'&&(q.q||[]).some(e=>e[2]>G.now()))o.push({k:'kiln',x:x+.5,y:y+1.9,z:z+.5});if(k==='tub')o.push({k:'steam',x:x+.5,y:y+.7,z:z+.5,w:1.2})}
  if((h>5.5&&h<9)||(h>16.5&&h<21.5))for(const s of G.H.smoke)if(Math.hypot(s[0]-a.x,s[2]-a.z)<34&&!(G.H.ok_>.4))o.push({k:'smoke',x:s[0],y:s[1],z:s[2]});G.em=o}
function puff(dt){for(const e of G.em){if(e.k==='fire'){if(R()<dt*22)G.fx.add(0,e.x+(R()-.5)*.34,e.y+.28,e.z+(R()-.5)*.34,{vy:1.0+R()*.7,l:.55+R()*.3,s:.20,e:.03,c:R()<.5?'#ff9a3a':'#ffd35f',add:.75,a:.9});if(R()<dt*2.4)G.fx.add(1,e.x,e.y+.6,e.z,{vx:(R()-.5)*.7,vz:(R()-.5)*.7,vy:1.5,l:1.1,s:.07,c:'#ffcf7a',add:1});if(R()<dt*1.4)G.fx.smoke(e.x,e.y+1,e.z)}
    else if(e.k==='gl'){if(R()<dt*1.5)G.fx.add(1,e.x+(R()-.5)*.8,e.y+.15+R()*.25,e.z+(R()-.5)*.8,{vy:.42,l:1,s:.11,c:'#fff0b0',add:1})}else if(e.k==='boil'){if(R()<dt*9)G.fx.steam(e.x,e.y,e.z,.5)}else if(e.k==='steam'){if(R()<dt*2.4)G.fx.steam(e.x+(R()-.5)*(e.w||.2),e.y,e.z+(R()-.5)*(e.w||.2),.34)}else if(R()<dt*(e.k==='kiln'?4:1.7))G.fx.smoke(e.x,e.y,e.z)}
  // 밤에는 반딧불이, 낮에는 꽃잎과 낙엽
  const a=V.at,L=G.L,n=U.uNight.value;if(n>.6&&R()<dt*3.2){const x=a.x+(R()-.5)*22,z=a.z+(R()-.5)*22,X=Math.floor(x),Z=Math.floor(z);if(L.in(X,Z)&&L.h(X,Z)>0)G.fx.add(0,x,L.top(X,Z)+.5+R()*1.2,z,{vx:(R()-.5)*.6,vz:(R()-.5)*.6,vy:(R()-.4)*.3,l:3.4,s:.075,c:'#e8ff9a',add:1,in:.3})}
  if(n<.7&&R()<dt*8){const X=Math.floor(a.x+(R()-.5)*26),Z=Math.floor(a.z+(R()-.5)*26),o=L.in(X,Z)&&L.O.get(L.i(X,Z)),c={cherry:'#ffc4d4',peach:'#ffc4d4',maple:'#f08a3a',redtree:'#ee7a3a'}[o?.k];if(c)G.fx.add(4,X+.5+(R()-.5)*1.6,L.top(X,Z)+2.6,Z+.5+(R()-.5)*1.6,{vx:.5,vz:-.2,vy:-.25,g:.18,l:5.5,s:.07,c,w:(R()-.5)*4,y0:L.top(X,Z)})}}
/* ───────── 등불 ───────── 창문은 안에 불이 있거나 사람이 있을 때만 환하다 */
function lamps(){const H=G.H,n=U.uNight.value,A=[],who=new Set(),O=(x,z)=>{const b=H.at(x,z);if(b)who.add(b.id)};O(me.x,me.z);for(const p of G.net.P.values())if(p.where===G.where)O(p.x,p.z);const inn=H.inB&&H.k>.4?H.cur:null,rm=inn?new Set(inn.rooms.map(r=>r.id)):null,L=G.L;
  for(const c of G.W.vis)for(const l of c.lit){if(l[4]==='win'){const b=H.list.find(q=>q.id===l[5]);if(b&&b.id!==H.inB&&(b.lamp||who.has(b.id)))A.push([l[0],l[1],l[2],l[3]*n]);continue}if(l[5]){if(!(rm?.has(l[5]))&&!(H.ok_>.5))continue;A.push([l[0],l[1],l[2],l[3]*(.42+n*.5)]);continue}A.push([l[0],l[1],l[2],l[3]*(l[4]==='fire'?.12+n*.9:n)])}for(const p of G.pals.lamp)A.push(p);for(const p of G.tale.lamps())A.push(p);G.lit=A}
function town(){if(G.H&&G.where==='home')G.town.rm=G.H.list.filter(b=>b.ok&&b.kind).length}
export const reset=()=>kinds.clear();
/* ───────── 누르기 ───────── */
function tap([x,y]){if(ui.sheet||G.tale.sc&&!G.sail)return;if(G.sail){G.sail.tap=x;G.sail.tt=.55;return}if(G.fish.s){G.fish.press();return}if(me.sit){me.stand();return}if(me.lock)return;if(me.job)me.cancel();if(me.job)return;const q=act.tapAt(x,y,T);if(q?.t){act.goDo(q.t);mark=null}else if(q?.g){if(me.go(q.g.x,q.g.z,.3))G.fx.add(3,q.g.x,q.g.y+.05,q.g.z,{l:.5,s:.12,e:.42,c:'#fff6d8',a:.9,flat:1})}}
let mark=null;
/* 구경 온 사람은 앉고 씻고 이야기하는 것만 */
const LOOK=new Set(['sit','sleep','bath','pal','boat','note','sign','board','look','drum','well']),begin0=act.begin;
G.may=t=>G.st.can||LOOK.has(t.k)||(ui.toast('구경 온 섬이라 못 건드려요. 초대받으면 같이 할 수 있어요'),false);
/* ───────── 매번 ───────── */
let t1=0,t2=0,t3=0,st=0,jt=0;
export function step(dt,raw=dt){U.uT.value+=dt;const now=G.now(),W=G.W,L=G.L;read();V.zoomTo=clamp(V.zoomTo+I.zoom);V.yawTo+=I.turn;I.zoom=I.turn=0;G.net.move(dt);
  const play=!G.booting;if(play){if(I.tap){const q=I.tap;I.tap=null;tap(q)}if((I.mx||I.my)&&ui.sheet&&!typing())ui.close();if(me.emo&&ONE.has(me.emo)&&me.et>2.6)me.emo=null}else I.tap=null;
  me.update(dt,play?I:{mx:0,my:0});if(held>0&&(held-=dt)<=0)me.hold='';
  let aim=null;if(play&&!me.lock&&!G.sail){aim=me.sit?(me.sit.t>.5?{x:me.x,z:me.z,y:me.y,top:me.sit.kind==='sleep'?1.2:2.1,label:'일어나기',icon:'ic_paw',k:'stand',fix:1,stay:1,run:()=>me.stand()}:null):G.fish.label()||act.scan();if(me.job)jt=.9;else if(jt>0)jt-=dt;if(I.act){I.act=0;if(!ui.sheet){if(aim){/* 줍다가 연달아 누른 걸로 눕거나 앉지는 않게 */if(jt>0&&act.REST.has(aim.k))jt=0;else act.begin(aim)}else if(me.sit&&!G.sail)me.stand()}}}else I.act=0;G.aim=aim;
  if(play)G.tale.update(dt);else G.tale.update(dt);G.isle.tick(now);if(G.isle.deep){G.isle.deep=0;W.deep()}const who=[[me.x,me.z]];for(const p of G.net.P.values())if(p.where===G.where)who.push([p.x,p.z]);for(const r of G.pals.rt.values())if(r.mv)who.push([r.x,r.z]);G.H.update(dt,play?me.x:-9,play?me.z:-9,V.yaw,who);
  const wet=G.wet??rainAt(now),f=G.focus,pt=V.w<V.h;let lift=G.mode!=='hand'?-V.span()*(pt?.13:.06):ui.sheet?.k==='look'&&pt?-1.25:0;if(!play)lift=G.gate?.lift??0;V.lift=damp(V.lift,lift,7,dt);if(f)V.cam(dt,f[0],f[1]-.7,f[2],{k:5});else V.cam(dt,me.x,me.y,me.z);V.light(G.hour??hourAt(now),wet);U.uSee.value.set(me.x,me.y+.8,me.z,!play||f?0:me.job?.act==='chop'?.55:1);
  W.aging(dt);W.update(2);W.tidy();if(play){G.farm.update(dt);G.make.update(dt);G.fish.update(dt);G.guide.update(dt);sleep(dt);G.send.update(dt)}G.gang.update(dt);G.pals.update(dt);G.gang.apart(dt);G.trip.update(dt);G.others.update(dt);
  if((t1+=dt)>.25){t1=0;lamps()}if((t2+=dt)>1){t2=0;emits();if(play){houses();town();if(my.tl.shovel&&!my.seen.xm&&G.tale.open&&G.where==='home'&&!ui.sheet&&!me.job&&!me.lock&&G.st.can){my.seen.xm=1;ui.toast('삽이 있으니까 지도에 X 표시가 보여요. 아침마다 자리가 바뀌어요','digspot',5200)}}}V.lamps(G.lit);puff(dt);G.fx.update(dt);G.rain.update(wet,V.at);
  if(buff()==='상큼')rest(dt*.35);
  if(play){ui.prompt(aim);ui.tick(dt)}ui.tag('me',me.x,me.y+(me.sit?.kind==='sleep'?1:me.sit?1.75:2.05),me.z,'',0,play);ui.heads(dt);
  if(aim&&!aim.idle&&!me.sit&&aim.k!=='fish'&&G.mode==='hand'){const r=Math.max(.40,Math.max(aim.w||0,aim.h||0)/2+.22)*(1+Math.sin(U.uT.value*5)*.05);ring.visible=true;ring.position.set(aim.x,(aim.k==='boat'?.1:Math.max(.03,floorAt(L,aim.x,aim.z)))+.05,aim.z);ring.scale.set(r,1,r);ring.material.color.set(aim.no?'#ff9a7c':'#fff3c8')}else ring.visible=false;
  G.snd.tick(dt);if(G.snd.cur){G.beat=G.snd.beat||0;G.bar=((G.snd.pos||0)/G.snd.cur.c.div%1+1)%1}else{G.beat=(U.uT.value*1.6)%1;G.bar=(U.uT.value*.4)%1}
  V.pace(raw);V.draw()}
let last=performance.now();function frame(t){requestAnimationFrame(frame);if(G.stopped)return;const raw=Math.max(.001,(t-last)/1000);last=t;try{step(Math.min(.05,raw),raw)}catch(e){if(!G.bad){G.bad=1;console.error(e)}}}
/* ───────── 소리 ───────── */
const wakeA=()=>G.snd.start();for(const k of['pointerdown','keydown','touchend'])addEventListener(k,wakeA,{passive:true});document.addEventListener('visibilitychange',()=>{G.snd.hide(document.hidden);if(document.hidden)G.gate?.keep(true)});
/* 간판 글씨체가 늦게 오면 다시 쓴다 */
document.fonts?.load?.("36px 'Jua'",'국밥집').then(()=>{const H=G.H;if(H){for(const e of H.sig.values()){H.g.remove(e);e.userData.t.dispose()}H.sig.clear();H.touch()}}).catch(()=>{});
G.party=party;Object.assign(window,{G,V,U,my:()=>my,act,I,step,home:ourLand,party});
me.spawn(LANDING[0],LANDING[1],Math.PI/4);V.cam(.016,me.x,me.y,me.z,{snap:1});G.W.settle();G.gate=new Gate();requestAnimationFrame(frame);window.READY=1;
/* 첫 장면이 그려지면 기다리는 화면을 걷는다 */
const unveil=()=>{if(G.gate.hold&&performance.now()<15e3)return void setTimeout(unveil,100);const b=document.getElementById('boot');if(b){b.style.opacity=0;setTimeout(()=>b.remove(),380)}};requestAnimationFrame(()=>requestAnimationFrame(unveil));
