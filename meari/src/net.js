// 사람들. 섬 하나에 모두 모인다. 남이 보낸 것은 무엇이든 의심하고 다듬어 쓴다
import{now}from'./clock.js';import{clamp}from'./base.js';
export const MODE=['walk','air','glide','climb','swim','slide'];export const EMO=['wave','laugh','clap','bow','cry','cheer','shy','angry','sleep','sit','point','dance1','dance2','dance3'];
export const clean=(s,n)=>String(s??'').normalize('NFC').replace(/[\u0000-\u001f\u007f-\u009f\u00ad\u200b-\u200f\u2028-\u202f\u2060-\u206f\ufeff\ufff0-\uffff]/g,'').replace(/\s+/g,' ').trim().slice(0,n);
const num=(v,a,b,d=0)=>typeof v==='number'&&isFinite(v)?Math.max(a,Math.min(b,v)):d,int=(v,a,b,d)=>Math.round(num(v,a,b,d)),arr=v=>Array.isArray(v)?v:[];
const KEYS=['n','k','p','y','e','c','h','o','g','l','i','tt','s','m','fd','w','f','x','ec','b','d','dd','bd'];
const LM=[17,11,13,2,7,7,5,10],LK=['b','t','h','n','i','u','nc','a'];
export const packLook=l=>LK.map(k=>l[k]||0),openLook=a=>Object.fromEntries(LK.map((k,i)=>[k,int(arr(a)[i],0,LM[i],0)]));
export const openEcho=e=>{e=arr(e);const id=clean(e[0],14),x=num(e[3],-2040,2040,NaN),y=num(e[4],-6,420,NaN),z=num(e[5],-2040,2040,NaN),t=clean(e[6],40);if(!id||!t||!isFinite(x+y+z))return null;return{id,n:clean(e[1],12)||'누군가',k:openLook(e[2]),x,y,z,t,s:clean(e[7],8).replace(/[^0-8.]/g,'.'),d:int(e[8],0,1e6,0),h:int(e[9],0,99,0)}};
export const packEcho=e=>[e.id,e.n,packLook(e.k),Math.round(e.x*10)/10,Math.round(e.y*10)/10,Math.round(e.z*10)/10,e.t,e.s,e.d,e.h];
/* 악단: 이름표, 야영지, 노래 네 마디, 단원 몇 사람의 몫 */
export const openBand=a=>{a=arr(a);const id=clean(a[0],10),n=clean(a[1],8);if(!id||!n)return null;const c=arr(a[6]),x=num(c[0],-2040,2040,NaN),y=num(c[1],-6,420,NaN),z=num(c[2],-2040,2040,NaN),w=num(c[3],-50,50,NaN);return{id,n,s:int(a[2],0,11,0),c:int(a[3],0,9,0),t:int(a[4],0,1e6,0),l:int(a[5],1,30,1),cp:isFinite(x+y+z+w)?{x,y,z,a:w,t:num(c[4],0,4e9)}:null,sg:[0,1,2,3].map(i=>{const g=arr(arr(a[7])[i]);return[num(g[0],0,4e9),clean(g[1],8).replace(/[^1-8.]/g,'.').padEnd(8,'.')]}),m:arr(a[8]).slice(0,6).map(m=>{m=arr(m);const p=clean(m[0],10);return p?[p,clean(m[1],12)||'단원',num(m[2],0,1e7),int(m[3],0,1e6,0),int(m[4],0,1e6,0),num(m[5],0,1e7),num(m[6],0,1e7),num(m[7],0,1e7)]:null}).filter(Boolean)}};
export class Net{constructor(){this.r=null;this.P=new Map();this.my={};this.q={};this.t=0;this.on=false;this.id=null}
  async start(){try{const c=window.claude;if(!c||!c.use)return false;const r=await c.use('room');if(!r)return false;this.r=r;r.onPeers(c=>this.peers(c&&c.peers||[]),()=>{this.on=false;this.P.clear();this.ev('off')});r.onConnection?.(v=>{this.on=v;this.ev('link',v)});this.on=true;const m=this.my;this.my={};this.set(m);return true}catch(e){return false}}
  ev(){}
  /* 달라진 것만 보낸다 */
  set(o){let d=0;for(const k in o){const j=JSON.stringify(o[k]);if(this.my[k]===undefined||JSON.stringify(this.my[k])!==j){this.my[k]=o[k];this.q[k]=o[k];d=1}}if(d&&this.r){const q=this.q;this.q={};try{Promise.resolve(this.r.presence(q)).catch(()=>{})}catch(e){}}}
  peers(L){const seen=new Set();for(const p of L){if(!p||p.kind==='agent')continue;if(p.sameTab){this.id=p.peer;continue}const s=p.presence||{};if(!s.p||!s.n)continue;seen.add(p.peer);let o=this.P.get(p.peer);if(!o){o={id:p.peer,buf:[],x:0,y:0,z:0,yaw:0,mode:'walk',sp:0,vy:0,born:now(),lastC:null,raw:null,mine:p.isMe};this.P.set(p.peer,o);this.read(o,s,true);this.ev('join',o)}else if(o.raw!==s)this.read(o,s)}
    for(const[id,o]of this.P)if(!seen.has(id)){this.P.delete(id);this.ev('leave',o)}}
  /* 바뀐 칸만 읽는다. 받는 쪽에서 물건이 매번 새로 만들어져 올 수 있어 글로 견준다 */
  read(o,s,first){o.raw=s;const J=o.js||(o.js={}),ch={};for(const k of KEYS){const j=s[k]==null?'':JSON.stringify(s[k]);if((J[k]||'')!==j){J[k]=j;ch[k]=1}}
    if(ch.n)o.n=clean(s.n,12)||'이름 없는 이';if(ch.k){o.look=openLook(s.k);o.dress=1}
    if(ch.p){const p=arr(s.p),q={t:performance.now(),x:num(p[0],-41000,41000)/20,y:num(p[1],-200,9000)/20,z:num(p[2],-41000,41000)/20,a:num(p[3],-9999,9999)/100,m:MODE[int(p[4],0,5,0)],s:num(p[5],0,400)/10,v:num(p[6],-400,400)/10};o.buf.push(q);if(o.buf.length>8)o.buf.shift();if(first){o.x=q.x;o.y=q.y;o.z=q.z;o.yaw=q.a}}
    if(ch.y){const y=arr(s.y);o.ins=int(y[0],0,7,1);o.play=!!y[1];o.q=num(y[2],0,10,6)/10}if(ch.e){const e=arr(s.e);o.emo=e[0]==null?null:EMO[int(e[0],0,13,0)];o.et=0}
    if(ch.c){const c=arr(s.c),k=int(c[0],0,1e9,0),t=clean(c[1],80);if(t&&k!==o.lastC){o.lastC=k;if(!first||Math.abs(int(c[2],0,1e9,0)-Math.floor(now()%1e6))<20)this.ev('chat',o,t,!!c[3])}}
    if(ch.h){o.hold=typeof s.h==='string'&&s.h?s.h.slice(0,40):null;if(o.hold&&!first)this.ev('hold',o)}if(ch.o){const a=arr(s.o);o.nr=int(a[0],0,9,0);o.nb=int(a[1],0,0x3fffffff,0)}
    if(ch.g){const g=arr(s.g);o.gi=int(g[0],-1,9,-1);o.gp=num(g[1],0,100);o.gw=num(g[2],0,4e9)}if(ch.l)o.lv=int(s.l,0,9999,0);if(ch.i)o.pid=clean(s.i,10);if(ch.tt)o.ti=int(s.tt,0,99,0);
    if(ch.s){const a=arr(s.s);o.hs2=typeof a[0]==='string'&&typeof a[1]==='string'?[a[0].slice(0,24),a[1].slice(0,16)]:null}
    if(ch.m){const a=arr(s.m);if(!first&&typeof a[1]==='string'&&a[0]!==o.lm){o.lm=a[0];this.ev('sing',o,a[1].slice(0,32).replace(/[^0-8.]/g,'.'),int(a[2],0,2,0),int(a[3],0,1e6,0))}}
    if(ch.fd){const a=arr(s.fd);if(!first&&typeof a[1]==='string')this.ev('food',o,a[1].slice(0,8),int(a[2],1,3,1))}if(ch.w)o.sat=!!s.w;if(ch.f)o.fish=int(s.f,0,3,0);
    if(ch.x){o.x2=arr(s.x);this.ev('gift',o,o.x2)}if(ch.ec)for(const e of arr(s.ec).slice(0,6)){const q=openEcho(e);if(q)this.ev('echo',o,q)}if(ch.d){const a=arr(s.d),f=int(a[11],0,31,0);if(a.length<16){o.dm=null;o.dx=null}else o.dm={id:int(a[0],1,4e9,1),reg:int(a[1],0,9,0),f0:int(a[2],1,9999,1),f:int(a[3],1,9999,1),st:int(a[4],0,4,0),sb:int(a[5],0,1e10,0),rd:!!a[6],hp:int(a[7],0,100,100),x:num(a[8],-300,300)/20,z:num(a[9],-300,300)/20,a:num(a[10],0,700)/100,dn:f&1,ds:f>>1&1,sh:f>>2&1,hd:f>>3&1,day:f>>4&1,uc:int(a[12],0,1e9,0),bits:int(a[13],0,0x7fffffff,0),ins:int(a[14],0,7,0),hc:num(a[15],0,1e9)}}
    if(ch.dd)o.dd=arr(s.dd).slice(0,34).map(v=>num(v,0,9e14));if(ch.bd){const q=openBand(s.bd),w=o.bd;o.bd=q;this.ev('band',o,q,w)}if(ch.b){o.call=arr(s.b);if(!first&&o.call.length)this.ev('horn',o,o.call)}}
  /* 받은 자취를 조금 뒤에서 부드럽게 따라간다 */
  move(dt){const T=performance.now()-150;for(const o of this.P.values()){const b=o.buf;if(!b.length)continue;let i=b.length-1;while(i>0&&b[i].t>T)i--;const a=b[i],c=b[i+1]||a;let x,y,z,yaw;if(c===a){const e=Math.min(.35,Math.max(0,(T-a.t)/1000)),k=a.s>.5?1:0;x=a.x+Math.sin(a.a)*a.s*e*k;z=a.z+Math.cos(a.a)*a.s*e*k;y=a.y+(a.m==='air'||a.m==='glide'?a.v*e:0);yaw=a.a}else{const u=clamp((T-a.t)/Math.max(1,c.t-a.t));x=a.x+(c.x-a.x)*u;y=a.y+(c.y-a.y)*u;z=a.z+(c.z-a.z)*u;let d=(c.a-a.a)%6.28318;if(d>3.14159)d-=6.28318;if(d<-3.14159)d+=6.28318;yaw=a.a+d*u}
      const far=Math.hypot(x-o.x,z-o.z)>18,k=far?1:1-Math.exp(-14*dt);o.x+=(x-o.x)*k;o.y+=(y-o.y)*k;o.z+=(z-o.z)*k;let e=(yaw-o.yaw)%6.28318;if(e>3.14159)e-=6.28318;if(e<-3.14159)e+=6.28318;o.yaw+=e*(1-Math.exp(-12*dt));o.turn=e/Math.max(dt,.001)*.1;o.mode=c.m;o.sp=c.s;o.vy=c.v;o.et=(o.et||0)+dt}}}
