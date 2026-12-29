// ───────── 부품이랑 물리 (화면은 하나도 모름. 유니티로 옮길 땐 이 파일만) ─────────
// 단위는 미터, 킬로그램, 초. 팽이는 날 + 쇠 원판 + 촉. 나중에 튜닝은 여기 줄만 늘리면 됨
const RINGS={ // R 반지름, h 날 높이, n 날 수, f 앞면이 차지하는 몫(작을수록 가파르고 확 걸림), m 무게, mu 미끄럼, kk 때리고 나서 저도 밀리는 몫, pw 상대를 미는 몫
  세날:{R:.0222,h:.0030,n:3,f:.16,m:.0045,mu:.22,kk:0.691,pw:1.4}, 깃날:{R:.0226,h:.0022,n:4,f:.30,m:.0042,mu:.20,kk:0.691,pw:1.225},
  발톱날:{R:.0222,h:.0018,n:6,f:.34,m:.0042,mu:.18,kk:0.88,pw:0.969}, 방패날:{R:.0236,h:.0006,n:8,f:.5,m:.0052,mu:.12,kk:0.989,pw:0.747}};
const DISKS={ // k는 무게가 가운데서 얼마나 멀리 있나
  얇은쇠:{m:.0127,k:.0175}, 넓은쇠:{m:.0145,k:.0186}, 무거운쇠:{m:.0170,k:.0160}, 구슬쇠:{m:.0205,k:.0168}};
const TIPS={ // r 바닥에 닿는 반지름, mu 바닥 미끄럼, st 흔들려도 버티는 정도, wr 닳아서 힘 빠지는 몫
  고무촉:{r:.0034,mu:.36,st:.9,m:.0085,wr:0.454}, 납작촉:{r:.0033,mu:.22,st:1,m:.0085,wr:0.625}, 둥근촉:{r:.0019,mu:.20,st:1.05,m:.0085,wr:0.678}, 뾰족촉:{r:.0010,mu:.20,st:.95,m:.0085,wr:.95}, 구슬촉:{r:.0016,mu:.15,st:1.2,m:.0095,wr:0.82}};
const TOPS={
  청룡:{ring:'세날',disk:'얇은쇠',tip:'고무촉',col:'#3f8ff0',hi:'#bfe2ff',say:'빠르고 사나움. 대신 고무라 금방 죽음'},
  주작:{ring:'깃날',disk:'넓은쇠',tip:'납작촉',col:'#e0442e',hi:'#ffd0a0',say:'판을 크게 돌면서 때림'},
  백호:{ring:'발톱날',disk:'넓은쇠',tip:'둥근촉',col:'#e9e4d6',hi:'#ffffff',say:'무난함. 슬슬 돌면서 오래 버팀'},
  현무:{ring:'방패날',disk:'구슬쇠',tip:'구슬촉',col:'#2f8f5b',hi:'#bff0cf',say:'무거워서 안 밀림. 가만히 있다 이김'}};
