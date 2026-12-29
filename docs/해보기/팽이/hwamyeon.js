// ───────── 화면이랑 조작 ─────────
const c=document.getElementById('c'),g=c.getContext('2d');let W,H,S,CX,CY,dpr;const TILT=.80,UP=.62,KM=1960;
let plate=null;function fit(){dpr=devicePixelRatio||1;W=innerWidth;H=innerHeight;c.width=W*dpr;c.height=H*dpr;c.style.width=W+'px';c.style.height=H+'px';S=Math.min(W/900,H/720);CX=W/2;CY=H/2+40*S;plate=null}addEventListener('resize',fit);
const P=(x,y,z=0)=>[CX+x*KM*S,CY+y*KM*S*TILT-z*KM*S*UP],bowl=r=>r<PAN.R?PAN.deep*(r/PAN.R)**2:PAN.deep;
const save=(k,v)=>{try{localStorage.setItem('팽이_'+k,JSON.stringify(v))}catch(e){}},load=(k,d)=>{try{const v=JSON.parse(localStorage.getItem('팽이_'+k));return v??d}catch(e){return d}};
// 소리: 플라스틱이랑 쇠 부딪는 짧은 소리만
let ac=null,nb=null,mute=false;function audio(){if(!ac){try{ac=new AudioContext();nb=ac.createBuffer(1,ac.sampleRate*.4,ac.sampleRate);const b=nb.getChannelData(0);for(let i=0;i<b.length;i++)b[i]=Math.random()*2-1}catch(e){}}if(ac&&ac.state=='suspended')ac.resume()}
function noise(f,q,v,t){if(!ac||mute)return;const n=ac.createBufferSource(),b=ac.createBiquadFilter(),a=ac.createGain(),z=ac.currentTime;n.buffer=nb;b.type='bandpass';b.frequency.value=f;b.Q.value=q;a.gain.setValueAtTime(v,z);a.gain.exponentialRampToValueAtTime(.0008,z+t);n.connect(b).connect(a).connect(ac.destination);n.start(z,Math.random()*.1,t)}
function tone(f,f2,v,t){if(!ac||mute)return;const o=ac.createOscillator(),a=ac.createGain(),z=ac.currentTime;o.frequency.setValueAtTime(f,z);o.frequency.exponentialRampToValueAtTime(f2,z+t);a.gain.setValueAtTime(v,z);a.gain.exponentialRampToValueAtTime(.0006,z+t);o.connect(a).connect(ac.destination);o.start(z);o.stop(z+t)}
function clack(p){const v=clamp(p*.55,.06,.85);noise(2400+Math.random()*900,1.3,v,.05+p*.05);tone(1750+Math.random()*250,1500,v*.14,.12+p*.16);tone(2900+Math.random()*300,2600,v*.07,.09+p*.12);if(p>.7)tone(170,70,v*.7,.14)}

let ph='pick',pt=0,mine=null,his=null,w=null,sc=[0,0],lv=.3,M={x:0,y:0,d:false},aim={x:0,y:.05},pull=null,cnt=0,note=null,say=null,sp=[],fl=[],shake=0,slow=0,stop=0,cam={z:1,x:0,y:0},last='',lastN=0,lastSnd=0,powr=[0,0],streak=0,best=load('내리',0),top1=load('힘',0),recs=load('손',[]),shown=0,trail=[[],[]],res=null,go=0,fouls=0;
const NAMES=Object.keys(TOPS),pick=a=>{let x;do x=a[Math.floor(Math.random()*a.length)];while(a.length>1&&x==last);last=x;return x},talk=(s,t=1.6)=>say={s,t};
const refV=()=>{const q=[...recs].sort((a,b)=>b-a);return q.length>=3?clamp(q[2]*1.06,1500,14000):3700}; // 사람마다 마우스가 다르니 자기 손에서 셋째로 셌던 걸 기준으로 잡음
const HX=()=>CX,HY=()=>H*.31,PL=()=>H*.50; // 고리 자리, 줄 길이
function cards(){const cw=190*S,ch=250*S,gp=16*S,x0=CX-(cw*4+gp*3)/2;return NAMES.map((n,i)=>({n,x:x0+i*(cw+gp),y:CY-120*S,w:cw,h:ch}))}
function ready(){w=arena(Math.floor(Math.random()*1e9));plate=null;ph='spot';pt=0;sp=[];fl=[];trail=[[],[]];res=null;pull=null;note=null;fouls=0;slow=0;stop=0}
function place(){const s=Math.min(1,(PAN.R-.035)/(len(aim.x,aim.y)||1));aim.x*=s;aim.y*=s;ph='grab';pt=0}
function start(){ph='count';pt=0;cnt=-1}
function hisShot(){const q=hisPull(lv,Math.random),a=Math.atan2(-aim.y,-aim.x)+(Math.random()-.5),r=SPOT[his];powr[1]=q.pw;w.T=[];shoot(w,TOPS[mine],aim.x,aim.y,0,0,0,1e9);shoot(w,TOPS[his],Math.cos(a)*r,Math.sin(a)*r,q.pw,q.tilt,q.dir,q.wait)}
function foul(s){note={s,t:1.1,c:'#ffb39a'};noise(300,1,.3,.12);pull=null;ph='grab';pt=0;w.T=[];w.t=0;w.over=null}
// 줄: 고리 간 만큼 톱니가 돌고, 그 순간 빠르기가 팽이에 실림. 천천히 끝나면 끝날 때 빠르기만 남음
function pullTo(x,y,t){const p=pull;if(!p)return;const dt=t-p.t;if(dt<=0)return;const dx=x-p.x,dy=y-p.y;p.x=x;p.y=y;p.t=t;p.q.push([dt,dx,dy]);let T=0,X=0,Y=0;for(let i=p.q.length-1;i>=0&&T<.022;i--){T+=p.q[i][0];X+=p.q[i][1];Y+=p.q[i][2]}if(p.q.length>40)p.q.shift();
  const d=len(X,Y),v=Y>0?d/Math.max(T,.012):0,th=d>1?Math.abs(Math.atan2(X,Math.max(Y,1e-3))):0;p.v=v;
  if(dy>0){const bad=clamp((th-.12)/.75,0,1);p.u=Math.max(p.u*Math.exp(-dt*3),v*(1-.6*bad));p.peak=Math.max(p.peak,v);p.bad+=bad*dy;p.sum+=dy;p.side+=dx}
  p.L=Math.max(p.L,Math.min(PL(),y-p.y0));p.ox=clamp(x-p.x0,-H*.3,H*.3);while(p.tick<p.L){p.tick+=11*S;if(performance.now()-lastSnd>9){lastSnd=performance.now();noise(1500+p.v*.35,2.4,.16,.022)}}
  if(ph=='count'&&p.L>PL()*.10){foul('너무 빨랐다!');return}
  if(ph=='go'&&p.L>=PL()*.995)launch(1)}
