// 악기 소리를 셈으로 빚는다. 녹음 파일은 하나도 쓰지 않는다
import{rng,clamp}from'./base.js';
export const SR=32000;const TA=Math.PI*2,hz=m=>440*Math.pow(2,(m-69)/12);
/* 걸러내기 */
export function bq(type,f,q,g=0,sr=SR){const w=TA*Math.min(f,sr*.45)/sr,c=Math.cos(w),s=Math.sin(w),a=s/(2*q),A=Math.pow(10,g/40);let b0,b1,b2,a0,a1,a2;if(type==='lp'){b0=(1-c)/2;b1=1-c;b2=b0;a0=1+a;a1=-2*c;a2=1-a}else if(type==='hp'){b0=(1+c)/2;b1=-(1+c);b2=b0;a0=1+a;a1=-2*c;a2=1-a}else if(type==='bp'){b0=a;b1=0;b2=-a;a0=1+a;a1=-2*c;a2=1-a}else{b0=1+a*A;b1=-2*c;b2=1-a*A;a0=1+a/A;a1=-2*c;a2=1-a/A}let x1=0,x2=0,y1=0,y2=0;b0/=a0;b1/=a0;b2/=a0;a1/=a0;a2/=a0;return x=>{const y=b0*x+b1*x1+b2*x2-a1*y1-a2*y2;x2=x1;x1=x;y2=y1;y1=y;return y}}
const run=(d,...F)=>{for(let i=0;i<d.length;i++){let v=d[i];for(const f of F)v=f(v);d[i]=v}return d};
const norm=(d,p=.9)=>{let m=0;for(const v of d)m=Math.max(m,Math.abs(v));if(m>0){m=p/m;for(let i=0;i<d.length;i++)d[i]*=m}return d};
const tail=(d,s=.04)=>{const n=Math.min(d.length,s*SR|0);for(let i=0;i<n;i++)d[d.length-1-i]*=i/n;return d};
/* 뜯는 줄 */
function pluck(m,dur,o){const f=hz(m),n=dur*SR|0,out=new Float32Array(n),b=o.damp,N=SR/f-b,L=Math.floor(N-.3),fr=N-L,a=(1-fr)/(1+fr),g=Math.pow(10,-3/(f*(o.t60*Math.pow(220/f,.42)))),buf=new Float32Array(L+1),r=rng(m*7+3),p=o.pick;let mean=0,ln=0;for(let i=0;i<=L;i++){const x=(i+.5)/N,t=x<p?x/p:(1-x)/(1-p),t2=x+1/N,tt=t2<p?t2/p:(1-t2)/(1-p);ln+=((r()*2-1)-ln)*.55;buf[i]=t*(1-o.br)+(tt-t)*N*.22*o.br+ln*o.nz;mean+=buf[i]}mean/=L+1;for(let i=0;i<=L;i++)buf[i]-=mean;
  let k=0,x1=0,ax=0,ay=0;for(let i=0;i<n;i++){const j=(k+1)%(L+1),v=buf[j];out[i]=v;const lp=(1-b)*v+b*x1;x1=v;const y=a*lp+ax-a*ay;ax=lp;ay=y;buf[k]=y*g;k=j}
  run(out,bq('hp',f*.5,.7),...(o.body||[]).map(([F,q,G])=>bq('pk',F,q,G)),bq('lp',o.top||9000,.7));const at=o.at||.0015;for(let i=0;i<at*SR;i++)out[i]*=i/(at*SR);return tail(norm(out),.25)}
