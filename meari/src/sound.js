// 소리 엔진. 섬의 노래는 늘 흐르고, 되찾은 음만 들리며, 곁에 있는 사람의 연주가 그 위에 얹힌다
import{SONGS,compile,BAR,FORM,WHALE_N}from'./song.js';import{KIT,FX,SR,drums,hall,PART,LEAD}from'./tone.js';import{now}from'./clock.js';import{clamp,smooth,lerp}from'./base.js';
const RING=new Set(['harp','guitar','celesta','marimba','piano','bass','gaya']);
export const PARTN=['하프','피리','해금','종','북','손풍금','기타','노래새'];
export const SC=SONGS.map(compile);
/* 마디별로 미리 나눠 둔다 */
const cut=(L,div)=>{const o=Array.from({length:FORM},()=>[]);for(const n of L)o[Math.floor(n[0]/div)%FORM].push(n);return o};
for(const c of SC){c.B={mel:cut(c.mel.map((n,i)=>[n[0],n[1],n[2],n[3],i]),c.div),pad:cut(c.pad,c.div),bass:cut(c.bass,c.div),P:c.P.map(p=>cut(p,c.div))}}
const WB=cut(WHALE_N.map(n=>[n[0]+16*16,n[1],n[2],.8]),16);
/* 겹치는 배경: 이름, 악기 파트, 되찾은 정도가 이만큼이면 들린다 */
const LAY={pad:[0,.19,0],bass:[.03,.34,0],arp:[.10,.22,-.3],gt:[.30,.18,-.2],cnt:[.45,.16,.3],drum:[.55,.26,0],bell:[.65,.13,-.15],ac:[.75,.085,.25],vox:[.9,.14,0]};
export class Sound{
  constructor(){this.K={};this.F={};this.D=null;this.on=false;this.vol={all:.9,mus:.85,fx:.8};this.cur=0;this.want=0;this.oct=null;this.st={full:0,own:null,extra:null,live:0,calm:0,height:0,speed:0,sea:0,night:0,under:0,lift:0,whale:0};this.vo=new Map();this.pos=null;this.me={on:false,ins:1,q:.7};this.lat=0;this.todo=this.make();this.done=false}
  /* 악기 소리 만들기. 부를 때마다 음 하나씩 */
  *make(){const buf=d=>{const b=new AudioBuffer({numberOfChannels:1,length:d.length,sampleRate:SR});b.copyToChannel(d,0);return b};const T0=['pad','harp','bass','reed','celesta'],T1=['flute','guitar','marimba','piano','string','voice'],F0=['wave','wind','st_wood','st_grass','st_stone','puff','gull'],nT=T0.concat(T1).reduce((a,k)=>a+KIT[k].r.length,0),nF=Object.keys(FX).length;let n=0;const tot=nT+nF+2;
    this.D=drums().map(buf);yield++n/tot;const h=hall();this.ir=new AudioBuffer({numberOfChannels:2,length:h[0].length,sampleRate:SR});this.ir.copyToChannel(h[0],0);this.ir.copyToChannel(h[1],1);yield++n/tot;
    for(const k of F0){this.F[k]=buf(FX[k]());yield++n/tot}const go=function*(k){const L=this.K[k]=[];for(const m of KIT[k].r){L.push([m,buf(KIT[k].f(m))]);yield++n/tot}}.bind(this);for(const k of T0)yield*go(k);this.core=true;for(const k of T1)yield*go(k);for(const k in FX)if(!this.F[k]){this.F[k]=buf(FX[k]());yield++n/tot}this.done=true}
  /* 되도록 뒤에서 만들고, 안 되면 틈틈이 앞에서 */
  work(){return new Promise(ok=>{let w,n=0;const buf=d=>{const b=new AudioBuffer({numberOfChannels:1,length:d.length,sampleRate:SR});b.copyToChannel(d,0);return b},H=[];const bad=()=>{if(this.done)return;try{w&&w.terminate()}catch(e){}this.slow=true;ok(false)};try{w=new Worker(new URL('./tonework.js',import.meta.url),{type:'module'})}catch(e){return bad()}const to=setTimeout(()=>{if(!n)bad()},6000);w.onerror=bad;w.onmessage=e=>{const[k,name,i,d]=e.data;n++;this.pr=n/140;if(k==='D')(this.D=this.D||[])[i]=buf(d);else if(k==='H'){H[i]=d;if(H[0]&&H[1]){this.ir=new AudioBuffer({numberOfChannels:2,length:d.length,sampleRate:SR});this.ir.copyToChannel(H[0],0);this.ir.copyToChannel(H[1],1)}}else if(k==='F')this.F[name]=buf(d);else if(k==='K')(this.K[name]=this.K[name]||[]).push([i,buf(d)]);else if(k==='core'){this.core=true;clearTimeout(to);ok(true)}else if(k==='done'){this.done=true;w.terminate()}}})}
  build(ms=8){if(this.done)return 1;const t=performance.now();do{const r=this.todo.next();if(r.done)return 1;this.pr=r.value}while(performance.now()-t<ms);return this.pr}
  /* 소리는 사람이 누른 뒤에만 켤 수 있다 */
  start(ctx){if(this.x)return this.x.resume?.();const x=this.x=ctx||new(window.AudioContext||window.webkitAudioContext)({latencyHint:'interactive'});const g=(v,to)=>{const n=x.createGain();n.gain.value=v;if(to)n.connect(to);return n};
    this.comp=x.createDynamicsCompressor();this.comp.threshold.value=-13;this.comp.knee.value=12;this.comp.ratio.value=5;this.comp.attack.value=.006;this.comp.release.value=.22;const sh=x.createBiquadFilter();sh.type='highshelf';sh.frequency.value=2500;sh.gain.value=4;this.out=g(this.vol.all,sh);sh.connect(this.comp);this.end=g(.92,x.destination);this.comp.connect(this.end);
    this.lp=x.createBiquadFilter();this.lp.type='lowpass';this.lp.frequency.value=16000;this.lp.Q.value=.4;this.lp.connect(this.out);this.mus=g(this.vol.mus,this.lp);this.fx=g(this.vol.fx,this.out);
    this.rev=x.createConvolver();this.rev.normalize=false;this.verb();this.revIn=g(1,this.rev);this.revOut=g(.95,this.out);this.rev.connect(this.revOut);this.fxw=g(.35,this.revIn);
    this.L={};for(const k in LAY)this.L[k]=this.bus(0,LAY[k][2],{pad:.5,bass:.05,arp:.36,gt:.26,cnt:.45,drum:.16,bell:.5,ac:.3,vox:.55}[k]);this.L.lead=this.bus(1,-.05,.42);this.L.whale=this.bus(0,.1,.6);this.LB=[-.92,-.5,0,.5,.92].map(p=>this.bus(1,p,.75,this.fx));
    this.amb={};for(const[k,f,q]of[['wind',520,.5],['wave',0,0],['water',0,0],['cricket',0,0]]){const e=this.amb[k]={g:g(0,this.fx)};if(f){e.f=x.createBiquadFilter();e.f.type='bandpass';e.f.frequency.value=f;e.f.Q.value=q;e.f.connect(e.g)}}
    this.on=true;this.pos=null}
  /* 잔향은 소리 장치의 빠르기에 맞춰 다시 재어 넣는다. 빠르기가 다르면 브라우저가 받지 않는다 */
  verb(){const I=this.ir,R=this.x.sampleRate;if(!I)return;if(I.sampleRate===R){this.rev.buffer=I;return}const k=I.sampleRate/R,n=Math.floor((I.length-1)/k),b=this.x.createBuffer(2,n,R);for(let c=0;c<2;c++){const s=I.getChannelData(c),d=b.getChannelData(c);for(let i=0;i<n;i++){const p=i*k,j=p|0,f=p-j;d[i]=(s[j]*(1-f)+s[j+1]*f)*k}}this.rev.buffer=b}
  bus(v,p,w,to){const x=this.x,i=x.createGain(),d=x.createStereoPanner(),e=x.createGain();i.gain.value=v;d.pan.value=p;e.gain.value=w;i.connect(d);d.connect(to||this.mus);i.connect(e);e.connect(this.revIn);return{i,d,e,v}}
  set(p,v,k=.25){p.setTargetAtTime(v,this.x.currentTime,k)}
  volume(k,v){this.vol[k]=v;if(!this.x)return;if(k==='all')this.set(this.out.gain,v,.05);if(k==='mus'){this.set(this.mus.gain,v,.05)}if(k==='fx')this.set(this.fx.gain,v,.05)}
  /* 음 하나. t는 소리 시계의 시각 */
  n(k,m,t,d,g,dst,rel=.16){const L=this.K[k];if(!L||!L.length||g<.004)return;let r=L[0];for(const q of L)if(Math.abs(q[0]-m)<Math.abs(r[0]-m))r=q;const x=this.x,s=x.createBufferSource(),e=x.createGain();s.buffer=r[1];s.playbackRate.value=Math.pow(2,(m-r[0])/12);e.gain.setValueAtTime(g,t);e.gain.setTargetAtTime(0,t+d,rel*.34);s.connect(e);e.connect(dst.i||dst);s.start(Math.max(t,x.currentTime));s.stop(t+d+rel*2.4)}
  hit(b,t,g,dst,r=1){if(!b||g<.004)return;const x=this.x,s=x.createBufferSource(),e=x.createGain();s.buffer=b;s.playbackRate.value=r;e.gain.value=g;s.connect(e);e.connect(dst.i||dst);s.start(Math.max(t,x.currentTime));return s}
  /* 박자. 귀에 닿는 때에 맞춘다. 0..1 */
  phase(){const b=(now()-this.lat)/BAR;return{bar:b-Math.floor(b),beat:(b*4)%1,form:this.form(Math.floor(b)),n:Math.floor(b*4)}}
  /* 몇째 마디가 노래의 어디인가. 꿈속에서는 층이 열릴 때 첫 마디부터 돌고(0), 쉴 때는 느린 마디만 돈다(1) */
  form(q){const P=this.st.plan;if(P)for(let i=P.length-1;i>=0;i--)if(q>=P[i][0]){const d=q-P[i][0];return P[i][1]?24+d%8:d%24}return((q%FORM)+FORM)%FORM}
  get song(){return SC[this.cur]}
  chord(t=now()){const c=this.song,b=t/BAR,q=Math.floor(b);return c.at((this.form(q)+b-q)*c.div)}
  /* 지금 화음에 맞는 음. i가 커질수록 높다 */
  tone(i,lo=60){const c=this.chord(),p=c.pcs.slice(0,4),L=[];for(let m=lo;m<lo+40;m++)if(p.includes(m%12))L.push(m);return L[Math.min(L.length-1,Math.max(0,i))]}
  /* 0.1초쯤마다. 앞으로 울릴 음을 미리 걸어 둔다 */
  tick(ct){if(!this.on)return;const x=this.x;if(!ct&&x.state!=='running')return;if(!this.rev.buffer)this.verb();ct=ct??x.currentTime;const w=this.off==null||Math.abs(ct-this.w0()-this.off)>.09;if(w){this.off=ct-this.w0();this.pos=null}else this.off+=(ct-this.w0()-this.off)*.03;this.lat=clamp((x.outputLatency||x.baseLatency||.02),0,.35);
    const a=this.pos??ct+.05,b=ct+(this.ahead||.34);if(b<=a)return;this.pos=b;const A=a-this.off,Z=b-this.off;for(let q=Math.floor(A/BAR);q<=Math.floor(Z/BAR);q++){const t0=q*BAR;if(t0>=A&&t0<Z&&this.want!==this.cur){this.cur=this.want;this.turn?.(this.cur)}this.bar(q,t0,A,Z)}}
  w0(){return this.fake??now()}
  bar(q,t0,A,Z){const S=this.st,c=this.song,f=this.form(q),st=c.step,B=c.B,on=(n)=>{const t=t0+(n[0]-f*c.div)*st;return t>=A&&t<Z?t+this.off:-1},L=this.L;const hum=()=>(Math.random()-.5)*.012;
    for(const n of B.pad[f]){const t=on(n);if(t>=0)this.n('pad',n[2],t,n[1]*st,n[3],L.pad,.8)}
    if(L.bass.v>.01)for(const n of B.bass[f]){const t=on(n);if(t>=0)this.n('bass',n[2],t,n[1]*st,n[3],L.bass,.25)}
    // 선율: 되찾은 음만
    {const[k,g]=LEAD[c.S.lead];for(const n of B.mel[f]){const t=on(n);if(t<0)continue;const own=S.own?S.own(this.cur,n[4]):1,ex=!own&&S.extra?S.extra(this.cur,n[4]):0;if(!own&&!ex){const l=S.lost?S.lost(this.cur,n[4]):null;if(l&&l.v>.02){this.n(k,n[2],t,RING.has(k)?n[1]*st+.9:n[1]*st*.96,g*n[3]*l.v*1.15,this.LB[Math.round((clamp(l.p,-1,1)+1)*2)],.5);this.sung?.(this.cur,n[4],t-ct0(this),3)}continue}this.n(k,n[2],t+hum(),RING.has(k)?n[1]*st+.6:n[1]*st*.96,g*n[3]*(own?1:.75),L.lead,.22);this.sung?.(this.cur,n[4],t-ct0(this),own?1:2)}}
    const bg=(name,p,mul=1)=>{if(L[name].v<.01)return;const P=PART[p];if(p===4){for(const n of B.P[4][f]){const t=on(n);if(t>=0)this.hit(this.D[n[2]],t,n[3]*1.9,L[name])}return}const r=RING.has(P.k);for(const n of B.P[p][f]){const t=on(n);if(t>=0)this.n(P.k,n[2],t+hum(),r?n[1]*st+.7:n[1]*st*.97,n[3]*1.5*mul,L[name],.18)}};
    bg('arp',0);bg('gt',6);bg('cnt',2);bg('drum',4);bg('bell',3);bg('ac',5);bg('vox',7);
    if(L.whale.v>.01&&f>=16&&f<24)for(const n of WB[f]){const t=t0+(n[0]-f*16)*BAR/16;if(t>=A&&t<Z){this.n('voice',n[2],t+this.off,n[1]*BAR/16,n[3],L.whale,.5);this.n('string',n[2]-12,t+this.off,n[1]*BAR/16,n[3]*.6,L.whale,.5)}}
    // 연주하는 사람들
    for(const[id,v]of this.vo){if(!v.on||v.b.v<.012)continue;const P=PART[v.ins],r=RING.has(P.k);if(v.ins===4){for(const n of B.P[4][f]){const t=on(n);if(t>=0){this.hit(this.D[n[2]],t,P.g*n[3]*2.2*v.q,v.b);v.note?.(n,t)}}continue}for(const n of(v.ins===1?B.mel:B.P[v.ins])[f]){const t=on(n);if(t>=0){this.n(P.k,n[2],t+hum(),r?n[1]*st+.7:n[1]*st*.97,P.g*n[3]*1.9*v.q,v.b,.18);v.note?.(n,t)}}}}
  /* 연주하는 사람 한 명. vol 0..1, pan -1..1 */
  voice(id,o){let v=this.vo.get(id);if(!o){if(v){this.set(v.b.i.gain,0,.15);this.vo.delete(id);setTimeout(()=>{v.b.i.disconnect();v.b.d.disconnect();v.b.e.disconnect()},900)}return}if(!this.on)return;if(!v){v={b:this.bus(0,0,.4),on:0,ins:1,q:.8};if(o.dark){const f=this.x.createBiquadFilter();f.type='lowpass';f.frequency.value=780;f.Q.value=.6;v.b.i.disconnect();v.b.i.connect(f);f.connect(v.b.d);f.connect(v.b.e);v.f=f}this.vo.set(id,v)}v.on=o.on;v.ins=o.ins;v.q=o.q??.8;v.note=o.note;v.b.v=o.vol;this.set(v.b.i.gain,o.vol,.12);this.set(v.b.d.pan,clamp(o.pan||0,-.9,.9),.12);this.set(v.b.e.gain,lerp(.22,.6,1-o.vol),.2);return v}
  /* 배경 겹의 크기를 상황에 맞춘다 */
  mood(){if(!this.on)return;const S=this.st,L=this.L,ly=S.lay?.6+.05*['arp','lead','cnt','bell','drum','ac','gt','vox'].reduce((a,k)=>a+(S.lay[k]?1:0),0):1;for(const k in LAY){const[at,g]=LAY[k];let v=S.lay?(S.lay[k]||0)*(k==='pad'||k==='bass'?ly:1.42):at===0?1:smooth(at-.02,at+.10,S.full);if(k==='drum'&&S.live>=2)v=Math.max(v,.75);if(k==='bass'&&S.live>=1)v=1;if(k==='arp'&&S.live>=3)v=1;v*=g*(1-S.under*.4)*(1-(S.hush||0)*.8);if(k==='pad')v*=1+S.lift*.7;if(k==='cnt')v=Math.max(v,S.lift*.13);if(S.calm)v*=1-S.calm*.6;if(Math.abs(L[k].v-v)>.003){L[k].v=v;this.set(L[k].i.gain,v,.8)}}
    const lv=(1-S.calm*.6)*(1-(S.hush||0)*.8)*(S.lay?(S.lay.lead||0)*1.22:1);if(L.lead.v!==lv){L.lead.v=lv;this.set(L.lead.i.gain,lv,.5)}const w=S.whale*.55;if(Math.abs(L.whale.v-w)>.004){L.whale.v=w;this.set(L.whale.i.gain,w,.6)}
    this.set(this.lp.frequency,S.under?620:S.hush?lerp(16000,520,Math.sqrt(S.hush)):16000,.12);const a=this.amb,set=(k,v)=>{const e=a[k];if(!e.s&&this.F[k]){e.s=this.x.createBufferSource();e.s.buffer=this.F[k];e.s.loop=true;e.s.connect(e.f||e.g);e.s.start()}if(Math.abs((e.v||0)-v)>.002){e.v=v;this.set(e.g.gain,v,.35)}};const sp=clamp(S.speed/24);set('wind',.05+S.height*.22+sp*.5+S.under*0);this.set(a.wind.f.frequency,360+sp*900+S.height*240,.3);set('wave',S.sea*.42*(1-S.under*.7));set('water',(S.wet||0)*.3);set('cricket',S.night*S.green*.10)}
  /* 새와 벌레가 이따금 운다 */
  life(dt,S){if(!this.on)return;this.lt=(this.lt||3)-dt;if(this.lt>0)return;this.lt=1.4+Math.random()*4.5;const t=this.x.currentTime+.02,p=Math.random()*1.6-.8,b=this.bus(1,p,.5,this.fx),go=(k,g,r=1)=>this.hit(this.F[k],t,g*(.5+Math.random()*.5),b,r*(.94+Math.random()*.12));if(S.sea>.35&&Math.random()<.4&&S.night<.5)go('gull',.10);else if(S.night>.5){if(Math.random()<.35)go(Math.random()<.5&&S.wetland?'frog':'owl',.09)}else if(S.green>.2)go('bird'+Math.floor(Math.random()*4),.085*S.green);setTimeout(()=>{b.i.disconnect();b.d.disconnect();b.e.disconnect()},4000)}
  /* ── 짧은 소리들: 모두 지금 화음에 맞는다 ── */
  play(k,g=.5,r=1,pan=0,w=.3){if(!this.on||!this.F[k])return;const b=this.bus(1,pan,w,this.fx);this.hit(this.F[k],this.x.currentTime,g,b,r);setTimeout(()=>{b.i.disconnect();b.d.disconnect();b.e.disconnect()},9000)}
  step(k,g=.25){if(!this.on||!this.F['st_'+k])return;this.hit(this.F['st_'+k],this.x.currentTime,g*(.75+Math.random()*.4),this.fx,.88+Math.random()*.24)}
  chime(a,n=1,g=.3,k='celesta',gap=.075){if(!this.on)return;const t=this.x.currentTime+.01;for(let i=0;i<n;i++){const m=this.tone(a+i,k==='marimba'?60:72);this.n(k,m,t+i*gap,.8,g*(1-i*.04),this.fx,.3);this.n(k,m,t+i*gap,.8,g*.5,this.fxw,.3)}}
  ui(i=0,g=.16){this.chime(i,1,g,'marimba')}
  /* 되찾은 음 둘레의 가락을 들려준다 */
  phrase(song,ix,g=.5){if(!this.on)return;const c=SC[song],[k]=LEAD[c.S.lead],m=c.mel,i0=Math.max(0,ix[0]-1),i1=Math.min(m.length-1,ix[ix.length-1]+1),t0=this.x.currentTime+.08;for(let i=i0;i<=i1;i++){const n=m[i],t=t0+(n[0]-m[i0][0])*c.step*.8,me=ix.includes(i);this.n(k,n[2],t,me?1.6:.5,g*(me?1:.32),this.fx,.4);if(me){this.n('celesta',n[2]+12,t,1.4,g*.42,this.fx,.4);this.n('celesta',n[2]+12,t,1.4,g*.5,this.fxw,.4)}}}
  one(k,m,d=.7,g=.4,pan=0){if(!this.on)return;const b=this.bus(1,pan,.45,this.fx);this.n(k,m,this.x.currentTime+.01,d,g,b,.3);setTimeout(()=>{b.i.disconnect();b.d.disconnect();b.e.disconnect()},5000)}
  hide(v){if(this.x&&this.x.state!=='closed')v?this.x.suspend():this.x.resume();this.off=null}}
const ct0=s=>s.fake!=null?0:s.x.currentTime;