function build(o){const a=RINGS[o.ring],d=DISKS[o.disk],t=TIPS[o.tip],m=a.m+d.m+t.m;return{a,d,t,m,I:a.m*.0195**2+d.m*d.k**2+t.m*.0085**2,o}}
const PAN={R:.150,deep:.031,lip:.013,gap:3,gw:.34};
const Q={G:9.8,DT:1/3000,WMAX:560,WDIE:78,BITE:0.771,E:.38,OUT:0.634,FADE:.62,DRAG:.3,BASE:11.236,PULL:1.433,GY:.6,OK:.2}; // WMAX: 제일 세게 당겼을 때 1초에 도는 각도(라디안)
function rng(s){return()=>{s|=0;s=s+0x6D2B79F5|0;let t=Math.imul(s^s>>>15,1|s);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296}}
const len=Math.hypot,clamp=(v,a,b)=>v<a?a:v>b?b:v,TAU=Math.PI*2;
function prof(a,ph){let p=ph/TAU*a.n;p-=Math.floor(p);const w=TAU/a.n;return p<1-a.f?[a.R+a.h*p/(1-a.f),a.h/((1-a.f)*w)]:[a.R+a.h*(1-p)/a.f,-a.h/(a.f*w)]}
function arena(seed){const r=rng(seed);return{rnd:r,a:r()*TAU,t:0,T:[],hits:[],over:null,n:0,idle:0}}
// 쏘기: 어디에(x,y), 세기 pw 0~1, 삐뚤어진 정도 tilt 0~1, 쏠린 쪽 dir, 몇 초 늦게
function shoot(w,top,x,y,pw,tilt,dir,wait){const b=build(top);w.T.push({b,x,y,vx:Math.cos(dir)*(.10+.35*tilt),vy:Math.sin(dir)*(.10+.35*tilt),w:Q.WMAX*(.30+.70*pw),th:w.rnd()*TAU,lean:.03+.30*tilt,pre:w.rnd()*TAU,ps:w.rnd()*TAU,wait,live:false,dead:false,gone:false})}
function gate(w,ang){let q=((ang-w.a)/TAU*PAN.gap%1+1)%1;q=Math.min(q,1-q)*TAU/PAN.gap;return q<PAN.gw}
function step(w){
  const{G,DT}=Q;w.t+=DT;w.idle+=DT;
  for(const t of w.T){if(t.gone||t.dead||w.t<t.wait)continue;t.live=true;const b=t.b,r=len(t.x,t.y)||1e-6,nx=t.x/r,ny=t.y/r,k=clamp(t.w/Q.WMAX,0,1),v=len(t.vx,t.vy);
    const sl=2*PAN.deep*r/(PAN.R*PAN.R),mg=b.t.mu*G;
    let ax=-nx*G*sl,ay=-ny*G*sl;                                   // 오목한 판을 타고 내려옴
    const o=w.T[1-w.T.indexOf(t)];if(o&&o.live&&w.idle>.5){const ox=o.x-t.x,oy=o.y-t.y,od=len(ox,oy)||1,pl=Math.min(Q.PULL,(w.idle-.5)*Q.PULL)*(b.t.r/.0033)**.5;ax+=ox/od*pl;ay+=oy/od*pl} // 한참 안 부딪히면 슬슬 끌려감
    const roll=t.w*b.t.r,edge=clamp(sl*3.1+t.lean*1.5,0,1);         // 촉 모서리가 바닥을 긁으며 옆으로 달림
    if(roll>.01){const s=mg*edge*Math.max(0,1-v/roll);t.ps+=(4.6+2.2*k)*DT;const wv=1.25*Math.sin(t.ps),cs=Math.cos(wv)*s,sn=Math.sin(wv)*s;ax+=-ny*cs-nx*sn;ay+=nx*cs-ny*sn;
      const lx=Math.cos(t.pre),ly=Math.sin(t.pre),q=mg*clamp(t.lean*1.2,0,.6)*Math.max(0,1-v/roll);ax+=-ly*q;ay+=lx*q}
    const dr=mg*v/(roll+v+.02)*Q.DRAG;if(v>1e-5){ax-=t.vx/v*dr;ay-=t.vy/v*dr}
    t.vx+=ax*DT;t.vy+=ay*DT;t.x+=t.vx*DT;t.y+=t.vy*DT;t.th+=t.w*DT;
    // 힘 빠짐: 촉이 비비는 것 + 바람 + 기울어서 끌리는 것
    const scr=Math.max(0,t.lean-.42)*96;t.w-=Q.FADE*(b.t.mu*b.m*G*b.t.r*b.t.wr/b.I+1.5e-5*t.w*t.w*(b.a.R/.022)**2+Q.BASE+scr)*DT;
    // 휘청임: 느려질수록 고개가 돌고 커짐
    const st=b.t.st*(b.I/8e-6)**.35,want=.022+.75*Math.pow(clamp(1-t.w/(215/st),0,1),2.1);t.lean+=(want-t.lean)*DT*(t.lean>want?1.1+2.4*k:1.6);t.pre+=(7+22*(1-k)**2)*DT;
    if(t.w<Q.WDIE){t.dead=true;t.live=false;if(!w.over)w.over={lose:w.T.indexOf(t),out:false};continue}
    const m=len(t.x,t.y),L=PAN.R-b.a.R*.45;if(m>L){const ux=t.x/m,uy=t.y/m,vo=t.vx*ux+t.vy*uy,open=gate(w,Math.atan2(t.y,t.x));
      if(m<PAN.R+.004&&(open?vo<Q.OUT*(1-Q.OK+2*Q.OK*k):vo<1.45)){if(vo>0){t.x=ux*L;t.y=uy*L;const e=open?1.15:1.42;t.vx-=ux*vo*e;t.vy-=uy*vo*e;t.w-=vo*7;if(vo>.16)w.hits.push({k:'rim',x:ux*PAN.R,y:uy*PAN.R,p:vo,tx:uy,ty:-ux})}}
      else if(m>PAN.R+.012){t.gone=true;t.live=false;if(!w.over)w.over={lose:w.T.indexOf(t),out:true}}}
  }
  const[a,b]=w.T;if(!a||!b||!a.live||!b.live)return;let nx=b.x-a.x,ny=b.y-a.y;const d=len(nx,ny);if(d>.056||d<1e-6)return;nx/=d;ny/=d;
  const an=Math.atan2(ny,nx),[ra,sa]=prof(a.b.a,an-a.th),[rb,sb]=prof(b.b.a,an+Math.PI-b.th),pen=ra+rb-d;if(pen<=0)return;
  // 맞닿은 자리에서 주고받음. 날 앞면이 걸리면 도는 힘이 미는 힘으로 바뀜
  const tx=-ny,ty=nx,q=-(sa/ra+sb/rb)/2,ql=len(1,q),N=[(nx+tx*q)/ql,(ny+ty*q)/ql],T=[-N[1],N[0]],nt=q/ql,tt=1/ql;
  const wr=a.w*ra+b.w*rb,rx=a.vx-b.vx+wr*tx,ry=a.vy-b.vy+wr*ty,vn=rx*N[0]+ry*N[1],vt=rx*T[0]+ry*T[1],A=a.b,B=b.b;
  const push=pen/(1/A.m+1/B.m)*.5;a.x-=nx*push/A.m;a.y-=ny*push/A.m;b.x+=nx*push/B.m;b.y+=ny*push/B.m;
  if(vn<=0)return;
  const Kn=1/A.m+1/B.m+(ra*nt)**2/A.I+(rb*nt)**2/B.I,Kt=1/A.m+1/B.m+(ra*tt)**2/A.I+(rb*tt)**2/B.I;
  const jn=(1+Q.E)*vn/Kn*Q.BITE,mu=(A.a.mu+B.a.mu)/2,jt=clamp(vt/Kt,-mu*jn,mu*jn),jx=N[0]*jn+T[0]*jt,jy=N[1]*jn+T[1]*jt;
  const gy=Math.pow(clamp(a.w/b.w,.3,3.3),Q.GY),fa=A.a.kk*B.a.pw/gy,fb=B.a.kk*A.a.pw*gy; // 많이 도는 쪽이 덜 밀림
  a.vx-=jx/A.m*fa;a.vy-=jy/A.m*fa;b.vx+=jx/B.m*fb;b.vy+=jy/B.m*fb;w.idle=0;const jq=jn*nt+jt*tt;a.w-=jq*ra/A.I*fa;b.w-=jq*rb/B.I*fb;
  const p=len(jx,jy)/.03;for(const t of w.T){const s=len(t.vx,t.vy);if(s>1.9){t.vx*=1.9/s;t.vy*=1.9/s}t.lean=Math.min(.6,t.lean+p*.10/t.b.t.st*(.03/t.b.m))}
  w.n++;w.hits.push({k:'hit',x:a.x+nx*ra,y:a.y+ny*ra,p,tx:T[0]*Math.sign(vt||1),ty:T[1]*Math.sign(vt||1)});
}
// 덕배 손. 솜씨 0~1
function hisPull(lv,r){const g=(r()+r()+r())/3;return{pw:clamp(.50+.36*lv+(g-.5)*.42,.2,1),tilt:clamp((r()*.5)*(1-.8*lv),0,1),dir:r()*TAU,wait:.02+r()*.16}}
const SPOT={청룡:.085,주작:.10,백호:.055,현무:.02};
// 화면 없이 붙여 보기
function duel(A,B,pa,pb,seed){const w=arena(seed),r=w.rnd,s1=r()*TAU;shoot(w,TOPS[A],Math.cos(s1)*SPOT[A],Math.sin(s1)*SPOT[A],pa,.05*r(),r()*TAU,0);const s2=s1+Math.PI+(r()-.5);shoot(w,TOPS[B],Math.cos(s2)*SPOT[B],Math.sin(s2)*SPOT[B],pb,.05*r(),r()*TAU,.05*r());let mx=0;while(!w.over&&w.t<90){step(w);if(w.hits.length>40){for(const h of w.hits)if(h.k=='hit')mx=Math.max(mx,h.p);w.hits.length=0}}for(const h of w.hits)if(h.k=='hit')mx=Math.max(mx,h.p);return{win:w.over?1-w.over.lose:-1,t:w.t,n:w.n,out:w.over&&w.over.out,mx}}
function lab(A,B,pa,pb,n=40){let W=0,t=0,h=0,o=0,mx=0;for(let i=0;i<n;i++){const q=duel(A,B,pa,pb,i*7919+3);if(q.win==0)W++;t+=q.t;h+=q.n;if(q.out)o++;mx+=q.mx}return`${A} ${pa} : ${B} ${pb}  이김 ${Math.round(W/n*100)}%  ${(t/n).toFixed(1)}초  부딪힘 ${(h/n).toFixed(0)}  밖으로 ${Math.round(o/n*100)}%  센것 ${(mx/n).toFixed(2)}`}
