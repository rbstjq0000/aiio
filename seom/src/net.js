// 지금 같이 있는 사람들. 남이 보낸 건 뭐든 다듬어서 쓴다
import{clamp}from'./base.js';
export const MODE=['walk','air','swim'];export const EMO=['wave','laugh','clap','bow','cry','cheer','shy','angry','sleep','sit','point','dance1','dance2','dance3'];
export const EMON=['안녕','하하하','짝짝짝','꾸벅','엉엉','만세','부끄','흥','쿨쿨','앉기','저기','춤 하나','춤 둘','춤 셋'];
export const clean=(s,n)=>String(s??'').normalize('NFC').replace(/[\u0000-\u001f\u007f-\u009f\u00ad\u200b-\u200f\u2028-\u202f\u2060-\u206f\ufeff\ufff0-\uffff]/g,'').replace(/\s+/g,' ').trim().slice(0,n);
export const num=(v,a,b,d=0)=>typeof v==='number'&&isFinite(v)?Math.max(a,Math.min(b,v)):d;const int=(v,a,b,d)=>Math.round(num(v,a,b,d)),arr=v=>Array.isArray(v)?v:[];
const LM=[17,11,13,2,99,5,10],LK=['b','t','h','n','i','u','nc'];
export const packLook=l=>LK.map(k=>l[k]||0),openLook=a=>Object.fromEntries(LK.map((k,i)=>[k,int(arr(a)[i],0,LM[i],0)]));
const KEYS=['n','k','p','w','e','c','h','a','s','f','u','m','g'];
/* 같은 기기의 창끼리 만나는 방. 함께 쓰는 방이 없을 때만 */
class Tabs{constructor(){this.id=Math.random().toString(36).slice(2,9);this.st={};this.P=new Map();this.f=[];this.b=new BroadcastChannel('seom-room');this.b.onmessage=e=>{const m=e.data;if(m.t==='hi')this.say();if(m.t==='bye'){this.P.delete(m.id);this.out()}if(m.t==='st'){this.P.set(m.id,{peer:m.id,presence:m.st,at:Date.now()});this.out()}};this.b.postMessage({t:'hi'});this.say();setInterval(()=>{this.say();const n=Date.now();let d=0;for(const[k,p]of this.P)if(n-p.at>7000){this.P.delete(k);d=1}if(d)this.out()},2000);addEventListener('pagehide',()=>this.b.postMessage({t:'bye',id:this.id}))}
  say(){this.b.postMessage({t:'st',id:this.id,st:this.st})}presence(x){Object.assign(this.st,x);this.say();return Promise.resolve()}onPeers(f){this.f.push(f);this.out()}out(){const L=[{peer:this.id,sameTab:true,presence:this.st},...this.P.values()];for(const f of this.f)f({peers:L})}}