/* 두드리는 막대와 종: 배음마다 따로 사그라진다 */
function bar(m,dur,P,o={}){const f=hz(m),n=dur*SR|0,out=new Float32Array(n),r=rng(m);for(const[k,a,t]of P){const w=TA*f*k/SR;if(w>2.6)continue;const c=2*Math.cos(w),d=Math.pow(10,-3/(t*Math.pow(520/f,.35)*SR));let y1=0,y2=-Math.sin(w)*a,e=1;for(let i=0;i<n;i++){const y=c*y1-y2;y2=y1;y1=y;out[i]+=y*e;e*=d}}const h=bq('bp',o.cf||2600,1.1);let e=o.click??.12;for(let i=0;i<.03*SR;i++){out[i]+=h(r()*2-1)*e;e*=.992}const at=(o.at||.0012)*SR;for(let i=0;i<at;i++)out[i]*=i/at;return tail(norm(out),.15)}
/* 솜망치 피아노 */
function piano(m,dur){const f=hz(m),n=dur*SR|0,out=new Float32Array(n),r=rng(m*3),B=.00035*Math.pow(f/261,1.1),T=5.2*Math.pow(261/f,.5);for(let k=1;k<=18;k++){const F=k*f*Math.sqrt(1+B*k*k);if(F>9000)break;const a=Math.exp(-k*.27*Math.pow(f/262,.28))*(.35+Math.abs(Math.sin(k*Math.PI*.121)))/Math.pow(k,.15);for(const[dt,s,ta]of[[-.00028,.62,.30],[.00031,.38,1]]){const w=TA*F*(1+dt)/SR,c=2*Math.cos(w),t=T*ta/(1+.32*(k-1)),d=Math.pow(10,-3/(t*SR)),ph=r()*TA;let y1=Math.sin(ph-w)*a*s,y2=Math.sin(ph-2*w)*a*s,e=1;for(let i=0;i<n;i++){const y=c*y1-y2;y2=y1;y1=y;out[i]+=y*e;e*=d}}}
  const l=bq('lp',260,.8);let e=.9;for(let i=0;i<.06*SR;i++){out[i]+=l(r()*2-1)*e*.5;e*=.9975}const at=.007*SR;for(let i=0;i<at;i++){const x=i/at;out[i]*=x*x*(3-2*x)}return tail(norm(out),.5)}
/* 길게 우는 소리: 한 주기 모양을 여러 사람이 조금씩 다르게 돌린다 */
function sustain(m,dur,o){const f=hz(m),n=dur*SR|0,out=new Float32Array(n),K=2048,tb=new Float32Array(K+1),r=rng(m*11+(o.seed||0)),nh=Math.min(o.nh||40,Math.floor(SR*.44/f));for(let k=1;k<=nh;k++){const a=o.h(k,f);if(!a)continue;const ph=o.ph?r()*TA:0;for(let i=0;i<K;i++)tb[i]+=Math.sin(TA*k*i/K+ph)*a}tb[K]=tb[0];
  const V=o.v||[0];for(const c of V){let p=r()*K;const vr=(o.vr||5.2)*(.94+r()*.12),vd=(o.vd||0)*(.8+r()*.4),vp=r()*TA,on=(o.on||.25)+r()*.08,w0=f*K/SR*Math.pow(2,c/1200),dr=r()*TA;for(let i=0;i<n;i++){const t=i/SR,ve=clamp((t-on)/.5),cent=Math.sin(TA*vr*t+vp)*vd*ve+(o.sc||0)*Math.exp(-t/.05)+Math.sin(TA*.31*t+dr)*(o.drift||1.5);p+=w0*(1+cent*.00057779);if(p>=K)p-=K;const j=p|0;out[i]+=(tb[j]+(tb[j+1]-tb[j])*(p-j))*(1+Math.sin(TA*vr*t+vp)*(o.trem||0)*ve)}}
  if(o.fm){const F=o.fm.map(([a,q,g])=>[bq('bp',a,q),g]),dy=o.dry??.15;for(let i=0;i<n;i++){const x=out[i];let y=x*dy;for(const[b,g]of F)y+=b(x)*g;out[i]=y}}if(o.eq)run(out,...o.eq.map(([a,q,g])=>bq('pk',a,q,g)));if(o.lp)run(out,bq('lp',o.lp,.6));norm(out);
  if(o.air){const b1=bq('bp',o.airf?.(f)||f*2,.8),b2=bq('hp',500,.7);for(let i=0;i<n;i++){const t=i/SR;out[i]+=b2(b1(r()*2-1))*o.air*(1+(o.chiff||0)*Math.exp(-t/.035))}}
  const at=o.at||.08;for(let i=0;i<n;i++){const t=i/SR,x=clamp(t/at),e=x*x*(3-2*x);out[i]*=e*(o.sw?(.84+.16*clamp((t-.1)/.7)):1)}return tail(norm(out),.3)}
