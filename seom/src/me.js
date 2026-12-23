// 나. 걷고, 뛰어오르고, 헤엄치고, 앉고, 일한다
import{G,fire}from'./g.js';import{my,buff,rest}from'./my.js';import{push,floorAt,route,STEP,free}from'./solid.js';import{PAVE,SOFT}from'./land.js';import{Body}from'./body.js';import{clamp,damp,angDiff,lerp}from'./base.js';
export class Me{
  constructor(){Object.assign(this,{x:0,z:0,y:0,yaw:.8,vy:0,mode:'walk',sp:0,vx:0,vz:0,turn:0,path:null,sit:null,job:null,emo:null,et:0,air:0,step:0,hold:'',lift:0});this.body=new Body(my.look,true)}
  spawn(x,z,yaw=.8){this.x=x;this.z=z;this.y=floorAt(G.L,x,z);this.yaw=yaw;this.vx=this.vz=0;this.path=this.sit=this.job=null;this.emo=null}
  /* 걸어가서 하기 */
  go(x,z,reach,then){const r=route(G.L,this.x,this.z,x,z,reach,G.now());if(!r||(!r.ok&&r.d>3.2)){if(Math.hypot(x-this.x,z-this.z)<=reach+.5){then?.();return true}fire('noway');return false}if(!r.P.length){then?.();return true}this.path={P:r.P,i:0,then,x,z,reach,t:0,ok:r.ok};return true}
  stop(){this.path=null}
  /* 연장 휘두르기. o: {act, tool, n 번, dur, at 맞는 때, hit(i), done, x, z} */
  work(o){this.path=null;this.stand();this.job={u:0,i:0,at:.54,dur:.55,n:1,...o};if(o.x!=null)this.face(o.x,o.z);this.emo=null;fire('work',o)}
  cancel(){if(this.job&&!this.job.sure){const j=this.job;this.job=null;j.off?.()}}
  face(x,z){const a=Math.atan2(x-this.x,z-this.z);if(Math.hypot(x-this.x,z-this.z)>.05)this.want=a}
  seat(o){this.path=this.job=null;this.emo=null;this.sit={t:0,...o,fx:this.x,fz:this.z,fy:this.y};this.want=null;fire('sit',o)}
  stand(){const s=this.sit;if(!s)return;this.sit=null;let b=null;for(let r=.7;r<2.6&&!b;r+=.35)for(let k=0;k<12;k++){const a=(s.yaw||0)+k*(k&1?1:-1)*.27,x=s.x+Math.sin(a)*r,z=s.z+Math.cos(a)*r;if(free(G.L,Math.floor(x),Math.floor(z),G.now())&&Math.abs(floorAt(G.L,x,z)-(s.g??this.y))<.8){b=[x,z];break}}if(!b)b=[s.fx,s.fz];this.x=b[0];this.z=b[1];this.y=floorAt(G.L,this.x,this.z);s.off?.();fire('stand')}
  update(dt,I){const L=G.L,now=G.now();let mx=I.mx,mz=I.my,mag=Math.hypot(mx,mz);this.et+=dt;if(this.lock)mag=0;
    if(mag>.2){if(this.sit){if(!this.sit.hard)this.stand();else mag=0}if(this.job){if(this.job.sure)mag=0;else if(this.job.i===0||this.job.loose)this.cancel();else mag=0}if(mag>.2){this.path=null;if(this.emo)this.emo=null}}
    let dx=0,dz=0;const vy=G.V.yaw;if(mag>.05&&!this.sit&&!this.job){dx=mx*Math.cos(vy)-mz*Math.sin(vy);dz=-mx*Math.sin(vy)-mz*Math.cos(vy)}
    else if(this.path&&!this.job&&!this.sit){const p=this.path;p.t+=dt;const q=p.P[p.i],d=Math.hypot(q[0]-this.x,q[1]-this.z);if(d<.24||(p.i<p.P.length-1&&d<.5)){p.i++;p.t=0}if(p.i>=p.P.length||(p.ok&&Math.hypot(p.x-this.x,p.z-this.z)<=p.reach-.02)){this.path=null;this.vx=this.vz=0;p.then?.()}else{const e=p.P[p.i],l=Math.hypot(e[0]-this.x,e[1]-this.z)||1;dx=(e[0]-this.x)/l;dz=(e[1]-this.z)/l;mag=1;if(p.t>1.6){this.path=null;if(Math.hypot(p.x-this.x,p.z-this.z)<=p.reach+.7)p.then?.()}}}
    if(this.sit){this.sat(dt);return this.draw(dt)}
    const X=Math.floor(this.x),Z=Math.floor(this.z),i=L.in(X,Z)?L.i(X,Z):0,sw=this.mode==='swim';let v=5.1*(my.gi<=0?.78:1)*(buff()==='후끈'?1.16:1)*(sw?.62:L.W[i]&&!L.U.get(i)?.72:PAVE.has(L.T[i])&&L.T[i]!==6?1.16:1);const m=Math.min(1,mag)*(mag>.05?1:0),k=1-Math.exp(-(m?13:17)*dt);this.vx+=(dx*v*(m||0)-this.vx)*k;this.vz+=(dz*v*(m||0)-this.vz)*k;this.sp=Math.hypot(this.vx,this.vz);
    if(this.sp>.05){const n=Math.ceil(this.sp*dt/.16);for(let e=0;e<n;e++){this.x+=this.vx*dt/n;this.z+=this.vz*dt/n;const h=push(L,this,.27,now);if(h===1&&this.mode==='swim')fire('edge')}this.x=clamp(this.x,.5,L.n-.5);this.z=clamp(this.z,.5,L.n-.5)}else push(L,this,.27,now);
    if(m)this.want=Math.atan2(dx,dz);if(this.want!=null){const d=angDiff(this.yaw,this.want);this.yaw+=d*(1-Math.exp(-(this.job?16:12)*dt));this.turn=damp(this.turn,clamp(d*2,-1,1)*(this.sp>1?1:0),8,dt)}else this.turn=damp(this.turn,0,8,dt);
    // 높이
    const f=floorAt(L,this.x,this.z),qx=Math.floor(this.x),qz=Math.floor(this.z),sea=L.h(qx,qz)<0&&!(L.U.get(L.i(qx,qz))?.y!=null);if(sea&&f<-.56){if(!sw){this.mode='swim';this.vy=0;fire('splash')}this.y=damp(this.y,-.50,9,dt)}
    else{if(sw){this.mode='walk';fire('splash')}const d=f-this.y;if(d>.02){this.y=Math.min(f,this.y+dt*(3.2+d*13));this.vy=0;if(d>.3&&!this.hop){this.hop=.25;fire('hop')}}else if(d<-.32||this.vy<-.2){this.vy-=25*dt;this.y+=this.vy*dt;if(this.y<=f){if(this.vy<-4)this.body.a.land(-this.vy*1.3);this.y=f;fire('land',-this.vy);this.vy=0}}else{this.y=damp(this.y,f,22,dt);this.vy=0}}
    this.hop=Math.max(0,(this.hop||0)-dt);this.air=this.y-f>.3?1:0;
    // 발소리
    if(this.sp>1&&!this.air){this.step+=this.sp*dt;if(this.step>1.45){this.step=0;fire('foot',this.mode==='swim'?'swim':L.W[i]?'wade':L.U.get(i)?'wood':L.T[i])}}
    if(this.job)this.swing(dt);this.draw(dt)}
  swing(dt){const j=this.job,a=j.u,sp=(my.gi<=0?.6:1)*(j.fast||1);j.u+=dt*sp/j.dur;if(a<j.at&&j.u>=j.at)j.hit?.(j.i);if(j.u>=1&&this.job===j){j.i++;j.u=0;if(j.i>=j.n){this.job=null;j.done?.()}}}
  sat(dt){const s=this.sit;s.t+=dt;const u=clamp(s.t/.32),e=u*u*(3-2*u);this.x=lerp(s.fx,s.x,e);this.z=lerp(s.fz,s.z,e);this.y=lerp(s.fy,s.y,e)+Math.sin(u*Math.PI)*.35;this.yaw+=angDiff(this.yaw,s.yaw||0)*(1-Math.exp(-12*dt));this.sp=0;this.vx=this.vz=0;if(s.t>.4)rest(dt*(s.rate||.8));s.tick?.(dt)}
  draw(dt){const s=this.sit,j=this.job,b=this.body,lie=s?.kind==='sleep'&&s.t>.3;const po=this.pose;b.set(j?.tool??po?.tool??(this.hold||''));
    b.update(dt,{mode:this.air?'air':this.mode,sp:this.sp,vy:this.air?this.vy:0,turn:this.turn,emo:this.emo||(s&&!lie?'sit':null),et:this.et,beat:G.beat||0,bar:G.bar||0,act:j?{k:j.act,u:j.u,c:j.c}:po?{k:po.k,u:po.u,c:po.c}:null,lift:this.lift||(!j&&this.hold?1:0),face:lie?1:s?.kind==='bath'?2:undefined,idle:!j&&!s},this.x,this.y+(lie?.16:0),this.z,this.yaw);if(lie)b.a.g.rotation.x=-1.5}
}