function launch(f){const p=pull;if(!p)return;const ref=refV(),pw=clamp(p.u*(.55+.45*f)/ref,0,1),bd=p.sum?p.bad/p.sum:0,tl=clamp(bd*1.5,0,1);
  recs.push(p.u);if(recs.length>9)recs.shift();save('손',recs);powr[0]=pw;const t=w.T[0],dir=p.side>0?0:Math.PI;
  t.wait=w.t;t.w=Q.WMAX*(.30+.70*pw);t.lean=.03+.32*tl;t.pre=dir;t.vx=Math.cos(dir)*(.08+.4*tl);t.vy=.05;
  const n=Math.round(pw*100);let s=f<.97?'줄이 덜 뽑힘':tl>.42?'삐뚤게 당김':p.peak>p.u*1.3?'끝에 힘 빠짐':pw>.93?'제대로 당김!':pw>.75?'잘 당김':'살살 당김';
  note={s,t:1.7,c:pw>.93&&tl<.3?'#ffe27a':'#fff',n};if(n>top1){top1=n;save('힘',n)}pull=null;ph='fight';pt=0;go=0;shake=4+8*pw;noise(900,1,.5,.10);tone(240,120,.4,.08);if(pw>.9)noise(3800,1,.25,.22)}
const pos=e=>[e.clientX,e.clientY];
addEventListener('mousemove',e=>{for(const q of(e.getCoalescedEvents?.().length?e.getCoalescedEvents():[e])){[M.x,M.y]=pos(q);if(pull)pullTo(M.x,M.y,q.timeStamp/1000)}if(ph=='spot'){aim.x=(M.x-CX)/KM/S;aim.y=(M.y-CY)/KM/S/TILT}});
addEventListener('mousedown',e=>{audio();if(e.button)return;[M.x,M.y]=pos(e);M.d=true;
  if(ph=='pick'){for(const k of cards())if(M.x>k.x&&M.x<k.x+k.w&&M.y>k.y&&M.y<k.y+k.h){mine=k.n;his=pick(NAMES.filter(n=>n!=mine));sc=[0,0];noise(1200,1,.3,.06);ready()}}
  else if(ph=='spot'&&pt>.15)place();
  else if(ph=='grab'){if(len(M.x-HX(),M.y-HY())<70*S){pull={x:M.x,y:M.y,x0:M.x,y0:M.y,t:e.timeStamp/1000,u:0,v:0,L:0,ox:0,q:[],bad:0,sum:0,side:0,peak:0,tick:0};noise(700,2,.25,.05);start()}}
  else if(ph=='end'&&pt>.5)ready();
  else if(ph=='match'&&pt>.6){ph='pick';pt=0;w=null}});
addEventListener('mouseup',e=>{if(e.button)return;M.d=false;if(!pull)return;if(ph=='go'&&pull.L>PL()*.3)launch(pull.L/PL());else{pull=null;ph='grab';pt=0;w.T=[];w.t=0}});
addEventListener('keydown',e=>{if(e.code=='KeyM')mute=!mute});addEventListener('contextmenu',e=>e.preventDefault());

