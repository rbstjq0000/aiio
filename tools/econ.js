// 노을나루 마을 전체 물가 실험: node tools/econ.js
// sim.js로 돌린 네 부류의 살림을 섞어, 사람이 계속 들고나는 마을에서 한 사람당 돈이 얼마나 쌓이는지 봅니다.
// 귀한 물건(사람끼리만 사고파는 것)의 값은 한 사람당 도는 돈에 비례한다고 단순하게 가정했습니다.
// 매크로는 하루 20시간 돌고 번 돈을 하나도 안 쓴다고 본, 가장 나쁜 경우입니다. 떠나는 비율과 계정 비율은 가정입니다.
const {run}=require('./sim.js');const N=n=>Math.round(n).toLocaleString(),DAYS=365,LEAVE=.02; // 하루 2%가 떠나고 그만큼 새로 온다
const TY=[['가볍게',15,5,.55],['보통',45,7,.35],['열심히',180,7,.10]];
const C={};
function world(wallet,macro,giver){
 const mk=(m,k,town)=>C[[m,k,town,wallet]]??=run(m,k,DAYS,[],{wallet,town}).flow;
 const F=TY.map(([,m,k])=>[mk(m,k,true),mk(m,k,false)]),M=mk(1200,7,false);
 const coin=(f,a)=>Math.max(0,f[Math.min(DAYS,a)-1][2]);let ma=0;const mac=M.map(f=>ma+=f[0]);
 const out=[];for(const t of[7,30,90,180,365]){let w=0,m=0,c=0;
  for(let a=1;a<=t;a++){const p=a==t?Math.pow(1-LEAVE,t-1):LEAVE*Math.pow(1-LEAVE,a-1);w+=p;TY.forEach(([,,,s],i)=>{m+=p*s*(giver*coin(F[i][0],a)+(1-giver)*coin(F[i][1],a))})}
  m/=w;c=macro*mac[t-1]/(1-macro);out.push([t,m+c])}
 const inc=F[1][0].slice(0,14).reduce((a,b)=>a+b[0],0)/14;return{out,inc}}
if(require.main===module){const T=[];for(const[macro,giver]of[[0,1],[0,.3],[.03,.3]])for(const w of[false,true]){const{out,inc}=world(w,macro,giver),b=out[1][1];
 T.push({'주민 지갑':w?'있음':'없음','매크로 계정':macro*100+'%','마을에 돈 내는 사람':giver*100+'%',...Object.fromEntries(out.map(([t,m])=>[t+'일 돈/사람',N(m)])),'30일→1년 몇 배':(out[4][1]/b).toFixed(1)+'배','새 사람 벌이로 며칠치':(out[4][1]/inc).toFixed(0)+'일'})}
 console.table(T)}