const VO=[[350,4.5,1.5],[720,5,1.05],[2500,7,.24],[3300,8,.11]],VA=[[720,5,1.4],[1120,6,.95],[2650,7,.30],[3400,8,.14]];
/* 악기 이름 → 바탕음들과 만드는 법 */
export const KIT={
 harp:{r:[41,47,53,59,65,71,77,83,89],f:m=>pluck(m,2.5,{t60:3.4,damp:.17,pick:.27,br:.5,nz:.06,body:[[190,1.2,3],[420,1.4,2],[3200,1,3]],top:12000})},
 gaya:{r:[45,52,59,66,73,80],f:m=>pluck(m,2.2,{t60:2.4,damp:.17,pick:.13,br:.62,nz:.10,body:[[260,1.6,4],[620,1.8,3],[1500,1.5,2]],top:7600})},
 guitar:{r:[40,46,52,58,64,70,76],f:m=>pluck(m,2.1,{t60:2.3,damp:.2,pick:.18,br:.5,nz:.08,body:[[108,1.6,5],[215,1.8,3.5],[2800,1.1,4]],top:10500})},
 bass:{r:[31,36,41,46],f:m=>pluck(m,2.4,{t60:1.9,damp:.42,pick:.3,br:.12,nz:.05,body:[[75,1,4],[160,1.4,3]],top:2400,at:.004})},
 piano:{r:[40,47,54,61,68,75,82,89],f:m=>piano(m,3.4)},
 flute:{r:[60,66,72,78,84,90],f:m=>sustain(m,3.4,{h:k=>[0,1,.40,.26,.12,.07,.035,.02,.012][k]||0,nh:8,vd:13,vr:5,on:.28,trem:.05,air:.085,chiff:3,airf:f=>f*3.2+900,at:.05,sc:-22,sw:1,lp:11000})},
 string:{r:[50,55,60,65,70,75,80],f:m=>sustain(m,3.6,{h:(k,f)=>Math.pow(k,-1.05)*(k===1?.8:1),nh:36,vd:15,vr:5.5,on:.18,trem:.03,sc:-26,at:.075,sw:1,air:.012,airf:()=>3200,eq:[[290,2.2,5],[520,2.4,4],[1150,2,3],[2700,1.4,5],[5200,1,1]],lp:10500})},
 celesta:{r:[72,79,86,93,99],f:m=>bar(m,2.3,[[1,1,2.6],[2.002,.10,1.2],[2.76,.30,.8],[5.4,.17,.34],[8.93,.07,.13]],{click:.12,cf:3400})},
 marimba:{r:[52,59,66,73,80,87],f:m=>bar(m,1.3,[[1,1,1.25],[3.93,.34,.36],[9.2,.13,.1]],{click:.24,cf:1500,at:.002})},
 reed:{r:[52,58,64,70,76,82],f:m=>sustain(m,3.4,{h:k=>Math.pow(k,-.82)*(k%2?1:.62),nh:26,v:[-5,6],drift:.6,at:.045,ph:1,eq:[[620,1.5,3],[1500,1.4,2.5],[3000,1.2,2]],lp:8500})},
 voice:{r:[55,61,67,73,79,85],f:m=>sustain(m,3.6,{h:k=>Math.pow(k,-1.12),nh:44,v:[-7,4,9],vd:19,vr:5.1,on:.22,at:.13,sc:-30,air:.035,airf:()=>3600,fm:m>72?VA:VO,dry:.34,sw:1,lp:7500})},
 pad:{r:[50,56,62,68,74],f:m=>sustain(m,4.4,{h:k=>Math.pow(k,-1.38),nh:28,v:[-9,-3,4,10],vd:7,vr:4.6,on:.4,at:.55,ph:1,drift:4,eq:[[360,1,1.5],[3000,.8,3]],lp:4600,sw:1})}};