function sparks(h){const n=Math.min(70,Math.round(8+h.p*46)),z=.017+bowl(len(h.x,h.y));for(let i=0;i<n;i++){const s=(i%5==0?-1:1),a=Math.atan2(h.ty*s,h.tx*s)+(Math.random()+Math.random()-1)*.75,v=(.35+Math.random()*1.5)*(.55+h.p*.7);sp.push({x:h.x,y:h.y,z,vx:Math.cos(a)*v,vy:Math.sin(a)*v,vz:.15+Math.random()*.9*(.5+h.p*.5),t:0,l:.18+Math.random()*.42})}if(h.p>.25)fl.push({x:h.x,y:h.y,z,t:0,p:h.p})}
function events(){for(const h of w.hits){const now=performance.now();if(h.k=='rim'){if(now-lastSnd>40){lastSnd=now;noise(620,1.3,clamp(h.p*.6,.05,.5),.07);tone(260,160,h.p*.3,.06)}continue}
    if(h.p>.10)sparks(h);if(now-lastSnd>34||h.p>.6){lastSnd=now;clack(h.p)}shake=Math.max(shake,h.p*11);if(h.p>.9&&slow<=0){stop=.05;slow=.30;cam.hx=h.x;cam.hy=h.y}
    if(h.p>1.05&&(!say||say.t<.2)&&Math.random()<.45)talk(pick(['오오','야 부서진다','헐']),1)}w.hits.length=0;
  if(w.over&&!res){const l=w.over.lose,win=1-l,p=w.over.out?2:1;res={win,p,why:w.over.out?'밖으로 튕겨 나감':'먼저 멈춤'};go=0;slow=w.over.out?.6:0;if(w.over.out){const t=w.T[l];t.fz=.02+PAN.deep;t.fvz=.75;noise(500,1,.4,.1)}}}
function tick(dt){pt+=dt;const real=dt;if(stop>0){stop-=dt;dt=0}else if(slow>0){slow-=dt;dt*=.28}
  if(ph=='count'){const n=Math.floor(pt/.5);if(n!=cnt){cnt=n;if(n<3)tone(520,500,.12,.07);else{ph='go';pt=0;tone(880,860,.2,.16);hisShot()}}}
  if(ph=='go'&&pt>1.1&&!(pull&&pull.L>PL()*.25))foul('늦었다! 다시');
  if(w&&(ph=='go'||ph=='fight'||ph=='end'||ph=='match')&&w.T.length){let n=Math.min(260,Math.round(dt/Q.DT));w.vw=dt;while(n-->0)step(w);if(w.hits.length||w.over)events();
    for(const t of w.T)if(t.gone){t.fvz-=5.5*dt;t.fz+=t.fvz*dt;if(t.fz<.004){t.fz=.004;if(t.fvz<-.3){noise(700,1.2,.25,.06);t.fvz*=-.38}else t.fvz=0;t.vx*=.7;t.vy*=.7;t.w*=.8;t.lean=Math.min(1.2,t.lean+.25)}t.x+=t.vx*dt;t.y+=t.vy*dt;t.th+=t.w*dt;t.pre+=9*dt}else if(t.dead){t.w*=Math.exp(-dt*2.2);t.th+=t.w*dt;t.lean+=(1.12-t.lean)*dt*3.4;t.x+=t.vx*dt;t.y+=t.vy*dt;t.vx*=Math.exp(-dt*3);t.vy*=Math.exp(-dt*3);t.pre+=t.w*.05*dt}}
  if(res&&ph=='fight'){go+=real;if(go>.75){sc[res.win]+=res.p;if(sc[res.win]>=3){ph='match';if(res.win==0){streak++;lv=Math.min(1,lv+.14);if(streak>best){best=streak;save('내리',best)}talk(pick(['아 한 판 더','내 거 촉이 닳아서 그래','야 이번 건 연습']),3)}else{streak=0;lv=Math.max(.05,lv-.12);talk(pick(['내가 이겼지','또 해 또 해','아싸']),3)}}else{ph='end';talk(res.win?pick(['앗싸','봤냐']):pick(['아 왜','아 진짜']),1.6)}pt=0}}
  if(ph=='end'&&pt>2.4)ready();
  for(const q of sp){q.t+=dt;q.vz-=6.5*dt;q.x+=q.vx*dt;q.y+=q.vy*dt;q.z+=q.vz*dt;const b=bowl(len(q.x,q.y));if(q.z<b){q.z=b;q.vz*=-.35}q.vx*=1-4.5*dt;q.vy*=1-4.5*dt}sp=sp.filter(q=>q.t<q.l);for(const f of fl)f.t+=real;fl=fl.filter(f=>f.t<.16);
  if(note){note.t-=real;if(note.t<=0)note=null}if(say){say.t-=real;if(say.t<=0)say=null}
  // 카메라: 붙으면 다가가고 떨어지면 물러남
  let tz=1,tx=0,ty=0;if(w&&w.T.length==2&&ph=='fight'){const[a,b]=w.T,la=a.live,lb=b.live;if(la&&lb){const d=len(a.x-b.x,a.y-b.y);tz=clamp(1.42-d*2.6,1.02,1.32);tx=(a.x+b.x)/2;ty=(a.y+b.y)/2}if(slow>0)tz+=.22}
  const k=1-Math.exp(-real*(slow>0?9:3.2));cam.z+=(tz-cam.z)*k;cam.x+=(tx-cam.x)*k;cam.y+=(ty-cam.y)*k;shake*=Math.exp(-real*17)}

