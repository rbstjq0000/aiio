// 온 게임이 같이 쓰는 것들
export const G={V:null,L:null,me:null,ui:null,snd:null,fx:null,T:null,S:null,pals:[],folk:[],hour:14,wet:0,mode:'',lamp:[],where:''};
const ev=new Map();
export const on=(k,f)=>{let a=ev.get(k);if(!a)ev.set(k,a=[]);a.push(f);return()=>{const i=a.indexOf(f);if(i>=0)a.splice(i,1)}};
export const fire=(k,...a)=>{for(const f of[...(ev.get(k)||[])])f(...a)};
