// 내 몸. 달리기, 박자 뛰기, 기어오르기, 헤엄, 우산 활공, 잎 썰매
import{ground,norm}from'./world.js';import*as S from'./solid.js';import{lift,last}from'./air.js';import{region,road,RI}from'./island.js';import{clamp,damp,lerp,angDiff,smooth,TAU}from'./base.js';import T from'./three.js';
export const RUN=7.2,FAST=10.8,G=23,HOP=8.2,BEAT=60/84,STEEP=.60;
const N=new T.Vector3(),out=[0,0,0,0,null];
export class Me{constructor(){Object.assign(this,{x:0,y:0,z:0,vx:0,vy:0,vz:0,yaw:0,mode:'walk',st:100,max:100,rest:0,coy:0,chain:0,flow:0,airT:0,turn:0,tilt:0,roll:0,nx:0,nz:0,sp:0,sled:0,puff:0,wet:0,slow:1,hold:0,ev:[],abil:{},ph:null,stuck:0,look:0,lastJ:-9,mul:{run:1,use:1,glide:0,jump:1,swim:1},wr:false,onw:0});this.t=0}
  at(x,z,yaw,y){this.x=x;this.z=z;this.y=y??Math.max(ground(x,z),S.top(x,z,1e4,0));this.yaw=yaw??this.yaw;this.vx=this.vy=this.vz=0;this.mode='walk';this.ev.push(['at'])}
  say(...a){this.ev.push(a)}
  floor(step=.55){let g=ground(this.x,this.z);this.onw=0;if(this.wr&&g<.03){g=.03;this.onw=1}const t=S.top(this.x,this.z,this.y,step);this.fh=t>g?S.hit:null;return t>g?t:g}
  use(n){this.st=Math.max(0,this.st-n*this.mul.use);this.rest=.55;return this.st>0}
  /* w: 가고 싶은 쪽(세계 좌표) wx,wz 0..1, run, jump(방금 누름), held, c 화면 돌림 */
  step(dt,w){this.t+=dt;const m=this.mode;this.wr=!!this.abil.water&&w.run&&Math.hypot(w.wx,w.wz)>.3&&this.st>2&&(m==='walk'||m==='air')&&this.sp>3.6;this.jb=w.jump?.16:Math.max(0,(this.jb||0)-dt);const o=this.y;this[m](dt,w);if(this.mode==='walk'||this.mode==='swim')this.coy=.11;else this.coy=Math.max(0,this.coy-dt);
    this.rest-=dt;if(this.rest<=0&&this.mode!=='climb')this.st=Math.min(this.max,this.st+dt*(this.mode==='walk'?34:16));this.sp=Math.hypot(this.vx,this.vz);this.flow=Math.max(0,this.flow-dt*.32);this.fall=this.y-o;
    if(!(this.x>-2040&&this.x<2040&&this.z>-2040&&this.z<2040)||!isFinite(this.x+this.y+this.z)){this.say('lost')}}
  face(a,k,dt){const d=angDiff(this.yaw,a),q=d*(1-Math.exp(-k*dt));this.yaw+=q;this.turn=damp(this.turn,q/dt,10,dt)}
  slide2(dt){ // 벽에 밀려나며 움직이기
    const n=Math.max(1,Math.ceil(Math.hypot(this.vx,this.vz)*dt/.3));let h=null;for(let i=0;i<n;i++){const x=this.x+this.vx*dt/n,z=this.z+this.vz*dt/n;const q=S.push(x,z,this.y,.33,1.2,out);this.x=out[0];this.z=out[1];if(q){h=q;this.nx=out[2];this.nz=out[3];const v=this.vx*this.nx+this.vz*this.nz;if(v<0){this.vx-=this.nx*v;this.vz-=this.nz*v}}}return h}
  jump(w,b=0){const on=this.ph?Math.min(this.ph(),1-this.ph())*BEAT<.135:false;const keep=this.t-this.lastJ<BEAT*1.55&&this.landT!=null&&this.t-this.landT<.24;this.chain=on?(keep||this.chain===0?this.chain%3+1:1):0;let v=HOP;if(this.chain===3){v=HOP*2*this.mul.jump;this.say('jump',3)}else if(this.chain)this.say('jump',this.chain);else this.say('jump',0);if(on)this.flow=Math.min(1,this.flow+.34);this.vy=v+b;this.lastJ=this.t;this.jb=0;this.coy=0;this.airT=0;this.mode='air';this.puff=0;this.wasSled=this.sled>.5;this.sled=0}
  /* ── 땅 ── */
  walk(dt,w){const mag=Math.hypot(w.wx,w.wz),gr=ground(this.x,this.z),onw=this.wr&&gr<.03,g0=onw?.03:gr,gy=lift(this.x,this.y+.6,this.z);if(gy>12&&last()?.k==='gey'){this.vy=gy*.8;this.mode='air';this.airT=.1;this.gy=1;this.say('geyser');return}if(onw)N.set(0,1,0);else norm(this.x,this.z,N);const land=!this.fh;this.sl=N.y;if(onw)this.use(dt*4);
    // 물에 들어가면 헤엄
    if(g0<-.95&&this.y<-.2&&land){this.mode='swim';this.say('splash',.4);return}
    const deep=g0<-.1&&land?lerp(1,.55,clamp(-g0/.95)):1;this.wet=deep<1?1:0;
    // 가파르면 기어오른다
    if(land&&N.y<STEEP){const up=-(w.wx*N.x+w.wz*N.z);if(mag>.2&&up>.1&&this.st>4){this.mode='climb';this.surf='land';this.say('climb');return}
      const k=1/Math.hypot(N.x,N.z);if(w.run&&!w.play&&g0>.3){this.mode='slide';this.sled=1;this.vx+=N.x*k*3;this.vz+=N.z*k*3;this.yaw=Math.atan2(N.x,N.z);this.say('sled');return}this.vx=damp(this.vx,N.x*k*7,5,dt);this.vz=damp(this.vz,N.z*k*7,5,dt);this.x+=this.vx*dt;this.z+=this.vz*dt;this.slide2(0);this.y=this.floor(1.2);this.face(Math.atan2(this.vx,this.vz),5,dt);if(this.jb>0)this.jump(w);return}
    let top=w.run&&this.st>0&&!w.play?FAST:RUN;if(w.play)top=3.4;if(w.slow)top=Math.min(top,w.slow);top*=(1+this.flow*.28)*deep*(w.boost||1)*this.mul.run;
    if(w.run&&mag>.3&&!w.play&&this.sp>5){this.use(dt*7)}
    if(mag>.05){const a=(N.x*w.wx+N.z*w.wz)/mag;top*=clamp(1+a*(a<0?.75:.35),.5,1.2)}
    const K=mag>.05?(this.sp>top*1.05?3.5:11):13;this.vx=damp(this.vx,w.wx*top,K,dt);this.vz=damp(this.vz,w.wz*top,K,dt);if(mag>.05)this.face(Math.atan2(w.wx,w.wz),13,dt);else this.turn=damp(this.turn,0,10,dt);
    const h=this.slide2(dt);const f=this.floor(.58);
    // 벽에 밀어붙이면 매달린다
    if(h&&mag>.5&&h.y1!==undefined||h&&h.ball){const into=-(w.wx*this.nx+w.wz*this.nz);this.lean=into>.55?(this.lean||0)+dt:0;if(this.lean>.13&&this.st>8&&!h.nc&&this.tall(h)>this.y+.9){this.grab();return}}else this.lean=0;
    if(f<this.y-.62){this.mode='air';this.airT=0;this.vy=0;this.chain=this.chain||0;return}
    const up=f-this.y;this.y=up>0?damp(this.y,f,up>.25?22:34,dt):f;if(up>0&&this.y<f-.35)this.y=f-.35;this.vy=0;
    // 통통 버섯
    if(this.fh&&this.fh.b){this.bounce(this.fh);return}
    // 내리막에서 달리면 잎 썰매
    const dn=this.sp>.1?(N.x*this.vx+N.z*this.vz)/this.sp:0;this.dn=land?dn:0;if(w.run&&land&&dn>.17&&this.sp>7.4&&!w.play&&g0>.3){this.sq=(this.sq||0)+dt;if(this.sq>.22){this.mode='slide';this.sled=1;this.say('sled')}}else this.sq=0;
    if(this.jb>0)this.jump(w)}
  bounce(o){const p=this.ph?Math.min(this.ph(),1-this.ph())*BEAT<.14:0;this.vy=(o.bv||15.5)*(p?1.22:1);this.mode='air';this.airT=0;this.chain=0;this.say('bounce',p?1:0,o)}
  tall(h){return h.ball?h.y+h.ball:h.y1}
  grab(){this.mode='climb';this.surf='wall';this.vx=this.vz=this.vy=0;this.yaw=Math.atan2(-this.nx,-this.nz);this.hop=0;this.say('climb')}
  /* ── 공중 ── */
  air(dt,w){this.airT+=dt;const mag=Math.hypot(w.wx,w.wz);const up=lift(this.x,this.y,this.z);const vt=this.vy;this.vy-=G*dt*(this.vy<0?1.02:1);if(up>12&&last()?.k==='gey'){this.vy=damp(this.vy,up,9,dt);if(!this.gy){this.gy=1;this.say('geyser')}}else this.gy=0;this.vy=Math.max(this.vy,-34);
    const s0=Math.max(this.sp,RUN),top=this.wasSled?Math.max(s0,8):Math.min(s0,FAST*1.35);if(mag>.05){this.vx=damp(this.vx,w.wx*top,this.wasSled?1.2:3.2,dt);this.vz=damp(this.vz,w.wz*top,this.wasSled?1.2:3.2,dt);this.face(Math.atan2(w.wx,w.wz),7,dt)}
    const h=this.slide2(dt);if(h&&mag>.4&&this.vy<5&&this.st>6&&!h.nc&&-(w.wx*this.nx+w.wz*this.nz)>.45&&this.tall(h)>this.y+.5&&this.airT>.12){this.grab();return}
    this.y+=this.vy*dt;const f=this.floor(this.vy<=0?Math.max(.3,-this.vy*dt+.12):-.1);if(this.jb>0&&this.coy>0&&this.vy<=0){this.jump(w);return}
    if(this.jb>0&&this.airT>.09&&this.y-f>1.1){this.jb=0;if(this.abil.puff&&!this.puff&&!w.dn){this.puff=1;this.vy=Math.max(this.vy,0)+9.4*this.mul.jump;this.say('puff');return}this.mode='glide';this.say('open');return}
    if(this.y<=f){if(!this.fh&&f<-.95){this.mode='swim';this.say('splash',clamp(-vt/18));this.y=Math.max(this.y,-1.2);return}this.y=f;const v=-vt;if(this.fh&&this.fh.b&&v>1){this.bounce(this.fh);return}this.vy=0;this.landT=this.t;this.mode='walk';this.say('land',v);norm(this.x,this.z,N);if(this.wasSled&&w.run&&!this.fh&&this.sp>6){this.mode='slide';this.sled=1}this.wasSled=0}
    else if(this.y<-.5&&ground(this.x,this.z)<-.95){this.mode='swim';this.say('splash',clamp(-vt/18))}}
  /* ── 우산 ── */
  glide(dt,w){const mag=Math.hypot(w.wx,w.wz),fx=Math.sin(this.yaw),fz=Math.cos(this.yaw),al=mag>.05?(w.wx*fx+w.wz*fz):0,up=lift(this.x,this.y,this.z),col=up>1?last():null;/* 바람기둥 안에서 손을 놓으면 그 자리에서 떠오른다 */this.gs=damp(this.gs??Math.max(this.sp,8),mag<.05?col?1.2:9:al<-.35?5.8:lerp(11,14.6,w.run?1:0)*(this.abil.wind?1.18:1),col&&mag<.05?3.2:1.15,dt);let sink=(mag<.05?-1.35:al<-.35?-1.15:w.run?-2.9:-1.5)*(1-this.mul.glide)*(this.abil.wind?.86:1);
    if(mag>.05&&al>-.6){const d=clamp(angDiff(this.yaw,Math.atan2(w.wx,w.wz)),-1.2,1.2);this.turn=damp(this.turn,d*2.1,5,dt)}else this.turn=damp(this.turn,0,4,dt);this.yaw+=this.turn*dt;if(up>1&&!this.up)this.say('lift');this.up=up>1;this.vy=damp(this.vy,sink+(up?up+1.5:0),up?2.6:3.4,dt);
    const k=1-Math.exp(-3.2*dt);this.vx+=(Math.sin(this.yaw)*this.gs-this.vx)*k;this.vz+=(Math.cos(this.yaw)*this.gs-this.vz)*k;if(col&&mag<.05){this.vx+=(col.x-this.x)*1.6*dt;this.vz+=(col.z-this.z)*1.6*dt}const h=this.slide2(dt);if(h&&mag>.3&&-(w.wx*this.nx+w.wz*this.nz)>.5&&this.st>6&&!h.nc&&this.tall(h)>this.y+.5){this.say('close');this.grab();return}
    this.y+=this.vy*dt;const f=this.floor(.35);if(this.jb>0){this.jb=0;this.mode='air';this.airT=.2;this.say('close');return}
    if(this.y<=f){this.y=f;this.vy=0;this.say('close');if(!this.fh&&f<-.9){this.mode='swim';this.say('splash',.3)}else{this.mode='walk';this.landT=this.t;this.say('land',3)}}else if(this.y<-.45&&ground(this.x,this.z)<-.95){this.say('close');this.mode='swim';this.say('splash',.3)}}
  /* ── 오르기 ── */
  climb(dt,w){const mag=Math.hypot(w.wx,w.wz),q=w.run&&mag>.1?1.7:1;if(this.surf==='land'){norm(this.x,this.z,N);const k=1/Math.max(.05,Math.hypot(N.x,N.z)),ux=-N.x*k,uz=-N.z*k;if(N.y>STEEP+.05){this.mode='walk';this.vx=ux*3;this.vz=uz*3;return}if(!this.use(dt*(this.abil.ice?.5:1)*(mag>.1?5.5*q*q:.8))){this.mode='walk';this.vx=-ux*4;this.vz=-uz*4;this.say('tired');return}
      const v=2.5*q*Math.max(.24,N.y);this.vx=w.wx*v;this.vz=w.wz*v;const h=this.slide2(dt);const y=ground(this.x,this.z);this.vy=(y-this.y)/dt;this.y=y;this.face(Math.atan2(ux,uz),9,dt);this.cs=mag*2.5*q;if(this.jb>0){this.jb=0;if(this.use(9)){this.vx=-ux*5;this.vz=-uz*5;this.vy=8;this.mode='air';this.airT=0;this.chain=0;this.say('jump',0)}}return}
    // 벽: 앞으로 밀면 위로, 옆으로 밀면 옆으로
    const into=-(w.wx*this.nx+w.wz*this.nz),tx=-this.nz,tz=this.nx,side=w.wx*tx+w.wz*tz;if(!this.use(dt*(this.abil.ice?.5:1)*(mag>.1?5.5*q*q:.8))){this.mode='air';this.airT=.2;this.vx=this.nx*2;this.vz=this.nz*2;this.vy=0;this.say('tired');return}
    const v=2.7*q;this.hop=Math.max(0,this.hop-dt*22);const dy=(into*v+this.hop)*dt;this.y+=dy;this.vy=dy/dt;const px=this.x+(tx*side*v-this.nx*2.4)*dt-this.nx*.0,pz=this.z+(tz*side*v-this.nz*2.4)*dt;const h=S.push(px,pz,this.y,.33,1.2,out);
    this.x=out[0];this.z=out[1];if(h){this.nx=lerp(this.nx,out[2],.4);this.nz=lerp(this.nz,out[3],.4);const l=Math.hypot(this.nx,this.nz)||1;this.nx/=l;this.nz/=l}this.cs=Math.hypot(into,side)*v;this.face(Math.atan2(-this.nx,-this.nz),12,dt);const g=ground(this.x,this.z);if(this.y<=g+.02&&into<=0){this.y=g;this.mode='walk';return}
    // 꼭대기
    const lost=!h?(this.gap=(this.gap||0)+dt):(this.gap=0);const a=this.x-this.nx*.62,b=this.z-this.nz*.62,t=Math.max(S.top(a,b,this.y,1.35),ground(a,b));if(t>this.y-.6&&t<this.y+1.35&&(!h||this.tall(h)<this.y+1.05)){if(!S.push(a,b,t+.02,.25,1,out)){this.x=a;this.z=b;this.y=t;this.vx=-this.nx*3;this.vz=-this.nz*3;this.vy=0;this.mode='walk';this.landT=this.t;this.say('top');return}}if(lost>.3){this.mode='air';this.airT=.15;this.vy=Math.max(0,this.vy);this.gap=0;return}
    if(this.jb>0){this.jb=0;if(w.dn||into<-.3){this.vx=this.nx*6;this.vz=this.nz*6;this.vy=6.5;this.mode='air';this.airT=0;this.yaw=Math.atan2(this.nx,this.nz);this.say('jump',0)}else if(this.use(11)){this.hop=7.5;this.say('hop')}}}
  /* ── 헤엄 ── */
  swim(dt,w){const mag=Math.hypot(w.wx,w.wz),fast=w.run&&this.st>0&&mag>.2;if(fast&&!this.abil.swim)this.use(dt*8);const v=(fast?6.2:3.8)*mag*(this.abil.swim?1.35:1)*this.mul.swim;const l=mag||1;this.vx=damp(this.vx,w.wx/l*v,3.2,dt);this.vz=damp(this.vz,w.wz/l*v,3.2,dt);if(mag>.05)this.face(Math.atan2(w.wx,w.wz),6,dt);const h=this.slide2(dt);this.wet=1;if(h&&mag>.4&&-(w.wx*this.nx+w.wz*this.nz)>.5&&this.tall(h)>this.y+.9&&this.st>8&&!h.nc){this.lean=(this.lean||0)+dt;if(this.lean>.2){this.grab();return}}else this.lean=0;
    this.y=damp(this.y,-.52,6,dt);this.vy=0;const g=ground(this.x,this.z);if(g>-.8){this.mode='walk';this.y=Math.max(g,this.y);return}const t=S.top(this.x,this.z,this.y,.7);if(t>-.7){this.mode='walk';this.y=t;return}if(this.jb>0){this.jb=0;this.vy=7.2;this.mode='air';this.airT=0;this.y+=.1;this.chain=0;this.say('splash',.35)}}
  /* ── 잎 썰매 ── */
  slide(dt,w){norm(this.x,this.z,N);const mag=Math.hypot(w.wx,w.wz);const g0=ground(this.x,this.z);if(g0<-.1){this.mode=g0<-.95?'swim':'walk';this.sled=0;this.say('unsled');this.say('splash',.6);return}const r=region(this.x,this.z),fr=r===RI.ridge?.055:r===RI.sand?.075:.12;const gx=N.x*G*.92,gz=N.z*G*.92;let v=this.sp;const d=mag>.05?clamp(angDiff(this.yaw,Math.atan2(w.wx,w.wz)),-1.3,1.3):0;this.turn=damp(this.turn,d*lerp(2.6,1.5,clamp(v/24)),7,dt);this.yaw+=this.turn*dt;const fx=Math.sin(this.yaw),fz=Math.cos(this.yaw);this.vx+=gx*dt;this.vz+=gz*dt;const al=this.vx*fx+this.vz*fz,sx=this.vx-fx*al,sz=this.vz-fz*al,gk=Math.exp(-3.6*dt),dr=Math.exp(-(fr+.0042*Math.abs(al)*(this.abil.sled?.7:1))*dt);this.vx=(fx*al*dr+sx*gk);this.vz=(fz*al*dr+sz*gk);v=Math.hypot(this.vx,this.vz);if(v>30){this.vx*=30/v;this.vz*=30/v}
    const h=this.slide2(dt),f=this.floor(.8),drop=this.y-f;if(h&&this.sp-Math.hypot(this.vx,this.vz)>5)this.say('bump');const vyG=(f-this.y)/dt;
    if(drop>.10&&this.vyP!=null&&this.vyP-G*dt>vyG+.6){this.vy=this.vyP;this.y+=this.vy*dt;this.mode='air';this.airT=0;this.wasSled=1;this.sled=0;this.vyP=null;this.say('fly');return}this.vyP=clamp(vyG,-30,16);this.y=f;this.vy=0;
    if(this.fh&&this.fh.b){this.bounce(this.fh);return}if(this.jb>0){const b=clamp(this.vyP*.55,0,7);this.vyP=null;this.jump(w,b);this.wasSled=1;return}
    this.off=(!w.run||v<4.2)?(this.off||0)+dt:0;if(this.off>.16||N.y<STEEP-.12&&v<3){this.mode='walk';this.sled=0;this.vyP=null;this.off=0;this.say('unsled')}}}