export class Net{constructor(){this.r=null;this.P=new Map();this.my={};this.q={};this.on=false;this.id='me'}
  /* 혼자 하기: 아무도 안 보고 안 보낸다 */
  mute(){this.no=1;this.r=null;this.P.clear()}
  use(r){if(this.no)return;this.r=r;this.on=true;r.onPeers(c=>this.peers(c&&c.peers||[]),()=>{this.on=false;this.P.clear();this.ev('off')});r.onConnection?.(v=>{this.on=v;this.ev('link',v)});const m=this.my;this.my={};this.set(m)}
  tabs(){try{this.use(new Tabs())}catch(e){}}
  ev(){}
  act(){}
  /* 달라진 것만 보낸다 */
  set(o){let d=0;for(const k in o){const j=JSON.stringify(o[k]);if(this.my[k]===undefined||JSON.stringify(this.my[k])!==j){this.my[k]=o[k];this.q[k]=o[k];d=1}}if(d&&this.r){const q=this.q;this.q={};try{Promise.resolve(this.r.presence(q)).catch(()=>{})}catch(e){}}}
  peers(L){if(this.no)return;const seen=new Set();for(const p of L){if(!p||p.kind==='agent')continue;if(p.sameTab){this.id=p.peer;continue}const s=p.presence||{};if(!s.p||!s.n)continue;seen.add(p.peer);let o=this.P.get(p.peer);if(!o){o={id:p.peer,buf:[],x:0,y:0,z:0,yaw:0,mode:'walk',sp:0,vy:0,where:'home',raw:null};this.P.set(p.peer,o);this.read(o,s,true);this.ev('join',o)}else if(o.raw!==s)this.read(o,s)}
    for(const[id,o]of this.P)if(!seen.has(id)){this.P.delete(id);this.ev('leave',o)}}
  read(o,s,first){o.raw=s;const J=o.js||(o.js={}),ch={};for(const k of KEYS){const j=s[k]==null?'':JSON.stringify(s[k]);if((J[k]||'')!==j){J[k]=j;ch[k]=1}}
    if(ch.n)o.n=clean(s.n,10)||'누구';if(ch.u)o.uid=clean(s.u,40);if(ch.k){o.look=openLook(s.k);o.dress=1}if(ch.w){o.where=clean(s.w,40)||'home';o.buf.length=0;o.jump=1}
    if(ch.p){const p=arr(s.p),q={t:performance.now(),x:num(p[0],0,6400)/20,z:num(p[1],0,6400)/20,y:num(p[2],-200,2000)/20,a:num(p[3],-9999,9999)/100,m:MODE[int(p[4],0,2,0)],s:num(p[5],0,200)/10};o.buf.push(q);if(o.buf.length>8)o.buf.shift();if(first||o.jump){o.jump=0;o.x=q.x;o.y=q.y;o.z=q.z;o.yaw=q.a}}
    if(ch.e){const e=arr(s.e);o.emo=e[0]==null||e[0]<0?null:EMO[int(e[0],0,13,0)];o.et=0}
    if(ch.c){const c=arr(s.c),k=int(c[0],0,1e9,0),t=clean(c[1],80);if(t&&k!==o.lastC){o.lastC=k;if(!first||Math.abs(num(c[2],0,1e14)-Date.now())<15000)this.ev('chat',o,t)}}
    if(ch.h)o.hold=typeof s.h==='string'?s.h.slice(0,24):'';if(ch.s)o.sit=s.s?num(arr(s.s)[0],0,3,.4):0;if(ch.f)o.fish=int(s.f,0,3,0);if(ch.m)o.lv=int(s.m,0,999,0);
    if(ch.g){const g=arr(s.g);o.big=g.length>4?{x:num(g[0],0,6400)/20,z:num(g[1],0,6400)/20,y:num(g[2],-200,2000)/20,yaw:num(g[3],-9999,9999)/100,rl:num(g[4],-99999,99999)/100,st:int(g[5],1,2,1)}:null}
    if(ch.a&&!first){const a=arr(s.a);this.ev('act',o,clean(a[1],12),num(a[2],0,400),num(a[3],0,400),clean(a[4],30))}}
  /* 받은 자취를 조금 뒤에서 부드럽게 따라간다 */
  move(dt){const T=performance.now()-150;for(const o of this.P.values()){const b=o.buf;if(!b.length)continue;let i=b.length-1;while(i>0&&b[i].t>T)i--;const a=b[i],c=b[i+1]||a;let x,y,z,yaw;if(c===a){const e=Math.min(.3,Math.max(0,(T-a.t)/1000)),k=a.s>.5?1:0;x=a.x+Math.sin(a.a)*a.s*e*k;z=a.z+Math.cos(a.a)*a.s*e*k;y=a.y;yaw=a.a}else{const u=clamp((T-a.t)/Math.max(1,c.t-a.t));x=a.x+(c.x-a.x)*u;y=a.y+(c.y-a.y)*u;z=a.z+(c.z-a.z)*u;let d=(c.a-a.a)%6.28318;if(d>3.14159)d-=6.28318;if(d<-3.14159)d+=6.28318;yaw=a.a+d*u}
      const far=Math.hypot(x-o.x,z-o.z)>9,k=far?1:1-Math.exp(-14*dt);o.x+=(x-o.x)*k;o.y+=(y-o.y)*k;o.z+=(z-o.z)*k;let e=(yaw-o.yaw)%6.28318;if(e>3.14159)e-=6.28318;if(e<-3.14159)e+=6.28318;o.yaw+=e*(1-Math.exp(-12*dt));o.turn=e/Math.max(dt,.001)*.1;o.mode=c.m;o.sp=c.s;o.et=(o.et||0)+dt}}}