function circ(p,r,z){p.beginPath();for(let i=0;i<=72;i++){const a=i/72*TAU,q=P(Math.cos(a)*r,Math.sin(a)*r,z);i?p.lineTo(...q):p.moveTo(...q)}p.closePath()}
function arc(p,r,z,a,b,cont){for(let i=0;i<=16;i++){const q=a+(b-a)*i/16,s=P(Math.cos(q)*r,Math.sin(q)*r,z);i||cont?p.lineTo(...s):p.moveTo(...s)}}
function drawPlate(){const q=document.createElement('canvas'),k=dpr*1.3;q.width=W*k;q.height=H*k;const p=q.getContext('2d');p.scale(k,k);const rn=rng(5);
  p.fillStyle='#8b857a';p.fillRect(0,0,W,H);for(let i=0;i<7000;i++){p.fillStyle=`rgba(${rn()<.5?'40,36,30':'232,226,212'},${rn()*.13})`;const z=rn()*2.4+.4;p.fillRect(rn()*W,rn()*H,z,z)}
  p.strokeStyle='rgba(50,45,38,.35)';p.lineWidth=2.5;p.beginPath();p.moveTo(0,H*.13);p.lineTo(W,H*.10);p.moveTo(W*.87,0);p.lineTo(W*.90,H);p.stroke();
  const R=PAN.R,D=PAN.deep;p.save();p.translate(10*S,20*S);p.fillStyle='rgba(20,18,14,.38)';p.filter=`blur(${9*S}px)`;circ(p,R+.026,-.004);p.fill();p.restore();
  // 겉테 옆면
  for(let i=0;i<14;i++){const f=i/13;p.fillStyle=`rgb(${18+20*f|0},${88+44*f|0},${58+30*f|0})`;circ(p,R+.022,-.006+(D+.006)*f);p.fill()}
  const gr=p.createLinearGradient(0,CY-R*KM*S,0,CY+R*KM*S);gr.addColorStop(0,'#2fae76');gr.addColorStop(1,'#58d39a');p.fillStyle=gr;circ(p,R+.022,D+.002);p.fill();
  // 오목한 속. 바깥에서 안으로
  for(let i=0;i<46;i++){const f=1-i/46,r=R*f,sh=f*f;p.fillStyle=`rgb(${30+34*(1-sh)|0},${120+46*(1-sh)|0},${84+36*(1-sh)|0})`;circ(p,r,bowl(r));p.fill()}
  p.save();circ(p,R,D);p.clip();const g2=p.createLinearGradient(CX-R*KM*S,CY-R*KM*S,CX+R*KM*S*.6,CY+R*KM*S);g2.addColorStop(0,'rgba(0,20,10,.42)');g2.addColorStop(.45,'rgba(0,0,0,0)');g2.addColorStop(1,'rgba(220,255,235,.22)');p.fillStyle=g2;p.fillRect(0,0,W,H);
  for(let i=0;i<130;i++){const a=rn()*TAU,r=R*Math.sqrt(rn())*.95,b=.1+rn()*.6;p.strokeStyle=`rgba(235,255,245,${.04+rn()*.16})`;p.lineWidth=.6+rn()*.8;p.beginPath();arc(p,r,bowl(r),a,a+b);p.stroke()}p.restore();
  p.lineWidth=1.6*S;p.strokeStyle='rgba(10,60,38,.35)';for(const r of[.045,.10]){circ(p,r,bowl(r));p.stroke()}
  // 턱이랑 트인 데
  for(let i=0;i<PAN.gap;i++){const a=w?w.a+i*TAU/PAN.gap:i*TAU/PAN.gap,x=a+PAN.gw,y=a+TAU/PAN.gap-PAN.gw;for(let j=0;j<8;j++){p.fillStyle=j==7?'#8ff0c0':`rgb(${22+j*4},${104+j*7},${70+j*5})`;p.beginPath();arc(p,R+.009,D+PAN.lip*j/7,x,y);arc(p,R+.0005,D+PAN.lip*j/7,y,x,true);p.closePath();p.fill()}
    p.fillStyle='rgba(12,60,40,.55)';p.beginPath();arc(p,R+.021,D+.002,a-PAN.gw,a+PAN.gw);arc(p,R-.004,D-.002,a+PAN.gw,a-PAN.gw,true);p.closePath();p.fill();
    p.fillStyle='#ff6a48';for(const o of[-.19,0,.19]){const b=a+o,u=[Math.cos(b),Math.sin(b)],n=[-u[1],u[0]];p.beginPath();p.moveTo(...P(u[0]*(R+.018),u[1]*(R+.018),D+.002));p.lineTo(...P(u[0]*(R+.006)+n[0]*.006,u[1]*(R+.006)+n[1]*.006,D+.002));p.lineTo(...P(u[0]*(R+.006)-n[0]*.006,u[1]*(R+.006)-n[1]*.006,D+.002));p.fill()}}
  plate=q;plate.a=w?w.a:0}

