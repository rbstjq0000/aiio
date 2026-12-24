// 소리. 노래는 때와 곳에 맞춰 한 곡씩 흐르고, 사이사이에는 파도랑 바람만 들린다
import{SONGS,compile}from'./song.js';import{SR,LEAD}from'./tone.js';import{G,on}from'./g.js';import{clamp,lerp}from'./base.js';import{U}from'./gfx.js';
const RING=new Set(['harp','guitar','celesta','marimba','piano','bass']),R=Math.random;
/* 켜는 악기: 이름, 크기, 자리, 울림 */
const PT={p:['pad',.17,0,.5],b:['bass',.36,0,.05],g:['guitar',.23,-.28,.22],a:['harp',.17,.30,.32],c:['string',.13,.24,.45],n:['celesta',.12,-.2,.5]};
/* 짧은 소리: [빚은 소리, 크기, 빠르기] 또는 가락 */
const MAP={chop:['chop',.55],mine:['mine',.42],dig:['dig',.5],rustle:['rustle',.34],fall:['fall',.6],crack:['crack',.5],pick:['pop',.26],pop:['pop',.3],drop:['thud',.34],take:['pop',.26,.62],water:['pour',.4],pour:['pour',.3,1.2],plant:['plant',.5],static:['static',.3],boil:['boil',.36],tick:['tick',.4],match:['match',.4],bell:['chimeb',.42],twang:['twang',0],cloth:['cloth',.5],hug:['hug',.3],squeak:['squeak',.2],brush:['brush',.4],plop:['plop',.4],eat:['eat',.45],sizzle:['sizzle',.32],clink:['clink',.35],hammer:['hammer',.42],build:['hammer',.3],swish:['swish',.4],hook:['swish',.4,1.3],bite:['plop',.5,1.25],rattle:['rattle',.34],stone:['stone',.6],plate:['thud',.6,.8],wave:['splash',.3,.55],door:['st_wood',.8,.6],drum:['drum',0],tap:['tap',0],open:['cloth',.24,1.3],close:['cloth',.2,1.1]};
export class Snd{
  constructor(){this.K={};this.F={};this.D=[];this.on=false;this.ready=false;this.C={};this.cur=null;this.gap=2;this.last=0;this.dk=0;this.work();on('foot',k=>this.foot(k))}
  /* 악기 소리는 뒤에서 빚는다 */
  work(){const buf=d=>{const b=new AudioBuffer({numberOfChannels:1,length:d.length,sampleRate:SR});b.copyToChannel(d,0);return b},H=[];let w;try{w=new Worker(new URL('./tonework.js',import.meta.url),{type:'module'})}catch(e){return}this.w=w;w.onerror=()=>{};w.onmessage=e=>{const[k,n,i,d]=e.data;if(k==='D')this.D[i]=buf(d);else if(k==='H'){H[i]=d;if(H[0]&&H[1]){this.ir=H;if(this.x)this.verb()}}else if(k==='F')this.F[n]=buf(d);else if(k==='K')(this.K[n]=this.K[n]||[]).push([i,buf(d)]);else if(k==='core')this.core=true;else if(k==='done'){this.ready=true;w.terminate()}}}
  start(){if(this.x){if(this.x.state==='suspended')this.x.resume().catch(()=>{});return}let x;try{x=this.x=new(window.AudioContext||window.webkitAudioContext)({latencyHint:'interactive'})}catch(e){return}const g=(v,to)=>{const n=x.createGain();n.gain.value=v;if(to)n.connect(to);return n};
    const c=x.createDynamicsCompressor();c.threshold.value=-12;c.knee.value=12;c.ratio.value=4;c.attack.value=.006;c.release.value=.2;c.connect(x.destination);this.out=g(.9,c);this.duckG=g(1,this.out);this.mus=g(0,this.duckG);this.fx=g(0,this.out);this.rev=x.createConvolver();this.rev.normalize=false;this.rin=g(1,this.rev);this.rout=g(.8,this.out);this.rev.connect(this.rout);this.verb();
    this.B={};for(const k in PT)this.B[k]=this.bus(0,PT[k][2],PT[k][3]);this.B.d=this.bus(0,0,.14);this.B.l=this.bus(0,-.04,.4);this.amb={};for(const k of['wave','wind','water','cricket','rain','fireb'])this.amb[k]={g:g(0,this.fx),v:0};this.on=true;this.vol();if(x.state==='suspended')x.resume().catch(()=>{})}
  verb(){const I=this.ir,r=this.x.sampleRate;if(!I)return;const k=SR/r,n=Math.floor((I[0].length-1)/k),b=this.x.createBuffer(2,n,r);for(let c=0;c<2;c++){const s=I[c],d=b.getChannelData(c);for(let i=0;i<n;i++){const p=i*k,j=p|0,f=p-j;d[i]=(s[j]*(1-f)+s[j+1]*f)*k}}try{this.rev.buffer=b}catch(e){}}
  bus(v,p,w,to){const x=this.x,i=x.createGain(),d=x.createStereoPanner(),e=x.createGain();i.gain.value=v;d.pan.value=p;e.gain.value=w;i.connect(d);d.connect(to||this.mus);i.connect(e);const s=to?this.rin:(this.mrev||(this.mrev=(()=>{const m=x.createGain();m.connect(this.rin);return m})()));e.connect(s);return{i,v}}
  set(p,v,k=.25){p.setTargetAtTime(v,this.x.currentTime,k)}
  vol(){if(!this.on)return;const m=G.set.mus,f=G.set.fx;this.set(this.mus.gain,m*m*1.15,.06);if(this.mrev)this.set(this.mrev.gain,m*m*1.15,.06);this.set(this.fx.gain,f*f*1.3,.06)}
  duck(v){if(this.on){this.set(this.duckG.gain,v?.22:1,v?.2:1.2)}}
  /* 음 하나 */
  n(k,m,t,d,g,dst,rel=.16){const L=this.K[k];if(!L||!L.length||g<.004)return;let r=L[0];for(const q of L)if(Math.abs(q[0]-m)<Math.abs(r[0]-m))r=q;const x=this.x,s=x.createBufferSource(),e=x.createGain();s.buffer=r[1];s.playbackRate.value=Math.pow(2,(m-r[0])/12);e.gain.setValueAtTime(g,t);e.gain.setTargetAtTime(0,t+d,rel*.34);s.connect(e);e.connect(dst.i||dst);s.start(Math.max(t,x.currentTime));s.stop(t+d+rel*2.6)}
  hit(b,t,g,dst,r=1){if(!b||g<.004)return;const x=this.x,s=x.createBufferSource(),e=x.createGain();s.buffer=b;s.playbackRate.value=r;e.gain.value=g;s.connect(e);e.connect(dst.i||dst);s.start(Math.max(t,x.currentTime))}
  /* 지금 화음에 맞는 음 */
  tone(i,lo=60){const c=this.cur&&this.pos<1e8?this.cur.c.at(Math.max(0,this.pos)):null,p=c?c.pcs.slice(0,4):[0,4,7,9],L=[];for(let m=lo;m<lo+48;m++)if(p.includes(m%12))L.push(m);return L[clamp(Math.round(i),0,L.length-1)]}
  mel(A,k='marimba',g=.3,gap=.09,lo=60,d=.5,at=0){const t=this.x.currentTime+.01+at;A.forEach((i,j)=>{if(i==null)return;const m=this.tone(i,lo);this.n(k,m,t+j*gap,d,g,this.fx,.3);this.n(k,m,t+j*gap,d,g*.45,this.rin,.3)})}
  play(k,v=1,p=1,dl=0){if(!this.on||this.x.state!=='running')return;const t=this.x.currentTime+.004+dl;switch(k){
    case'tap':this.mel([4],'marimba',.16*v,.05,72,.1);return;case'done':this.mel([2,4,6],'marimba',.34*v,.08);return;case'yum':this.mel([3,5],'flute',.16*v,.11,66,.12);return;case'lv':this.mel([0,2,4,7],'marimba',.34,.085);this.mel([4,7],'celesta',.18,.17,72,.8,.17);return;case'step':this.mel([2,5,7],'celesta',.24,.09,72,.6);return;
    case'fan':this.mel([0,2,4,6,8],'marimba',.36*v,.075);this.mel([4,6,8],'string',.16*v,0,60,.7,.32);this.mel([8,9,11],'celesta',.2*v,.07,72,.9,.34);return;case'catch':this.mel([2,4,7],'marimba',.34*v,.07);this.hit(this.F.splash,t,.25*v,this.fx,1.1);return;case'no':this.mel([1,0],'marimba',.26,.11,48,.12);return;
    case'wake':this.mel([0,2,4,6,8,10,12],'celesta',.3*v,.055,72,1.2);this.mel([0,2,4],'string',.2*v,0,60,1.5,.1);this.mel([0],'bass',.4*v,0,36,1,.05);this.hit(this.F.chimeb,t,.3*v,this.rin);return;case'hello':this.mel([5,8],'flute',.24*v,.13,72,.14);return;case'twang':[0,2,3].forEach((i,j)=>this.n('guitar',this.tone(i,50)+(j===1?.32:0),t+j*.05,.8,.42*v,this.fx,.3));return;case'drum':this.hit(this.D[0],t,.85*v,this.fx,p);this.hit(this.D[0],t,.3*v,this.rin,p);return;case'fishon':return}
    const e=MAP[k];if(!e){return}const f=this.F[e[0]];if(k==='build'){const i=Math.round(dl/.055);this.n('marimba',this.tone(2+i,57),t,.16,.26*v,this.fx,.2)}if(f)this.hit(f,t,e[1]*v*1.6,this.fx,(e[2]||1)*p)}
  /* 멀리서 나는 소리 */
  at(k,x,z,v=1){const m=G.me;if(!m||!this.on)return;const d=Math.hypot(x-m.x,z-m.z);if(d>26)return;this.play(k,v*Math.pow(1-d/26,1.6))}
  foot(k){if(!this.on)return;const m={grass:'grass',dirt:'sand',yard:'sand',wood:'wood',room:'wood',wet:'wet'}[k]||'stone';this.hit(this.F['st_'+m],this.x.currentTime,(k==='swim'?.12:.17)*(.75+R()*.4),this.fx,.88+R()*.24)}
  /* ───── 노래 ───── */
  want(){return G.songs||[]}
  song(id){return this.C[id]||(this.C[id]=compile(SONGS[id],id))}
  begin(id,loops){const c=this.song(id);this.cur={id,c,t0:this.x.currentTime+.25,loops};this.next=0;this.pos=0;for(const k in this.B)this.B[k].v=-1;this.title?.(SONGS[id].n)}
  end(gap){if(this.cur){for(const k in this.B){this.set(this.B[k].i.gain,0,.7);this.B[k].v=-1}this.cur=null}this.gap=gap}
  tick(dt){if(!this.on||this.x.state!=='running')return;const x=this.x,now=x.currentTime;this.ambient(dt);if(!this.core)return;if(!this.cur){if((this.gap-=dt)<=0){const W=this.want();if(!W.length)return;const L=W.filter(k=>k!==this.last),id=(L.length?L:W)[Math.floor(R()*(L.length||W.length))];this.last=id;this.begin(id,1+(R()<.5?1:0))}return}
    const q=this.cur,c=q.c,W=this.want();if(!W.includes(q.id)&&!q.bye){q.bye=1}
    const p=(now-q.t0)/c.step;this.pos=p;this.beat=((p/c.beat)%1+1)%1;const bn=Math.floor(Math.max(0,p)/c.div);if(q.bye===1){q.bye=2;q.stop=Math.ceil((bn+1)/4)*4}
    while(this.next*c.div*c.step+q.t0<now+.45){const b=this.next++;if(b>=c.F*q.loops||q.stop!=null&&b>=q.stop){this.fin=q.t0+b*c.bar;q.over=1;break}this.bar(c,b,q.t0+b*c.bar)}if(q.over&&now>this.fin+.4){this.end(q.bye?1.2:G.gap??(6+R()*8))}}
  bar(c,b,t0){const S=c.S,f=b%c.F,sec=Math.floor(f/8),on=S.on[sec],B=c.B[f],st=c.step,hz=()=>(R()-.5)*.011,L=this.B,set=(k,v)=>{if(L[k].v!==v){L[k].v=v;L[k].i.gain.setTargetAtTime(v,Math.max(this.x.currentTime,t0-.05),.12)}};
    for(const k in PT)set(k,on.includes(k)?PT[k][1]:0);set('d',on.includes('d')?.26:0);const alt=on.includes('L'),ld=alt?S.l2:on.includes('l')?S.lead:null;set('l',ld?1:0);
    if(ld){const[k,g]=LEAD[ld];for(const n of B.l)this.n(k,n[2],t0+n[0]*st+hz(),RING.has(k)?n[1]*st+.6:n[1]*st*.96,g*n[3]*.92,L.l,.22)}
    for(const k in PT)if(on.includes(k)){const i=PT[k][0],r=RING.has(i);for(const n of B[k])this.n(i,n[2],t0+n[0]*st+(k==='p'?0:hz()),r&&k!=='b'?n[1]*st+.5:n[1]*st*.97,n[3]*1.5,L[k],k==='p'?.8:k==='b'?.12:.2)}
    if(on.includes('d'))for(const n of B.d)this.hit(this.D[n[2]],t0+n[0]*st+hz()*.4,n[3]*1.9,L.d)}
  /* ───── 바깥 소리 ───── */
  ambient(dt){if((this.at_=(this.at_||0)-dt)>0)return;this.at_=.3;const m=G.me,night=U.uNight.value,wet=G.wet||0,inn=G.inn||0,old=G.old||0;
    const S=(k,v)=>{const a=this.amb[k];if(!a.s&&this.F[k]&&v>0){a.s=this.x.createBufferSource();a.s.buffer=this.F[k];a.s.loop=true;a.s.connect(a.g);a.s.start()}if(Math.abs(a.v-v)>.004){a.v=v;this.set(a.g.gain,v,.5)}};let w=0;for(const e of G.water||[])w=Math.max(w,1-Math.hypot(e[0]-(m?.x||0),e[1]-(m?.z||0))/9);
    S('wind',.035+old*.05);S('water',Math.max(0,w)*.24);S('cricket',night*.06*(1-wet)*(1-inn));S('rain',wet*.34*(1-inn*.55));S('wave',G.crowd||0);
    if((this.lt=(this.lt||3)-.3)<0&&!inn&&!old){this.lt=2+R()*5;const p=R()*1.6-.8,b=this.bus(1,p,.5,this.fx),go=(k,g)=>this.hit(this.F[k],this.x.currentTime+.02,g*(.5+R()*.5),b,.94+R()*.12);if(wet>.4){}else if(night>.5){if(R()<.3)go('owl',.1)}else go('bird'+Math.floor(R()*4),.10);setTimeout(()=>{try{b.i.disconnect()}catch(e){}},4000)}}
  hide(v){if(this.x&&this.x.state!=='closed')v?this.x.suspend():this.x.resume()}
}
/* 말할 때 나는 또르르 소리. p 는 목소리 높이, 0은 혼잣말 */
Snd.prototype.voice=function(p=1){if(!this.on||this.x.state!=='running')return;const x=this.x,t=x.currentTime,o=x.createOscillator(),g=x.createGain(),f=x.createBiquadFilter(),v=(G.set.fx??.8)*.05*(p?1:.55),h=p?250*p*(1+(R()-.5)*.24):190*(1+(R()-.5)*.1);o.type=p?'triangle':'sine';o.frequency.setValueAtTime(h*1.12,t);o.frequency.exponentialRampToValueAtTime(h,t+.045);f.type='lowpass';f.frequency.value=1500*(p||1);g.gain.setValueAtTime(0,t);g.gain.linearRampToValueAtTime(v,t+.008);g.gain.exponentialRampToValueAtTime(.0008,t+.075);o.connect(f);f.connect(g);g.connect(this.out);o.start(t);o.stop(t+.09)};
