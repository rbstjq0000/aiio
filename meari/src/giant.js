// 잠든 거인 열. 여덟 돌 둘레에서 함께 연주하면 깨어난다
import{REG,RI,height}from'./island.js';import*as P from'./places.js';import{BAR,FORM}from'./song.js';import{now,dayNo}from'./clock.js';import{clamp,damp,TAU,lerp}from'./base.js';
export const GN=REG.map(r=>P.NAME[r.id]);
/* 처음 깨우면 얻는 힘 */
export const GIFT=[['종소리 여행','지도에서 깨운 거인을 고르면 종소리를 타고 바로 갑니다'],['숨 뛰기','공중에서 한 번 더 뜁니다'],['물결 헤엄','헤엄이 빨라지고 지치지 않습니다'],['얼음 손','오를 때 힘이 절반만 듭니다'],['큰 심장','힘이 크게 늘어납니다'],['물 위 달리기','달리는 동안 물 위를 밟습니다'],['긴 바람','우산이 더 빠르고 더 멀리 납니다'],['모래 썰매','썰매가 더 빠르고 평지에서도 미끄러집니다'],['별 눈','멀리 숨은 음이 빛기둥으로 보입니다'],['소라 부름','온 섬에 들리게 부릅니다. 부름을 들은 사람은 내 곁으로 올 수 있습니다']];
export class Giants{constructor(sv){this.sv=sv;this.S=REG.map((r,i)=>{const[x,z,R]=P.SEAT[r.id];return{i,id:r.id,x,z,R,y:height(x,z),p:0,awake:0,peer:0}});this.cur=null}
  at(x,z,y,m=2.5){for(const s of this.S)if(Math.hypot(x-s.x,z-s.z)<s.R+m&&Math.abs(y-s.y)<14)return s;return null}
  isUp(i){return now()<this.S[i].awake}
  /* team: [{ins,q,real}] 돌 둘레에서 연주하는 모두 */
  update(dt,s,team,stir){for(const g of this.S)if(g!==s&&g.p>0&&!this.isUp(g.i))g.p=Math.max(0,g.p-dt*1.2);if(!s)return;this.cur=s;if(this.isUp(s.i))return;const kinds=new Set(team.map(t=>t.ins)),real=team.filter(t=>t.real).length;if(!real){s.p=Math.max(0,s.p-dt*1.5);s.kinds=kinds.size;return}let v=0;for(const t of team)v+=(t.real?1:.42)*(.35+.65*t.q);v*=.55+.16*kinds.size;if(stir)v*=1.6;s.v=v;s.kinds=kinds.size;s.real=real;s.p=Math.min(100,s.p+v*dt*.86);if(s.p>=100)this.wake(s,real)}
  wake(s,real,from){s.p=0;s.awake=(Math.floor(now()/BAR)+FORM)*BAR;s.t0=now();this.ev('wake',s,real,from);this.act(s)}
  ev(){}
  /* 거인의 몸짓 */
  act(s){const f={port(){P.BELL.v+=4.2},mirror(){P.GONG.v+=3.4},star(){P.ORB.k=9}}[s.id];f?.()}
  tick(dt,beat,bar){for(const s of this.S){const up=this.isUp(s.i);if(s.id==='star')P.ORB.k=damp(P.ORB.k,up?6:1,.6,dt);if(up&&bar!==s.lb){s.lb=bar;if(s.id==='port'&&bar%2===0){P.BELL.v+=2.6;this.ev('toll',s)}if(s.id==='mirror'&&bar%4===0){P.GONG.v+=2.4;this.ev('toll',s)}}}}}
