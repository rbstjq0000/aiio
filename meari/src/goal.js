// 오래 할 거리: 메달, 악기 솜씨, 오늘의 할 일, 칭호, 울림
import{REG}from'./island.js';import{FISH,PLANT,STONE,BUG,DISH,SP,lvOf}from'./data.js';import{today}from'./clock.js';import{rng}from'./base.js';
export const MEDAL=['','동','은','금','무지개'],MC=['#c9d6da','#d08a5a','#b9c8d6','#ffc43a','#c86ff0'];
/* 어려움 0 느긋 1 보통 2 신나게. 어려울수록 높은 메달까지 딸 수 있다 */
export const LV=['느긋하게','보통','신나게'];export const medalOf=(rate,lv)=>{const m=rate>=.965?4:rate>=.88?3:rate>=.74?2:rate>=.5?1:0;return Math.min(m,[2,3,4][lv])};
/* 악기 솜씨 1~50. 연주할수록 는다 */
export const insLv=x=>Math.min(50,Math.floor(Math.pow(Math.max(0,x)/55,1/1.86))+1);export const insXp=l=>Math.ceil(55*Math.pow(l-1,1.86));
/* 날마다 셋. 모두에게 같은 일이 나온다 */
const TASK=[['form','노래 한 바퀴를 끝까지 연주하기',2,'번'],['regs','서로 다른 지역에서 연주하기',3,'곳'],['fish','물고기 낚기',6,'마리'],['plant','풀과 열매 모으기',18,'개'],['bug','소리벌레 잡기',5,'마리'],['stone','돌 두드리기',5,'번'],['glide','우산으로 날기',1500,'미터'],['sled','잎 썰매 타기',900,'미터'],['note','잃어버린 음 찾기',3,'개'],['hush','고요 걷어 내기',2,'번'],['giant','거인 깨우기',1,'번'],['cook','솥에 끓여 먹기',2,'번'],['echo','메아리 남기기',1,'번'],['hear','메아리 듣기',5,'번'],['beat','박자에 맞춰 뛰기',40,'번'],['with','다른 사람과 함께 연주하기',90,'초'],['hand','손잡고 다니기',300,'미터']];
export const tasks=(d=today())=>{const r=rng(d*71+5),A=TASK.slice(0,15),o=[];for(let i=0;i<2;i++)o.push(A.splice(Math.floor(r()*A.length),1)[0]);o.push(TASK[15+(d&1)]);return o};
/* 칭호: 이름, 조건, 설명 */
export const TITLE=[['섬에 온 사람',()=>1,'누구나'],['종소리 듣는 이',s=>s.gn[0]>0,'저녁종 깨우기'],['지붕 산책가',s=>cnt(s,0)>=20,'노을나루 음 20개'],['김 속의 나그네',s=>cnt(s,1)>=20,'하얀숨 음 20개'],['물결 없는 이',s=>cnt(s,2)>=20,'감은눈 음 20개'],['등줄기 타는 이',s=>cnt(s,3)>=20,'흰등마루 음 20개'],['두근거리는 이',s=>cnt(s,4)>=20,'두근숲 음 20개'],['두 하늘 사이',s=>cnt(s,5)>=20,'거울배미 음 20개'],['바람에 실린 이',s=>cnt(s,6)>=20,'바람나래 음 20개'],['모래의 귀',s=>cnt(s,7)>=20,'노래모래 음 20개'],['별 줍는 이',s=>cnt(s,8)>=20,'별꼬리 음 20개'],['물빛 여행자',s=>cnt(s,9)>=20,'산호꼬리 음 20개'],['고래의 귀',s=>tot(s)>=300,'음 300개 모두'],['낚시 솜씨꾼',s=>lvOf(s.sk.fish)>=20,'낚시 20단계'],['강태공',s=>kinds(s,FISH)>=54,'물고기 54가지'],['풀 박사',s=>kinds(s,PLANT)>=50,'풀과 열매 50가지'],['벌레의 벗',s=>kinds(s,BUG)>=40,'소리벌레 40가지'],['손맛',s=>kinds(s,DISH)>=20,'음식 20가지'],['길 위의 악사',s=>s.med.filter(Boolean).length>=20,'메달 20개'],['금빛 악사',s=>s.med.filter(m=>m>2).length>=30,'금메달 30개'],['무지개 악사',s=>s.med.filter(m=>m>3).length>=80,'무지개 메달 80개'],['고요를 걷는 이',s=>(s.st.hush||0)>=50,'고요 50번 걷기'],['거인의 친구',s=>s.gi.every(v=>v>=5),'거인 열과 마음 다섯'],['손잡이',s=>(s.st.hand||0)>=5000,'손잡고 5,000미터'],['퍼지는 목소리',s=>(s.st.hop||0)>=30,'메아리가 30명을 거치기'],['날개 달린 이',s=>(s.st.glide||0)>=100000,'우산으로 100킬로미터'],['한 달 섬사람',s=>(s.st.days||0)>=30,'30일 찾아오기'],['섬의 노래',s=>s.ins.every(x=>insLv(x)>=30),'악기 여덟 가지 30단계']];
export const cnt=(s,r)=>{let n=0;for(let i=0;i<30;i++){const q=r*30+i;n+=(s.sh[q>>3]>>(q&7))&1}return n},tot=s=>{let n=0;for(let r=0;r<10;r++)n+=cnt(s,r);return n},kinds=(s,L)=>L.reduce((a,o)=>a+(s.got[o.id]?1:0),0);
export const titles=s=>TITLE.map((t,i)=>t[1](s)?i:-1).filter(i=>i>=0);
/* 울림: 해 온 일을 모두 더한 수. 이름 옆에 보인다 */
export const power=s=>{const v=tot(s)*3+s.med.reduce((a,m)=>a+m*m*2,0)+kinds(s,FISH)*3+kinds(s,PLANT)*2+kinds(s,STONE)*3+kinds(s,BUG)*3+kinds(s,DISH)*3+s.ins.reduce((a,x)=>a+insLv(x)*2,0)+s.gi.reduce((a,x)=>a+x*6,0)+Object.values(s.sk).reduce((a,x)=>a+lvOf(x),0)+(s.st.hush||0);return 1+Math.floor(Math.pow(Math.max(0,v-21)/3.2,.74))};
export class Goal{constructor(sv){this.sv=sv;this.roll()}
  ev(){}
  roll(){const d=this.sv.dt||(this.sv.dt={});if(d.d!==today()){this.sv.dt={d:today(),c:{},ok:[0,0,0],reg:[]};this.sv.st.days=(this.sv.st.days||0)+1}}
  add(k,n=1){this.roll();const D=this.sv.dt,T=tasks();T.forEach((t,i)=>{if(t[0]!==k||D.ok[i])return;D.c[k]=(D.c[k]||0)+n;if(D.c[k]>=t[2]){D.ok[i]=1;this.sv.blank=(this.sv.blank||0)+1;this.ev('task',t,i);if(D.ok.every(Boolean)){this.sv.blank+=2;this.ev('all')}}})}
  regs(r){this.roll();const D=this.sv.dt;if(!D.reg.includes(r)){D.reg.push(r);this.add('regs')}}
  check(){const t=titles(this.sv),o=this.sv.tt||[0];const nw=t.filter(i=>!o.includes(i));if(nw.length){this.sv.tt=t;for(const i of nw)this.ev('title',i)}}}
