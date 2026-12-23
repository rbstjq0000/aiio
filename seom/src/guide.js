// 처음 온 사람 길잡이. 말로 떠드는 대신 할 것 하나만 띄우고, 거기를 콕 짚어준다
import{G,fire,on}from'./g.js';import{my,cnt,give,tool,addTool,save}from'./my.js';import{el,bt,ic}from'./ui.js';import{IT,TOWN,info}from'./data.js';import{NODE,PICKN,ready}from'./live.js';import{floorAt,route}from'./solid.js';import{SW}from'./act.js';import{I}from'./input.js';import{J}from'./base.js';
const c=k=>my.cnt[k]||0,mn=Math.min;
/* 가장 가까운 것 찾기. 걸어서 갈 수 있는 것만 짚어준다 */
const RT=new Map();let rl=null;
const canGo=(i,x,z)=>{const L=G.L,m=G.me,now=performance.now();if(rl!==L){rl=L;RT.clear()}const e=RT.get(i);if(e&&now-e[0]<(e[1]?9e3:2e4))return e[1];const p=route(L,m.x,m.z,x,z,1.3,G.now()),ok=!!(p&&p.ok!==false);if(RT.size>400)RT.clear();RT.set(i,[now,ok]);return ok};
const nearest=(f,r=26)=>{const L=G.L,m=G.me,C=[];const see=(i,o)=>{const x=i%L.n+.5+(o.dx||0),z=((i/L.n)|0)+.5+(o.dz||0),d=Math.hypot(x-m.x,z-m.z);if(d<r&&f(o,i))C.push([d,x,z,i])};for(const[i,o]of L.P)see(i,o);for(const[i,o]of L.O)see(i,o);if(!C.length)return null;C.sort((a,b)=>a[0]-b[0]);let k=0;for(const c of C){if(canGo(c[3],c[1],c[2]))return[c[1],floorAt(L,c[1],c[2]),c[2]];if(++k>5)break}const c=C[0];return[c[1],floorAt(L,c[1],c[2]),c[2]]};
const food=()=>Object.keys(my.bag).some(k=>my.bag[k]>0&&info(k).e&&!info(k).dish);
const lift=(p,h)=>p&&[p[0],p[1]+h,p[2]],pick=(...k)=>nearest(o=>k.includes(PICKN[o.k]?.[0])),home=f=>()=>G.where==='home'?f():null;
const S=[
{k:'pick',i:'twig',t:()=>`나뭇가지 ${mn(3,cnt('twig'))}/3 · 돌 ${mn(2,cnt('stone'))}/2`,d:()=>I.touch?'바닥에 떨어진 걸 톡 누르면 주워요':'바닥에 떨어진 걸 누르거나 가까이 가서 E',ok:()=>tool('axe')||c('tree')||(cnt('twig')>=3&&cnt('stone')>=2),at:()=>lift(cnt('twig')<3?pick('twig'):pick('stone'),.5)},
{k:'axe',i:'axe',t:()=>'도끼 만들기',d:()=>'오른쪽 위 망치 단추',ok:()=>tool('axe')||c('craft:axe')||c('tree'),hi:'craft',craft:'axe'},
{k:'tree',i:'wood',t:()=>`나무 베기 ${mn(3,c('tree'))}/3`,d:()=>'꾹 누르고 있으면 옆 나무도 이어서 베요',ok:()=>c('tree')>=3,at:()=>lift(nearest(o=>NODE[o.k]?.kind==='tree'&&ready(o,G.now())&&!o.b),2.9)},
{k:'note',i:'signpost',t:()=>'텐트 옆 쪽지 읽기',d:()=>'누가 뭘 두고 간 것 같아요',ok:()=>my.seen.note,at:home(()=>{const n=G.L.spots.note;return[n[0]+.5,floorAt(G.L,...n)+1.3,n[1]+.5]})},
{k:'hoe',i:'hoe',t:()=>'호미 만들기',d:()=>'나뭇가지 세 개랑 돌 하나면 돼요',ok:()=>tool('hoe')||c('craft:hoe')||c('till'),hi:'craft',craft:'hoe',at:()=>cnt('twig')<3?lift(pick('twig'),.5):cnt('stone')<1?lift(pick('stone'),.5):null},
{k:'sow',i:'ic_farm',t:()=>`씨앗 심기 ${mn(4,c('sow'))}/4`,d:()=>G.mode==='farm'?'풀밭을 쓱 문질러 봐요':'아래 가운데 밭 단추를 눌러요',ok:()=>c('sow')>=4||c('reap'),md:'farm'},
{k:'water',i:'can',t:()=>'심은 데 물 주기',d:()=>'물뿌리개를 오래 쓰면 무슨 일이 생긴대요',ok:()=>c('woke')||c('water')>=8,at:home(()=>lift(nearest(o=>o.k==='crop'),.8))},
{k:'room',i:'ic_house',t:()=>c('tree')&&cnt('wood')<13&&!c('room')?`통나무 모으기 ${mn(13,cnt('wood'))}/13`:'방 하나 짓기',d:()=>cnt('wood')<13?'나무 한 그루에 서너 개씩 나와요':G.mode==='build'?'땅을 네모로 끌어 봐요. 가로세로 네 칸이면 충분해요':'아래 짓기 단추를 눌러요',ok:()=>c('room'),md:()=>cnt('wood')>=13?'build':null,at:()=>cnt('wood')<13&&G.mode==='hand'?lift(nearest(o=>NODE[o.k]?.kind==='tree'&&ready(o,G.now())&&!o.b),2.9):null},
{k:'wreck',i:'ic_boat',t:()=>'부서진 배 뒤져보기',d:()=>'나루 끝에 떠내려와 있어요',ok:()=>my.seen.wreck,at:home(()=>{const b=G.L.spots.boat;return[b[0],1.5,b[1]]})},
{k:'pot',i:'pot',t:()=>'방 안에 솥 걸기',d:()=>'솥 하나 걸면 국밥집이 돼요. 짓기에서 살림을 눌러요',ok:()=>c('put:pot')||c('cook'),md:'build'},
{k:'soup',i:'i_bowl',t:()=>c('cook')?'국 떠먹기':'국 끓이기',d:()=>c('cook')?'다 끓으면 솥을 다시 눌러요':food()?'버섯, 산나물, 무. 아무거나 넣어도 돼요':'넣을 게 없네요. 버섯이나 산나물부터 주워요',ok:()=>c('bowl'),at:home(()=>G.mode!=='hand'?null:c('cook')||food()?lift(nearest(o=>o.k==='pot',60),1.2):lift(pick('mush','herb','berry')||nearest(o=>['mush','herb'].includes(PICKN[o.k]?.[0]),70),.5))},
{k:'boat',i:'plank',t:()=>`배 고치기 · 판자 ${mn(6,G.town.sum('plank',0))}/6 · 밧줄 ${mn(2,G.town.sum('rope',0))}/2`,d:()=>'만들기에서 만들어서 마을 알림판에 보태요. 밧줄은 풀을 뜯어서',ok:()=>G.town.lv>=1,at:home(()=>cnt('plank')>=6&&cnt('rope')>=2||G.town.ok()?lift(nearest(o=>o.k==='board',60),1.7):null)},
{k:'shovel',i:'shovel',t:()=>'삽 만들기',d:()=>'삽이 있으면 지도에 X 표시가 보여요',ok:()=>tool('shovel')||c('craft:shovel')||c('dig'),craft:'shovel',hi:'craft'},
{k:'trip',i:'ic_boat',t:()=>'배 타고 바깥 섬 가기',d:()=>'세 시간마다 다른 섬이 떠올라요',ok:()=>c('trip'),at:home(()=>{const b=G.L.spots.boat;return[b[0],2.2,b[1]]})},
{k:'dig',i:'digspot',t:()=>`X 표시 파보기 ${mn(2,c('dig'))}/2`,d:()=>'고물이 나오면 꼭 챙겨 와요',ok:()=>c('dig')>=2,at:()=>G.where==='home'?null:lift(nearest(o=>o.k==='digspot',70),.8)},
{k:'junk',i:'p_radio',t:()=>'고물 놓고 써보기',d:()=>'우리 섬에 놓고 자꾸 쓰면 눈을 떠요',ok:()=>c('junk')>=1||c('woke')>=2,md:()=>G.where==='home'&&Object.keys(my.bag).some(k=>IT[k]?.k==='고물')?'build':null}];
export class Guide{
  constructor(){this.t=0;this.at=null;this.k='';on('did',()=>this.t=0);on('bag',()=>this.t=Math.min(this.t,.05))}
  get s(){return S[my.step]}
  craft(){const s=this.s;return s?.craft}
  update(dt){const root=G.ui;if((this.t-=dt)<=0){this.t=.35;let up=0;while(my.step<S.length&&S[my.step].ok()){my.step++;up=1}if(up){save();if(this.k)G.snd?.play('step')}this.draw()}G.ui.arrow(this.at&&!root.sheet&&!G.pals?.wk?this.at:null)}
  draw(){const s=this.s,U=G.ui,E=U.gd;if(!G.st.can){this.at=null;if(this.k!=='v'){this.k='v';E.replaceChildren(bt([ic('ic_paw'),el('div','',el('h3','','놀러 온 섬'),el('p','','섬 주인이 초대해 주면 같이 지을 수 있어요'))],()=>U.open('more'),'gdc'))}return}if(!s){this.at=null;for(const b in U.rb)U.rb[b].classList.remove('hi');for(const m in U.mb)U.mb[m].classList.remove('hi');const T=G.town,t=T.now;if(G.where!=='home'||!t.need){if(this.k!=='x'){this.k='x';E.replaceChildren()}return}const L=Object.keys(t.need).filter(k=>T.left(k)),tx=L.length?L.slice(0,2).map(k=>`${info(k).n} ${T.sum(k)}/${t.need[k]}`).join(' · '):T.ok()?'다 모았어요. 알림판으로':t.room&&T.rooms<t.room?`쓸모 있는 방 ${T.rooms}/${t.room}`:`눈 뜬 물건 ${T.pals}/${t.pal}`,key='t'+tx;if(this.k!==key){this.k=key;E.replaceChildren(bt([ic('board'),el('div','',el('h3','',t.g),el('p','',tx))],()=>U.open('town'),'gdc'))}return}
    const t=s.t(),d=s.d(),key=s.k+t+d;if(this.k!==key){const nw=!this.k||this.k.slice(0,3)!==key.slice(0,3);this.k=key;const b=bt([ic(s.i),el('div','',el('h3','',t),el('p','',d))],()=>{if(s.hi)U.open(s.hi);else if(s.md){const m=typeof s.md==='function'?s.md():s.md;if(m&&G.mode!==m)U.mode(m)}},'gdc'+(nw?' new':''));E.replaceChildren(b)}
    const md=typeof s.md==='function'?s.md():s.md,hi=s.hi&&(!s.craft||can1(s.craft));for(const b in U.rb)U.rb[b].classList.toggle('hi',!!hi&&b===s.hi&&!U.sheet);for(const m in U.mb)U.mb[m].classList.toggle('hi',m===md&&G.mode!==m);let at=null;try{at=s.at?.()}catch(e){}if(s.hi&&hi)at=null;this.at=at}
}
import{RC}from'./data.js';import{can}from'./my.js';const can1=id=>{const r=RC.find(e=>e.id===id);return r&&can(r.need)};
/* 이 섬에만 있는 것: 쪽지, 부서진 배 */
export const story=(i,o)=>{if(o.k!=='notep'||!o.first)return null;const L=G.L,x=i%L.n+.5,z=((i/L.n)|0)+.5;return{i,x,z,reach:1.2,k:'note',label:'쪽지 읽기',icon:'signpost',run:()=>{const f=!my.seen.note;G.ui.open('ask2',{t:'텐트 옆 쪽지',i:'signpost',big:'이 섬 좋더라. 물뿌리개 하나 두고 갈게. 오래 쓰던 거라 곧 눈 뜰 거야.',d:'누가 쓴 건지는 안 적혀 있어요',b:f?'챙기기':'닫기',f:()=>{if(!f)return;my.seen.note=1;const y=L.y(x,z)+.5;if(!tool('can')){addTool('can');my.tl.can.u=58;G.ui.got('can',1);G.fx.fly('i_can',x,y,z,()=>[G.me.x,G.me.y,G.me.z])}give('s_radish',6,[x,y,z]);give('s_onion',3,[x,y,z]);G.snd?.play('fan');save()}})}}};
story.boat=()=>{if(my.seen.wreck)return false;const b=G.L.spots.boat;G.me.work({...SW.hand,n:2,dur:.6,x:b[0],z:b[1],hit:()=>{G.snd?.play('rustle');G.fx.dust(b[0],.6,b[1],5)},done:()=>{my.seen.wreck=1;const at=[b[0],.8,b[1]];give('pot',1,at);give('rope',1,at);give('s_potato',4,at);G.fx.spark(...at,18);G.snd?.play('fan');G.ui.toast('배 밑에 솥이 있었어요. 방 안에 걸어 봐요','pot',4600);save();if(G.town.lv>=1)setTimeout(()=>{if(!G.ui.sheet)G.ui.open('boat')},1300)}});return true};