/* 북과 흔들이 */
export function drums(){const r=rng(99),mk=(d,f)=>{const n=d*SR|0,o=new Float32Array(n);f(o,n);return tail(norm(o),.02)};const skin=(o,n,f0,f1,tp,t60,nz,nf)=>{let p=0;const l=bq('lp',nf,.8);for(let i=0;i<n;i++){const t=i/SR,f=f1+(f0-f1)*Math.exp(-t/tp);p+=TA*f/SR;const e=Math.pow(10,-3*t/t60);o[i]=Math.sin(p)*e+Math.sin(p*1.593)*.32*Math.pow(10,-3*t/(t60*.45))+Math.sin(p*2.296)*.13*Math.pow(10,-3*t/(t60*.25))+l(r()*2-1)*nz*Math.exp(-t/.018)}const a=.0012*SR;for(let i=0;i<a;i++)o[i]*=i/a};
  const ns=(o,n,type,f,q,t)=>{const h=bq(type,f,q);for(let i=0;i<n;i++)o[i]=h(r()*2-1)*Math.exp(-i/SR/t)};
  return[mk(1.1,(o,n)=>skin(o,n,112,63,.035,1.05,.75,520)),mk(.7,(o,n)=>skin(o,n,190,128,.03,.55,.6,900)),mk(.22,(o,n)=>{ns(o,n,'bp',1900,1.3,.022);for(let i=0;i<n;i++)o[i]=o[i]*1.6+Math.sin(TA*430*i/SR)*Math.exp(-i/SR/.018)*.5}),mk(.16,(o,n)=>{ns(o,n,'hp',5200,.8,.032);const a=.012*SR;for(let i=0;i<a;i++)o[i]*=i/a}),mk(.3,(o,n)=>{const h=bq('bp',1350,1.1);for(let i=0;i<n;i++){const t=i/SR;let e=0;for(const d of[0,.011,.021])if(t>=d)e=Math.max(e,Math.exp(-(t-d)/.008));e=Math.max(e,t>.021?Math.exp(-(t-.021)/.05)*.7:0);o[i]=h(r()*2-1)*e}}),mk(.55,(o,n)=>skin(o,n,300,215,.022,.42,.45,1500))]}
/* 울림: 높은 소리가 먼저 사그라지는 방 */
export function hall(sec=3.1,seed=5){const n=sec*SR|0,out=[];for(let c=0;c<2;c++){const r=rng(seed+c*31),d=new Float32Array(n),B=[[bq('lp',320,.7),sec*.95,1],[bq('bp',800,.5),sec*.86,1],[bq('bp',2100,.5),sec*.68,1.15],[bq('hp',3800,.7),sec*.42,.95]],pre=.021*SR|0;for(let i=pre;i<n;i++){const t=(i-pre)/SR,x=r()*2-1;let y=0;for(const[f,T,g]of B)y+=f(x)*g*Math.pow(10,-3*t/T);d[i]=y*Math.min(1,t/.012)}for(const[t,g]of[[.013,.5],[.019,.42],[.027,.36],[.037,.3],[.049,.22]])d[(t+c*.0023+r()*.001)*SR|0]+=g*(r()<.5?-1:1)*2.2;let e=0;for(const v of d)e+=v*v;e=1/Math.sqrt(e);for(let i=0;i<n;i++)d[i]*=e;out.push(d)}return out}
/* 파트가 쓰는 악기와 크기 */
export const PART=[{k:'harp',g:.36,p:-.34,w:.34},{k:'flute',g:.40,p:.08,w:.46},{k:'string',g:.27,p:.32,w:.42},{k:'celesta',g:.22,p:-.16,w:.5},{k:'drum',g:.52,p:0,w:.16},{k:'reed',g:.15,p:.24,w:.3},{k:'guitar',g:.34,p:-.22,w:.24},{k:'voice',g:.26,p:0,w:.55}];
export const LEAD={reed:['reed',.24],flute:['flute',.36],piano:['piano',.46],string:['string',.30],marimba:['marimba',.44],celesta:['celesta',.34]};