function vis(a,ph){const m=a.R+a.h,q=(m-prof(a,ph)[0])/a.h,d=Math.max(.0016,Math.min(.0062,a.h*2.1));return m-d*Math.pow(q,1.35)}
function mix(a,b,f){const h=s=>[1,3,5].map(i=>parseInt(s.slice(i,i+2),16)),x=h(a),y=h(b);return`rgb(${x.map((v,i)=>v+(y[i]-v)*f|0).join()})`}
// 팽이 하나. 층마다 기운 축에 수직인 원판을 눕혀서 그림
function drawTop(t,name,big=1,at=null){const o=TOPS[name],b=t.b,r=len(t.x,t.y),z0=at?0:t.gone?t.fz:bowl(r),ln=t.lean,ca=Math.cos(t.pre),sa=Math.sin(t.pre),nx=Math.sin(ln)*ca,ny=Math.sin(ln)*sa,nz=Math.cos(ln),sl=t.gone||at?0:2*PAN.deep*r/(PAN.R**2)*.7;
  let ax=[nx-t.x/(r||1)*sl,ny-t.y/(r||1)*sl,nz];const al=len(...ax);ax=ax.map(v=>v/al);let e1=[1,0,0],d=ax[0];e1=[1-ax[0]*d,-ax[1]*d,-ax[2]*d];const l1=len(...e1);e1=e1.map(v=>v/l1);const e2=[ax[1]*e1[2]-ax[2]*e1[1],ax[2]*e1[0]-ax[0]*e1[2],ax[0]*e1[1]-ax[1]*e1[0]];
  const K=KM*S*big,pr=v=>[v[0]*K,v[1]*K*TILT-v[2]*K*UP],E1=pr(e1),E2=pr(e2),base=at||P(t.x,t.y,z0),lay=(h,f)=>{const q=pr(ax.map(v=>v*h));g.save();g.transform(E1[0],E1[1],E2[0],E2[1],base[0]+q[0],base[1]+q[1]);f();g.restore()};
  const spd=t.w,bl=clamp((spd-70)/160,0,1);
  if(!at){const q=t.gone?P(t.x,t.y,0):base;g.save();g.fillStyle=`rgba(4,26,16,${t.gone?.25:.42})`;g.translate(q[0]+5*S,q[1]+4*S);g.scale(1,TILT);g.beginPath();g.arc(0,0,b.a.R*K*.98,0,7);g.fill();g.restore()}
  lay(.0015,()=>{g.fillStyle=o.tip=='고무촉'?'#b8302a':o.tip=='구슬촉'?'#dfe6ea':'#20242a';g.beginPath();g.arc(0,0,.0036,0,7);g.fill()});
  for(let i=0;i<6;i++)lay(.003+i*.0011,()=>{g.fillStyle=mix('#15181c',o.col,.18+i*.05);g.beginPath();g.arc(0,0,.006+i*.0016,0,7);g.fill()});
  for(let i=0;i<3;i++)lay(.0098+i*.0007,()=>{g.rotate(t.th);g.fillStyle=i<2?'#5d666e':'#aab5bd';const n=o.disk=='구슬쇠'?16:10,R=.0196;g.beginPath();for(let j=0;j<n;j++){const a=j/n*TAU;g.lineTo(Math.cos(a)*R,Math.sin(a)*R)}g.closePath();g.fill();if(i==2){g.lineWidth=.0008;g.strokeStyle='#eef4f7';g.stroke()}});
  const poly=k=>{g.beginPath();for(let i=0;i<144;i++){const a=i/144*TAU,q=vis(b.a,a)*k;g.lineTo(Math.cos(a)*q,Math.sin(a)*q)}g.closePath()};
  const N=bl>.05?7:1,sw=TAU/b.a.n;for(let i=0;i<4;i++)lay(.0125+i*.0012,()=>{const face=i==3;g.fillStyle=face?o.col:mix(o.col,'#0c1014',.5-.08*i);if(N==1){g.rotate(t.th);poly(1);g.fill()}else{g.beginPath();g.arc(0,0,b.a.R*.94,0,7);g.fill();g.globalAlpha=1/N*1.25;for(let j=0;j<N;j++){g.save();g.rotate(t.th+j/N*sw*bl);poly(1);g.fill();g.restore()}g.globalAlpha=1}
    if(face){g.save();g.rotate(bl>.5?t.th*.021:t.th);const f=1-bl*.45,n=b.a.n,wn=n>5?n/2:n,ww=TAU/wn;
      for(let j=0;j<wn;j++){g.rotate(ww);g.globalAlpha=f;g.fillStyle='#39424a';g.beginPath();g.arc(0,0,.0176,.12*ww,.62*ww);g.arc(0,0,.0122,.62*ww,.12*ww,true);g.closePath();g.fill();const m=g.createLinearGradient(.012,-.008,.018,.012);m.addColorStop(0,'#f4f8fa');m.addColorStop(.5,'#8e9aa3');m.addColorStop(1,'#dfe7eb');g.fillStyle=m;g.beginPath();g.arc(0,0,.0171,.15*ww,.60*ww);g.arc(0,0,.0129,.60*ww,.15*ww,true);g.closePath();g.fill()}
      for(let j=0;j<n;j++){g.rotate(sw);g.globalAlpha=f;g.fillStyle=o.hi;g.beginPath();g.arc(0,0,b.a.R+b.a.h-.0006,-.42*sw,-.01*sw);g.arc(0,0,b.a.R-.0016,-.01*sw,-.42*sw,true);g.closePath();g.fill();g.fillStyle=mix(o.col,'#000000',.35);g.globalAlpha=f*.8;g.beginPath();g.arc(0,0,.0191,-.40*sw,-.05*sw);g.arc(0,0,.0182,-.05*sw,-.40*sw,true);g.closePath();g.fill()}g.restore();
      g.globalAlpha=.30*bl;g.strokeStyle='#e8f0f4';g.lineWidth=.0036;g.beginPath();g.arc(0,0,.0150,0,7);g.stroke();g.globalAlpha=.35*bl;g.strokeStyle=o.hi;g.lineWidth=.0016;g.beginPath();g.arc(0,0,b.a.R+b.a.h*.6,0,7);g.stroke();g.globalAlpha=.8;g.strokeStyle='rgba(255,255,255,.6)';g.lineWidth=.0006;g.beginPath();g.arc(0,0,b.a.R*.99,3.5,5.2);g.stroke()}});
  for(let i=0;i<3;i++)lay(.0172+i*.0011,()=>{g.rotate(t.th);g.fillStyle=i<2?'#1b2026':'#2b323a';g.beginPath();for(let j=0;j<6;j++)g.lineTo(Math.cos(j*TAU/6)*.0098,Math.sin(j*TAU/6)*.0098);g.closePath();g.fill();if(i==2){g.fillStyle=mix(o.col,'#ffffff',.35);g.beginPath();g.arc(0,0,.0068,0,7);g.fill();g.fillStyle='rgba(255,255,255,.7)';g.beginPath();g.ellipse(-.002,-.0026,.0028,.0014,-.5,0,7);g.fill()}})}
