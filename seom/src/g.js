// 온 게임이 같이 쓰는 것들
export const G={mode:'hand',where:'home',now:()=>Date.now(),L:null,W:null,V:null,H:null,me:null,net:null,st:null,ui:null,snd:null,fx:null,pals:null,lit:[]};
const ev=new Map();
export const on=(k,f)=>{let a=ev.get(k);if(!a)ev.set(k,a=[]);a.push(f)};
export const fire=(k,...a)=>{for(const f of ev.get(k)||[])f(...a)};
