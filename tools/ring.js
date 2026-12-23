// 노을나루 '한 고리' 모의실험. 사람만 솜을 잡고, 고양이만 달실을 잘 줍는다. 달실+솜 = 망토. 망토로 발을 뺏는다. 발은 솜으로 기워야 오래 간다.
// 쓰는 법: node tools/ring.js '{바꿀 값}' 반복횟수 사람수,사람수   예) node tools/ring.js '{"hold":1}' 60 2,4,8
// 처음 규칙: '{"old":0,"mend":4,"life":600,"mendT":240,"div":4,"newbie":0,"work":0,"sd":0,"sc":0,"cotton":12,"silkCat":25,"cloakSilk":3}'
// 정해진 대로 움직이는 가짜 사람의 계산이다. 재미와 실제 뺏기 성공률은 여기서 알 수 없다.
const O={mins:180,dt:1,
 paws:n=>Math.max(1,Math.ceil(n/O.div-.001)),div:3,   // 마을에 함께 있을 수 있는 발 수
 cotton:10,silkCat:15,silkHand:240,      // 초 / 하나
 cloakSilk:2,cloakCotton:5,cloakT:40,weave:20,
 life:480,mendL:[4,6,10,16,26,42],mendT:180,old:1,mend:4,share:0,newbie:.7,work:1,sd:.22,sc:.9,poolD:3,poolC:6,              // 발이 신고 있을 때 닳는 시간, 솜 몇 개로 얼마나 늘어나나
 safe:60,pCloak:.42,pBare:.05,bareGap:120,wild:90,skill:.35,
 coin:100,faucet:6,faucetMax:60,tax:.08, // 바닥 동전: 분당 6닢, 하루 60분까지
 hold:0,                                 // 1이면 고양이가 달실을 안 판다
 steal:.7};                              // 뺏는 데 관심 있는 사람 비율
