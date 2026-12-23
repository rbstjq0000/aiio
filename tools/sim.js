// 노을나루 장기 모의실험: node tools/sim.js [게임파일]
// 게임 파일 안의 표(DATA)를 그대로 읽어 하루 15분, 45분, 3시간 하는 사람의 1년을 돌려봅니다.
const fs=require('fs'),path=require('path');
const src=fs.readFileSync((require.main===module&&process.argv[2])||(process.env.NARU||path.join(__dirname,'../proto/noeul-naru.html')),'utf8');
const D=new Function(src.slice(src.indexOf('/*==DATA'),src.indexOf('/*DATA==*/'))+';return{I,REC,JOB,J1,J2,J3,MATS,GXP,cXP,gOdds,qOdds,QP,demand,HALF,STORE,taxOf,lvAt,LX,CODD,CPITY,cCost,ROOMC,PROJ,GACHA,FIG,gradeAt,RESTD,RESTM,walCap,walM,walOkK,WALR,TFREE,SAILN,ip,TOOL,FREE,OPEN3,PORT,projAt,FISH,KILN,STARX}')();
const {I}=D;let sd=20261223;const R=()=>(sd=sd*16807%2147483647)/2147483647,pick=a=>a[R()*a.length|0]; // 같은 결과가 다시 나오게 씨앗 고정
function run(min,dpw,days,hist,O={}){
 const W=O.wallet!==false;const flow=[];
 const x={},S={coin:150,rest:60,sat:{},t:0,grade:0,charm:{},cf:{},room:0,proj:0,projG:0,fig:{},pity:0,wal:D.walCap(0),mast:0,q3:0,tool:0,foodCost:0};
 for(const j in D.JOB)x[j]=0;const lv=j=>D.lvAt(x[j]);let made=0,spent={},earn={},got=0;
 const cap_=()=>O.cap?O.cap[0]+D.gradeAt(S.grade)*O.cap[1]:D.walCap(D.gradeAt(S.grade)),back=c=>{S.wal=Math.min(cap_(),S.wal+c*(O.r??D.WALR))};const pay=(k,c)=>{S.coin-=c;spent[k]=(spent[k]||0)+c;if(k.startsWith('재료'))back(c)},inc=(k,c)=>{S.coin+=c;earn[k]=(earn[k]||0)+c};
 const satv=i=>{const s=S.sat[i];return s?s.n*Math.pow(.5,(S.t-s.t)/(D.HALF/3600e3)):0},addSat=(i,n)=>{S.sat[i]={n:satv(i)+n,t:S.t}};
 const main=[...D.J1],second=[...D.J2];const out=[];
 for(let d=1;d<=days;d++){
  S.t=d*24;const e0=Object.values(earn).reduce((a,b)=>a+b,0),s0=Object.values(spent).reduce((a,b)=>a+b,0);S.wal=Math.min(cap_(),S.wal+cap_());S.rest=Math.min(D.RESTM,S.rest+D.RESTD);if((d%7)<dpw){
  // 오늘 키울 직업: 아직 끝나지 않은 첫 직업
  const a=D.J1.find(j=>lv(j)<50)||pick(D.J1),b=D.J2.find(j=>lv(j)<50)||pick(D.J2);
  const c3=lv(D.J1[0])>=30&&lv(D.J2[0])>=30||x.trade>0?(D.J3.find(j=>lv(j)<50)||'trade'):null;
  const T=min*60,share=c3?[.38,.24,.2,.18]:[.48,.27,0,.25];
  const act=(j,xp)=>{let m=1;if(S.rest>0){S.rest--;m=2}x[j]+=xp*m;return m>1};
  // 1차
  const nG=T*share[0]/13|0,luck=.03*(S.charm.luck||0);let matV=0;const inv={};
  for(let i=0;i<nG;i++){const o=D.gOdds(lv(a),luck+.06*Math.min(4,1+(lv(a)/12.5|0)),false),r=R();let t=r<o[3]?3:r<o[3]+o[2]?2:1;act(a,D.GXP[t]);const id=a=='fish'?['','shell','coral','pearl'][t]:D.MATS[a][t];inv[id]=(inv[id]||0)+(t==1?2:1)}
  if(nG){const e=Math.max(0,nG*4*(1-.035*(S.charm.vim||0))-100-T*.12);pay('음식',e*.7);const wear=nG;pay('도구',wear*[1.2,3,4.5,7][Math.min(3,lv(a)/12.5|0)])}
  // 2차: 오늘 이미 만든 양까지 헤아려 남는 게 많은 물건을 고르고, 손해거나 돈이 모자라면 대신 모으러 간다
  const L=lv(b),worth=()=>Object.entries(inv).reduce((a,[k,n])=>a+D.ip(k)*n*.6,0);let nC=T*share[1]/(L>=20?16:11)*(L>=20?4:1)|0,buyL=120+min*2;const recs=D.REC.filter(r=>r.j==b&&r.lv<=L&&I[r.o].k!='tool'),stock=[],today={};let plan=0;
  for(let i=0;i<nC;i++){let best=null,bv=0;for(const r of recs){const n=satv(r.o)+(today[r.o]||0);let v=I[r.o].p*1.25*D.demand(r.o,n)*r.n*(W?D.walM(S.wal-plan,cap_()):1),c=0;for(const[k,q]of Object.entries(r.i)){const own=Math.min(q,inv[k]||0);v-=own*D.ip(k)*.5;c+=(q-own)*D.ip(k)*1.1}v-=c;v+=D.cXP(r)*.25;if(v>bv&&c<=Math.max(0,S.coin+(W?Math.min(worth(),S.wal*.5):worth()))*.4&&(c==0||buyL>0)){bv=v;best=r}}
   if(!best){i+=L>=20?3:0;const o=D.gOdds(lv(a),luck+.06*Math.min(4,1+(lv(a)/12.5|0)),false),r=R(),t=r<o[3]?3:r<o[3]+o[2]?2:1;act(a,D.GXP[t]);const id=a=='fish'?['','shell','coral','pearl'][t]:D.MATS[a][t];inv[id]=(inv[id]||0)+(t==1?2:1);pay('도구',Math.min(Math.max(0,S.coin),[1.2,3,4.5,7][Math.min(3,lv(a)/12.5|0)]));continue}
   const r=best,rest=act(b,D.cXP(r));plan+=I[r.o].p*1.25*D.demand(r.o,satv(r.o)+(today[r.o]||0))*r.n*(W?D.walM(S.wal-plan,cap_()):1);today[r.o]=(today[r.o]||0)+r.n;made++;for(const[k,n]of Object.entries(r.i)){const own=Math.min(n,inv[k]||0);inv[k]=(inv[k]||0)-own;if(n>own){buyL-=n-own;pay('재료 사기(다른 주민)',D.ip(k)*(n-own)*1.1)}}
   if(R()<.93){const o=D.qOdds(L,R()<.6?1:.67,rest,.06*(S.charm.hand||0),S.pity),q=R();S.pity++;let z=0;if(q<o[2]){z=3;S.pity=0;S.mast++}else if(q<o[2]+o[1])z=2;else if(q<o[2]+o[1]+o[0])z=1;for(let n=0;n<r.n;n++)stock.push([r.o,z])}}
  // 판매: 접속 중 14초에 한 명꼴, 자리 비운 동안 40개까지
  let cap=T/14*.7+40,left=0;stock.push(...Object.entries(inv).flatMap(([k,n])=>Array(n).fill([k,0])));const tax=D.taxOf(lv('trade'));
  stock.sort((p,q)=>I[q[0]].p*D.QP[q[1]]-I[p[0]].p*D.QP[p[1]]);let sv=0;
  for(const[k,z]of stock){const n=satv(k);const m=W?D.walM(S.wal,cap_()):1,v=I[k].p*D.QP[z]*D.demand(k,n)*m*(cap>0?1:D.STORE);if(W&&!D.walOkK(S.wal,cap_(),v)){left+=I[k].p*D.QP[z];continue}S.wal-=v;if(cap-->0){inc('좌판',v);pay('세금',I[k].p<=D.TFREE?0:v*tax);sv+=v}else inc('창고 판매',v);addSat(k,1)}
  // 3차
  if(c3){const n=T*share[2]/60;if(c3=='trade'){x.trade+=sv*.08+n*30}else for(let i=0;i<n;i++)act(c3,40)}
  // 하루 부탁과 주문
  inc('부탁과 주문',220+Math.min(1200,8*(lv(a)+lv(b))));S.grade+=60+Math.min(90,min);
  // 뱃길: 하루 두 번 접속마다 한 척
  if(d>3){const p=D.PORT[Math.min(2,min/60|0)];for(let q=0;q<(min<30?1:D.SAILN);q++){const g=Math.min(400+lv('trade')*40,left);if(g<100)break;left-=g;pay('뱃삯',p[2]);inc('뱃길',g*p[3])}}
  // 돈 쓰기
  for(let g=0;g<400;g++){const opt=[];const r=D.ROOMC[S.room+1];if(r)opt.push([r[1],()=>S.room++,'방 넓히기']);for(const k of['vim','hand','luck','feet']){const l=S.charm[k]||0;if(l<10){const c=D.cCost(l),cost=c.coin+c.dust*85;opt.push([cost,()=>{const p=D.CODD[l]+(S.cf[k]||0)*D.CPITY;S.tries=(S.tries||0)+1;if(R()<p){S.charm[k]=l+1;S.cf[k]=0}else S.cf[k]=(S.cf[k]||0)+1},'부적'])}}
   const f=Object.keys(S.fig).length;if(f<24)opt.push([D.GACHA.cost*1,()=>{const r=R(),t=r<D.GACHA.odds[3]?3:r<D.GACHA.odds[3]+D.GACHA.odds[2]?2:1,l=Object.keys(D.FIG).filter(k=>D.FIG[k][1]==t);S.fig[l[R()*l.length|0]]=1;S.pulls=(S.pulls||0)+1},'뽑기']);const p=D.projAt(S.proj);if(O.town!==false&&(S.proj<5||S.coin>300000))opt.push([Math.min(p[1]-S.projG,1000),()=>{S.projG+=Math.min(p[1]-S.projG,1000);if(S.projG>=p[1]){S.proj++;S.projG=0}},'마을 가꾸기']);
   opt.sort((a,b)=>a[0]-b[0]);const o=opt.find(o=>S.coin>o[0]*1.6+200);if(!o)break;pay(o[2],o[0]);o[1]()}
  }
  flow.push([Object.values(earn).reduce((a,b)=>a+b,0)-e0,Object.values(spent).reduce((a,b)=>a+b,0)-s0,S.coin]);
  if(hist.includes(d))out.push({'일':d,'1차':lv('mine'),'2차':lv('wood'),'3차':x.trade?lv('trade'):'-','50레벨':Object.keys(x).filter(j=>lv(j)>=50).length+'/12','나루등급':D.gradeAt(S.grade),'가진돈':Math.round(S.coin),'번돈누적':Math.round(Object.values(earn).reduce((a,b)=>a+b,0)),'부적합':Object.values(S.charm).reduce((a,b)=>a+b,0)+'/40','인형':Object.keys(S.fig).length+'/24','방':D.ROOMC[S.room][0],'마을':S.proj,'걸작':S.mast});
 }return{out,spent,earn,flow}}
module.exports={D,run};if(require.main!==module)return;
const H=[1,3,7,14,30,60,90,180,365];
for(const[n,m,w]of[['가볍게(하루 15분, 주 5일)',15,5],['보통(하루 45분, 매일)',45,7],['열심히(하루 3시간, 매일)',180,7]]){const r=run(m,w,365,H);console.log('\n'+n);console.table(r.out);const f=o=>Object.entries(o).sort((a,b)=>b[1]-a[1]).map(([k,v])=>k+' '+Math.round(v).toLocaleString()).join(' / ');console.log(' 1년 살림  들어온 돈: '+f(r.earn));console.log('            나간 돈: '+f(r.spent))}
