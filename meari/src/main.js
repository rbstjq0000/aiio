// 시작
import{View}from'./view.js';import{Me}from'./me.js';import{Cam}from'./cam.js';import{I,bind,read}from'./input.js';import{Sound}from'./sound.js';import{Avatar}from'./avatar.js';import*as P from'./places.js';import*as C from'./clock.js';import{clamp}from'./base.js';
const cv=document.getElementById('c'),wait=()=>new Promise(r=>setTimeout(r));
const V=new View(cv,window.QUAL??2),me=new Me(),cam=new Cam(V.c),snd=new Sound();me.ph=()=>snd.phase().beat;
let t0=performance.now();for(const p of V.load()){if(performance.now()-t0>30){await wait();t0=performance.now()}}await V.plant();bind(cv);
const av=new Avatar(V.s,{b:0,t:0,h:1,n:1,i:1,u:0});me.at(P.PIER[0],P.PIER[1],P.PIER[2]+Math.PI);cam.snap(me);
const w={};export function step(dt){const i=read(),y=cam.yaw,s=Math.sin(y),c=Math.cos(y);w.wx=-s*i.my+c*i.mx;w.wz=-c*i.my-s*i.mx;w.run=i.run;w.jump=i.jump;i.jump=0;w.held=i.jumpHeld;let n=Math.min(4,Math.max(1,Math.ceil(dt/.017)));for(let k=0;k<n;k++){me.step(dt/n,w);w.jump=0}}
window.G={V,me,cam,snd,av,P,C,I,step,w,frame(dt,t){const ph=snd.phase();av.update(dt,{mode:me.mode==='climb'?'climb':me.mode,sp:me.mode==='climb'?me.cs:me.sp,vy:me.mode==='walk'?0:me.vy,turn:me.turn,beat:ph.beat,bar:ph.bar});av.place(me.x,me.y,me.z,me.yaw);cam.update(dt,me,I,C.now());V.draw(dt,t??C.dayT(),C.now()%8000,ph.beat,me,snd)}};
V.size();window.READY=1;
if(!window.STOP){let l=performance.now();const loop=n=>{const dt=clamp((n-l)/1000,.001,.05);V.pace((n-l)/1000);l=n;step(dt);window.G.frame(dt);requestAnimationFrame(loop)};requestAnimationFrame(loop)}