function rng(s){return()=>{s|=0;s=s+0x6D2B79F5|0;let t=Math.imul(s^s>>>15,1|s);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296}}
function run(n,o,seed){o={...O,...o};O.div=o.div;const R=rng(seed*7919+n),g=()=>{let u=0;for(let i=0;i<6;i++)u+=R();return(u-3)/.7071};
 const A=Array.from({length:n},(_,i)=>({i,s:g(),like:R()<o.steal,co:o.coin,cot:0,silk:0,clo:0,cat:0,w:0,busy:0,lastTry:-1e9,catT:0,stole:0,lost:0,got:0,first:-1,sold:{cot:0,silk:0,clo:0},buy:0,from:new Set(),idle:0,use:{own:0,oth:0}}));
 if(!A.some(a=>a.like))A[0].like=true;
 // 좌판: 물건마다 파는 사람과 값
 const M={cot:[],silk:[],clo:[]},P={cot:10,silk:40,clo:220},hist=[],paw=[];let gd=n*2,gc=n*4,wildT=30,steals=0,tries=0,fades=0,wilds=0,bare=0,holds=[],lives=[],hands=[];
 const list=(a,k,q)=>{for(let j=0;j<q;j++){a[k]--;M[k].push({a,p:P[k]})}};
 const buy=(a,k)=>{const j=M[k].findIndex(x=>x.a!==a);if(j<0){P[k]*=1.01;return false}const x=M[k][j];if(a.co<x.p){return false}M[k].splice(j,1);a.co-=x.p;x.a.co+=x.p*(1-o.tax);a[k]++;a.buy++;a.from.add(x.a.i);x.a.sold[k]++;a.use.oth++;return true};
 const T=o.mins*60;
 for(let t=0;t<T;t++){
  if(t%60==0){for(const k in M){const st=M[k].length;if(st>n*1.2)P[k]*=.985;else if(st<n*.25)P[k]*=1.01;P[k]=Math.max(1,P[k]);for(const x of M[k])x.p=Math.min(x.p,P[k])}hist.push([P.cot,P.silk,P.clo])}
  if(o.sd)gd=Math.min(n*o.poolD,gd+n*o.sd/60);if(o.sc)gc=Math.min(n*o.poolC,gc+n*o.sc/60);const tD=r=>{if(R()>=r||o.sd&&gd<1)return 0;if(o.sd)gd--;return 1},tC=r=>{if(R()>=r||o.sc&&gc<1)return 0;if(o.sc)gc--;return 1};const cats=A.filter(a=>a.cat);
  if(cats.length<o.paws(n)){if((wildT-=1)<=0){wildT=o.wild;let h=A.filter(a=>!a.cat);if(o.newbie&&h.some(a=>!a.got)&&R()<o.newbie)h=h.filter(a=>!a.got);if(h.length){let b=h[R()*h.length|0],c=h[R()*h.length|0];if(c.s+g()*.7>b.s+g()*.7)b=c;b.cat=1;b.w=o.life;b.age=0;b.born=t;b.hands=1;b.since=t;b.safe=t+o.safe;b.got++;if(b.first<0)b.first=t;wilds++}}}
  for(const a of A){
   if(o.faucet&&a.fa===undefined)a.fa=0;if(a.fa<o.faucetMax*o.faucet){a.co+=o.faucet/60;a.fa+=o.faucet/60}
   if(a.busy>0){a.busy--;if(!a.busy&&a.mk){a.clo++;a.mk=0;a.use.own+=0}continue}
   if(a.cat){a.catT++;a.w--;if(a.w<=0){a.cat=0;fades++;holds.push(t-a.since);lives.push(t-a.born);hands.push(a.hands);continue}
    a.silk+=tD(1/o.silkCat);
    if(a.w<o.life-o.mendT){const need=o.old?o.mendL[a.age]:o.mend;if(need&&a.cot>=need){a.cot-=need;a.w+=o.mendT;a.age++}else if(need&&R()<.05)buy(a,'cot')}
    if(!o.hold&&a.silk>=2&&R()<.05)list(a,'silk',a.silk);
    continue}
   // 사람
   const target=A.filter(c=>c.cat&&t>c.safe);
   if(a.like&&a.clo>0&&target.length){const c=target[R()*target.length|0];a.clo--;a.busy=o.cloakT;tries++;const p=1/(1+Math.exp(-(Math.log(o.pCloak/(1-o.pCloak))+o.skill*(a.s-c.s))));if(R()<p){steals++;holds.push(t-c.since);c.cat=0;c.lost++;a.cat=1;a.w=c.w;a.age=c.age;a.born=c.born;a.hands=c.hands+1;a.since=t;a.safe=t+o.safe;a.stole++;a.got++;if(a.first<0)a.first=t;a.busy=0}continue}
   if(a.like&&target.length&&t-a.lastTry>o.bareGap&&R()<.01){a.lastTry=t;const c=target[R()*target.length|0];if(R()<o.pBare*Math.exp(o.skill*(a.s-c.s))){bare++;steals++;holds.push(t-c.since);c.cat=0;c.lost++;a.cat=1;a.w=c.w;a.age=c.age;a.born=c.born;a.hands=c.hands+1;a.since=t;a.safe=t+o.safe;a.stole++;a.got++;if(a.first<0)a.first=t}a.busy=8;continue}
   if(a.like&&!a.clo&&a.co>=P.clo&&R()<.05&&buy(a,'clo'))continue;
   if(a.silk>=o.cloakSilk&&a.cot>=o.cloakCotton){a.silk-=o.cloakSilk;a.cot-=o.cloakCotton;a.busy=o.weave;a.mk=1;continue}
   if(!a.like&&a.clo>0){list(a,'clo',a.clo)}else if(a.like&&a.clo>1)list(a,'clo',a.clo-1);
   if(a.cot>=o.cloakCotton&&a.silk<o.cloakSilk&&R()<.04&&buy(a,'silk'))continue;
   if(a.cot>o.cloakCotton+5&&R()<.05)list(a,'cot',5);
   const wc=P.cot/o.cotton,ws=P.silk/o.silkHand;if(!o.work){a.cot+=tC(1/o.cotton);a.silk+=tD(1/o.silkHand)}else if(a.cot<6||wc>=ws||a.cot<12&&M.cot.length<n*.5)a.cot+=tC(1/o.cotton);else a.silk+=tD(1/o.silkHand);
  }}
 const H=T/3600,med=x=>{x=[...x].sort((a,b)=>a-b);return x.length?x[x.length>>1]:NaN},q=(f)=>A.filter(f).length/n;
 const first30=q(a=>a.first>=0&&a.first<1800),first60=q(a=>a.first>=0&&a.first<3600),ever=q(a=>a.got>0),ct=A.map(a=>a.catT).sort((x,y)=>y-x),tot=ct.reduce((s,x)=>s+x,0)||1,top=ct.slice(0,Math.max(1,Math.round(n/10))).reduce((s,x)=>s+x,0)/tot;
 const tradeH=A.reduce((s,a)=>s+a.buy,0)/n/H,part=med(A.map(a=>a.from.size)),cat=tot/(T*o.paws(n));
 const meet=A.reduce((s,a)=>s+a.buy+a.sold.cot+a.sold.silk+a.sold.clo+a.stole+a.lost,0)/n/H;return{meet:60/meet,lives:med(lives)/60,hands:med(hands),hmax:Math.max(0,...hands),steals:steals/H,perPaw:steals/H/o.paws(n),tries:tries/H,bare:bare/H,hold:med(holds)/60,fades:fades/H,wilds:wilds/H,first30,first60,ever,top,tradeH,part,cat,P:hist[hist.length-1],mid:hist[60],coin:A.reduce((s,a)=>s+a.co,0)/n}}
module.exports={run,O};
if(require.main===module){const o=JSON.parse(process.argv[2]||'{}'),S=+process.argv[3]||12;
 console.log('사람  사람과얽힘(몇분마다)  발의한평생(분)  거친사람(보통/최고)  뺏김/시간  발하나당/시간  망토시도  맨몸  한번신는시간(분)  30분안에고양이  60분안에  한번이라도  상위10%가신은몫  산횟수/시간  거래한사람수  발이신겨있는비율  솜/달실/망토값(1h→끝)');
 for(const n of(process.argv[4]||'2,3,4,8,20,60').split(',').map(Number)){const r=Array.from({length:S},(_,i)=>run(n,o,i+1)),m=k=>r.reduce((s,x)=>s+x[k],0)/S,f=(x,d=1)=>x.toFixed(d).padStart(7),pp=(k,j)=>r.reduce((s,x)=>s+(x[k]||[0,0,0])[j],0)/S;
  console.log(String(n).padStart(3),f(m('meet')),f(r.map(x=>x.lives).filter(x=>x==x).reduce((s,x,_,a)=>s+x/a.length,0)),f(r.map(x=>x.hands).filter(x=>x==x).reduce((s,x,_,a)=>s+x/a.length,0)),f(Math.max(...r.map(x=>x.hmax)),0),' |',f(m('steals')),f(m('perPaw')),f(m('tries')),f(m('bare')),f(m('hold')),f(m('first30')*100,0)+'%',f(m('first60')*100,0)+'%',f(m('ever')*100,0)+'%',f(m('top')*100,0)+'%',f(m('tradeH')),f(m('part')),f(m('cat')*100,0)+'%','  ',[0,1,2].map(j=>Math.round(pp('mid',j))+'→'+Math.round(pp('P',j))).join(' / '))}}