function drawSparks(){g.save();g.globalCompositeOperation='lighter';g.lineCap='round';for(const f of fl){const a=P(f.x,f.y,f.z),k=1-f.t/.16,R=(26+f.p*58)*S*(1.2-k*.4),q=g.createRadialGradient(...a,0,...a,R);q.addColorStop(0,`rgba(255,250,225,${k})`);q.addColorStop(.3,`rgba(255,205,110,${k*.6})`);q.addColorStop(1,'rgba(255,120,30,0)');g.fillStyle=q;g.beginPath();g.arc(...a,R,0,7);g.fill()}
  for(const q of sp){const k=1-q.t/q.l,a=P(q.x,q.y,q.z),b=P(q.x-q.vx*.024,q.y-q.vy*.024,q.z-q.vz*.024);g.strokeStyle=k>.86?'#fff6d0':k>.6?'#ffd35e':k>.3?'#ff9430':'#d8481c';g.globalAlpha=Math.min(1,k*2.4);g.lineWidth=(1.2+k*2.4)*S;g.beginPath();g.moveTo(...a);g.lineTo(...b);g.stroke()}g.restore()}
function text(s,x,y,z,col='#fff',al='center',ln=.18){g.font=`800 ${z*S}px "Malgun Gothic",sans-serif`;g.textAlign=al;g.textBaseline='middle';g.lineJoin='round';g.lineWidth=z*S*ln;g.strokeStyle='rgba(20,18,16,.92)';g.strokeText(s,x,y);g.fillStyle=col;g.fillText(s,x,y)}
function rr(x,y,ww,h,r){g.beginPath();g.roundRect(x,y,ww,h,r)}
// 발사기랑 줄. 고리는 마우스 간 데 그대로
function launcher(){const x=HX(),y=HY(),L=pull?pull.L:0,ox=pull?pull.ox*Math.min(1,L/60+.15):0,hy=y+L,hx=x+ox,z=S,shk=pull&&L>5?(Math.random()-.5)*Math.min(5,pull.v/900):0;
  g.save();g.fillStyle='rgba(12,14,12,.45)';g.fillRect(0,0,W,H);g.translate(shk,shk*.6);
  // 줄 가는 길
  if(!pull||L<10){g.save();g.globalAlpha=.55+.3*Math.sin(performance.now()/180);g.strokeStyle='#ffe27a';g.lineWidth=4*z;g.setLineDash([12*z,12*z]);g.beginPath();g.moveTo(x,y+54*z);g.lineTo(x,y+PL()-30*z);g.stroke();g.setLineDash([]);g.fillStyle='#ffe27a';g.beginPath();g.moveTo(x,y+PL());g.lineTo(x-15*z,y+PL()-26*z);g.lineTo(x+15*z,y+PL()-26*z);g.fill();g.restore()}
  // 매달린 팽이 (줄 뒤)
  const tp={b:build(TOPS[mine]),x:0,y:0,w:pull?pull.u/refV()*Q.WMAX:0,th:(launcher.th=(launcher.th||0)+(pull?pull.v*.00045:0)),lean:.10,pre:1.6};
  drawTop(tp,mine,2.0,[x,y-64*z]);
  // 몸통. 둥근 머리에 손잡이가 양옆으로
  g.fillStyle='rgba(0,0,0,.35)';rr(x-118*z,y-92*z,236*z,56*z,26*z);g.fill();
  g.fillStyle='#22384e';rr(x-122*z,y-104*z,244*z,56*z,26*z);g.fill();g.fillStyle='#3d6890';rr(x-122*z,y-110*z,244*z,54*z,26*z);g.fill();g.fillStyle='rgba(255,255,255,.20)';rr(x-110*z,y-106*z,220*z,13*z,7*z);g.fill();
  g.fillStyle='#1d3044';for(const q of[-1,1])for(let i=0;i<4;i++){rr(x+q*(76+i*11)*z-2.5*z,y-98*z,5*z,31*z,2.5*z);g.fill()}
  g.fillStyle='#22384e';g.beginPath();g.arc(x,y-74*z,53*z,0,7);g.fill();g.fillStyle='#4a7aa6';g.beginPath();g.arc(x,y-80*z,51*z,0,7);g.fill();g.fillStyle='#e9eef1';g.beginPath();g.arc(x,y-80*z,31*z,0,7);g.fill();
  g.save();g.translate(x,y-80*z);g.rotate(launcher.th);g.fillStyle='#8d99a3';g.beginPath();for(let i=0;i<24;i++){const a=i/24*TAU,q=(i%2?21:26)*z;g.lineTo(Math.cos(a)*q,Math.sin(a)*q)}g.closePath();g.fill();g.fillStyle=TOPS[mine].col;g.beginPath();g.arc(0,0,12*z,0,7);g.fill();g.restore();
  g.fillStyle='#1c2c3c';rr(x-22*z,y-42*z,44*z,24*z,7*z);g.fill();
  // 톱니줄
  const seg=11*z,n=Math.floor((L+26*z)/seg);g.save();const ang=Math.atan2(ox,Math.max(L,30*z));g.translate(x,y-20*z);g.rotate(-ang);g.fillStyle='#d8452f';g.fillRect(-7*z,0,14*z,L/Math.cos(ang)+32*z);g.fillStyle='#8e2416';for(let i=0;i<n;i++)g.fillRect(3*z,seg*i+((L%seg)),8*z,5.5*z);g.fillStyle='rgba(255,255,255,.3)';g.fillRect(-5*z,0,3*z,L/Math.cos(ang)+32*z);g.restore();
  // 고리
  const hot=!pull&&len(M.x-x,M.y-y)<70*S;g.translate(hx,hy);g.rotate(-ang*.8);g.lineWidth=13*z;g.strokeStyle='#7e1d10';g.beginPath();g.ellipse(0,18*z,34*z,24*z,0,0,7);g.stroke();g.strokeStyle=hot||pull?'#ff7a5c':'#e2523a';g.lineWidth=10*z;g.beginPath();g.ellipse(0,15*z,34*z,24*z,0,0,7);g.stroke();g.strokeStyle='rgba(255,255,255,.5)';g.lineWidth=2.5*z;g.beginPath();g.ellipse(0,13*z,35*z,25*z,0,3.5,5.4);g.stroke();g.restore()}
