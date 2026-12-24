// 나. 걷고, 뛰고, 우산 펴고 떠다니고, 뭘 들고 다닌다
import{G,fire}from'./g.js';import{Avatar}from'./avatar.js';import{KIND}from'./land.js';import{clamp,damp,angDiff,lerp}from'./base.js';import{gaze,tocam}from'./folk.js';
const KEY=Object.keys(KIND),SND={dirt:'dirt',yard:'dirt',grass:'grass',wood:'wood',room:'wood'};
export class Me{
  constructor(look){Object.assign(this,{x:0,z:0,y:0,yaw:.8,vy:0,vx:0,vz:0,sp:0,turn:0,path:null,emo:null,et:0,air:0,step:0,lock:0,hold:'',lift:0,act:null,rate:1,up:0,trail:[],gl:0,coy:0,umb:0,ax:0,az:0});this.a=new Avatar(G.V.s,look);this.a.u.uOwn.value=1}
  dress(l){this.a.dress(l)}
  spawn(x,z,yaw=.8,y){this.x=x;this.z=z;this.y=G.L.floor(x,z,y??G.L.ground(x,z)+.1);this.yaw=yaw;this.want=null;this.vx=this.vz=this.vy=0;this.path=null;this.emo=null;this.trail=[];this.safe=[x,this.y,z];this.draw(.016)}
  face(x,z){if(Math.hypot(x-this.x,z-this.z)>.05)this.want=Math.atan2(x-this.x,z-this.z)}
  /* 걸어가서 하기 */
  go(x,z,reach=.4,then){const P=G.L.route(this.x,this.z,x,z,reach);if(!P||(!P.ok&&P.d>2.6)){if(Math.hypot(x-this.x,z-this.z)<=reach+.5){then?.();return true}fire('noway');return false}if(!P.length){then?.();return true}this.path={P,i:0,then,x,z,reach,t:0,ok:P.ok};return true}
  stop(){this.path=null;this.vx=this.vz=0}
  jump(){if(this.lock||this.carry?.nojump)return;if(!this.air||this.coy>0){this.vy=this.carry?5.4:7.2;this.air=1;this.coy=0;this.path=null;fire('jump');G.snd?.play('swish',.35,1.3)}}
  update(dt,I){const L=G.L;let mx=I.mx,mz=I.my,mag=Math.min(1,Math.hypot(mx,mz));this.et+=dt;if(this.lock)mag=0;if(mag>.2){this.path=null;this.emo=null}
    let dx=0,dz=0;const vy=G.V.face??G.V.yaw;if(mag>.05){const l=Math.hypot(mx,mz);mx/=l;mz/=l;dx=mx*Math.cos(vy)-mz*Math.sin(vy);dz=-mx*Math.sin(vy)-mz*Math.cos(vy)}
    else if(this.path){const p=this.path;p.t+=dt;const q=p.P[p.i],d=Math.hypot(q[0]-this.x,q[1]-this.z);if(d<.22||(p.i<p.P.length-1&&d<.42)){p.i++;p.t=0}if(p.i>=p.P.length||Math.hypot(p.x-this.x,p.z-this.z)<=p.reach-.02&&Math.abs(L.floor(p.x,p.z,this.y+1)-this.y)<1){this.path=null;this.vx=this.vz=0;p.then?.()}else{const e=p.P[p.i],l=Math.hypot(e[0]-this.x,e[1]-this.z)||1;dx=(e[0]-this.x)/l;dz=(e[1]-this.z)/l;mag=p.slow||1;if(p.t>1.4){this.path=null;if(Math.hypot(p.x-this.x,p.z-this.z)<=p.reach+.9)p.then?.();else p.fail?.()}}}
    const gl=this.air&&this.vy<.6&&this.hop&&G.has?.umb&&!this.carry&&!this.noglide;this.gl=gl?1:0;let v=4.7*this.rate*(gl?1.18:1)*(this.carry?.v??1);const k=1-Math.exp(-(this.air?(gl?3.2:5):mag>.05?13:17)*dt),ox=this.vx,oz=this.vz;this.vx+=(dx*v*mag-this.vx)*k;this.vz+=(dz*v*mag-this.vz)*k;if(this.wind){this.vx+=this.wind[0]*dt;this.vz+=this.wind[1]*dt}this.ax=(this.vx-ox)/Math.max(dt,.001);this.az=(this.vz-oz)/Math.max(dt,.001);this.sp=Math.hypot(this.vx,this.vz);
    const n=Math.max(1,Math.ceil(this.sp*dt/.14));let hit=null;for(let e=0;e<n;e++){this.x+=this.vx*dt/n;this.z+=this.vz*dt/n;hit=L.push(this,.28)||hit}if(hit&&hit!==this.last)fire('bump',hit);this.last=hit;
    if(mag>.05){this.want=Math.atan2(dx,dz)}if(this.want!=null){const d=angDiff(this.yaw,this.want);this.yaw+=d*(1-Math.exp(-12*dt));this.turn=damp(this.turn,clamp(d*2,-1,1)*(this.sp>1?1:0),8,dt);if(Math.abs(d)<.01&&mag<.05)this.want=null}else this.turn=damp(this.turn,0,8,dt);
    /* 높이 */
    const f=L.floor(this.x,this.z,this.y),d=f-this.y;let up=0;for(const w of L.winds||[])if(gl&&Math.hypot(this.x-w[0],this.z-w[1])<w[2]&&this.y>w[3]&&this.y<w[4])up=w[5];this.up=up;
    if(this.air||d<-.34){if(!this.air){this.air=1;this.coy=.12;this.top=this.y}this.coy-=dt;this.vy-=(gl?0:this.vy>0?19:23)*dt;if(gl)this.vy=damp(this.vy,up||-1.25,up?3:7,dt);this.y+=this.vy*dt;if(this.vy<=0&&this.y<=f){const h=-this.vy;this.y=f;this.air=0;if(h>5){this.a.land(h);G.fx?.dust(this.x,f,this.z,6)}fire('land',h);G.snd?.foot(this.ground());this.vy=0;this.gl=0}else if(this.vy>0&&this.y<f-.0&&f<=this.y+.46){this.y=f;this.air=0;this.vy=0}}
    else{this.vy=0;this.y=d>0?Math.min(f,this.y+dt*(3+d*14)):damp(this.y,f,20,dt)}
    if(this.y<-20)this.spawn(...[this.safe[0],this.safe[2],this.yaw]);if(!this.air&&(this.st=(this.st||0)+dt)>.5){this.st=0;this.safe=[this.x,this.y,this.z]}
    if(this.sp>1&&!this.air){this.step+=this.sp*dt;if(this.step>1.4){this.step=0;fire('foot',G.wet>.3&&!this.roofed?'wet':this.ground())}}
    const t=this.trail,q=t[t.length-1];if(!q||Math.hypot(q[0]-this.x,q[2]-this.z)>.22||Math.abs(q[1]-this.y)>.25){t.push([this.x,this.y,this.z]);if(t.length>90)t.shift()}
    this.draw(dt)}
  ground(){const L=G.L,X=Math.floor(this.x),Z=Math.floor(this.z);return L.in(X,Z)&&Math.abs(L.ground(this.x,this.z)-this.y)<.2?SND[KEY[L.K[Z*L.w+X]]]||'stone':'stone'}
  draw(dt){const b=this.a;this.talk=Math.max(0,(this.talk||0)-dt);this.tk_=(this.tk_||0)+dt;b.update(dt,{mode:this.gl?'glide':this.air?'air':'walk',sp:this.sp,vy:this.air?this.vy:0,turn:this.turn,emo:this.emo,et:this.et,beat:G.beat||0,bar:G.bar||0,act:this.act,lift:this.lift,umb:this.umb,face:this.talk>0&&(!this.emo||this.emo==='sit')&&Math.sin(this.tk_*17)+Math.sin(this.tk_*11.3)*.6>0?12:this.fc,hand:this.hand,hx:G.busy&&G.spk&&G.spk!==this&&!G.spk.hide?gaze(this,G.spk):0,idle:!this.lock,tc:tocam(this)});b.place(this.x,this.y+(this.dy||0),this.z,this.yaw,this.lie?-1.45:0);if(this.sc)b.g.scale.setScalar(this.sc)}
}