function draw(){g.setTransform(dpr,0,0,dpr,0,0);if(!plate||plate.a!=(w?w.a:0))drawPlate();
  g.save();const f=P(cam.x,cam.y,.01);g.translate(CX+(Math.random()-.5)*shake*S,CY+(Math.random()-.5)*shake*S);g.scale(cam.z,cam.z);g.translate(-CX-(f[0]-CX)*(cam.z-1)*1.6,-CY-(f[1]-CY)*(cam.z-1)*1.6);
  g.drawImage(plate,0,0,W,H);
  if(ph=='spot'){const s=Math.min(1,(PAN.R-.035)/(len(aim.x,aim.y)||1)),x=aim.x*s,y=aim.y*s,q=P(x,y,bowl(len(x,y)));g.save();g.strokeStyle='#ffe27a';g.lineWidth=3*S;g.setLineDash([8*S,7*S]);g.lineDashOffset=-pt*30;g.beginPath();g.ellipse(...q,48*S,48*S*TILT,0,0,7);g.stroke();g.restore();g.globalAlpha=.75;drawTop({b:build(TOPS[mine]),x,y,w:0,th:pt,lean:.02,pre:0},mine);g.globalAlpha=1}
  if(w)for(const t of[...w.T].filter(t=>t.live||t.dead||t.gone).sort((a,b)=>a.y-b.y))drawTop(t,w.T.indexOf(t)?his:mine);
  drawSparks();g.restore();
  if(ph=='grab'||ph=='count'||ph=='go')launcher();
  if(ph!='pick'){text(`나  ${mine}`,CX-88*S,30*S,21,TOPS[mine].hi,'right');text(`${sc[0]} : ${sc[1]}`,CX,30*S,38);text(`${his}  덕배`,CX+88*S,30*S,21,TOPS[his].hi,'left');if(ph=='spot')text('3점 먼저',CX,62*S,14)}
  if(say){const x=CX+215*S,y=70*S;g.font=`700 ${19*S}px "Malgun Gothic"`;const ww=g.measureText(say.s).width+30*S;g.fillStyle='#fffdf5';g.strokeStyle='#2a2622';g.lineWidth=2.5*S;rr(x,y-19*S,ww,38*S,15*S);g.fill();g.stroke();g.fillStyle='#2a2622';g.textAlign='left';g.textBaseline='middle';g.fillText(say.s,x+15*S,y+1)}
  if(ph=='pick'){g.fillStyle='rgba(16,16,14,.62)';g.fillRect(0,0,W,H);text('팽이 고르기',CX,CY-205*S,46);for(const k of cards()){const o=TOPS[k.n],hv=M.x>k.x&&M.x<k.x+k.w&&M.y>k.y&&M.y<k.y+k.h;g.fillStyle=hv?'#fff6dc':'#ece4d0';g.strokeStyle=hv?'#ffb72e':'#5b5145';g.lineWidth=(hv?6:3)*S;rr(k.x,k.y-(hv?6*S:0),k.w,k.h,14*S);g.fill();g.stroke();const cy=k.y-(hv?6*S:0);drawTop({b:build(o),x:0,y:0,w:hv?60:0,th:hv?performance.now()/260:.4,lean:.16,pre:1.7},k.n,1.45,[k.x+k.w/2,cy+96*S]);g.fillStyle='#2a2622';g.textAlign='center';g.textBaseline='middle';g.font=`800 ${26*S}px "Malgun Gothic"`;g.fillText(k.n,k.x+k.w/2,cy+168*S);g.font=`600 ${14.5*S}px "Malgun Gothic"`;o.say.split('. ').forEach((s,i)=>g.fillText(s,k.x+k.w/2,cy+(196+i*21)*S))}}
  if(ph=='spot')text('떨어뜨릴 자리를 누름',CX,H-34*S,24);
  if(ph=='grab'){text('고리를 누른 채 기다렸다가, "쏴!"에 아래로 확 당김',CX,H-60*S,24);text('똑바로, 끝까지 빠르게',CX,H-28*S,20,'#ffe27a')}
  if(ph=='count'){const f=pt/.5%1;text(['하나','둘','셋'][Math.min(2,Math.max(0,cnt))],CX+210*S,HY()+40*S,74*(1.15-.15*f))}
  if(ph=='go'&&pt<.8)text('쏴!',CX+210*S,HY()+40*S,96,'#ffe27a');
  if(note){const a=clamp(note.t*4,0,1),y=ph=='fight'?122*S:H*.62;g.globalAlpha=a;if(note.n!=null){text(note.n,CX-10*S,y,64,note.c,'right');text(note.s,CX+8*S,y+6*S,28,note.c,'left')}else text(note.s,CX+(ph=='grab'?230*S:0),y,34,note.c);g.globalAlpha=1}
  if((ph=='end'||ph=='match')&&res){text(ph=='match'?(res.win?'졌다':'이겼다!'):res.win?`덕배 ${res.p}점`:`${res.p}점!`,CX,ph=='match'?CY-60*S:118*S,ph=='match'?80:54,res.win?TOPS[his].hi:'#ffe27a');text(`${res.win?'내':'덕배'} 팽이 ${res.why}`,CX,ph=='match'?CY-4*S:164*S,22);text(`당긴 힘   나 ${Math.round(powr[0]*100)}    덕배 ${Math.round(powr[1]*100)}`,CX,ph=='match'?CY+30*S:194*S,18);
    if(ph=='match'){if(streak>1)text(`${streak}번 내리 이김`,CX,CY+62*S,20);text('누르면 한 판 더',CX,CY+108*S,30,'#ffe27a')}}}
let lt=0;function loop(t){const dt=Math.min(.04,(t-lt)/1000||0);lt=t;tick(dt);draw();requestAnimationFrame(loop)}
fit();requestAnimationFrame(loop);
