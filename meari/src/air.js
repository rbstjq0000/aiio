// 떠오르는 바람. 물기둥, 바람기둥, 뜨거운 모래바람. 때는 노래의 마디에 맞춘다
import{height,REG,RI,region,slope}from'./island.js';import{BAR}from'./song.js';import{now}from'./clock.js';import{rng,clamp,smooth}from'./base.js';import{RIBS,GEY,SEAT}from'./places.js';
const SEATS=REG.map(r=>SEAT[r.id]);let UP=()=>0;export const wakeBy=f=>{UP=f};
export const AIRS=[]; // {x,z,r,y0,y1,p,kind,on()}
const cell=new Map(),C=64,key=(x,z)=>Math.floor(x/C)*4096+Math.floor(z/C);
const add=a=>{AIRS.push(a);for(let i=-1;i<=1;i++)for(let j=-1;j<=1;j++){const k=key(a.x+i*C,a.z+j*C);cell.has(k)||cell.set(k,[]);const L=cell.get(k);if(!L.includes(a))L.push(a)}return a};
export function start(){
  // 샘은 네 마디에 한 번, 큰 숨구멍은 여덟 마디에 한 번 뿜는다
  GEY.forEach(([x,y,z,r,big],i)=>add(big?{x,z,r:r*.8,y0:y-2,y1:y+118,p:21,k:'gey',big:1,i,on:s=>{const b=(s/BAR)%8;return b<2.6?Math.min(1,b*4,(2.6-b)*3):0},pre:s=>{const b=(s/BAR)%8;return smooth(7,8,b)}}:{x,z,r:r*1.1,y0:y-1,y1:y+42,p:15,k:'gey',i,on:s=>{const b=(s/BAR+i*.75)%4;return b<1.5?Math.min(1,b*5,(1.5-b)*4):0},pre:s=>{const b=(s/BAR+i*.75)%4;return smooth(3.4,4,b)}}));
  const one=()=>1;for(const[x,z,r,h]of[[-1404,346,8,140],[-1150,196,8,110],[-1010,40,8,120],[-930,-40,8,150],[-700,-120,8,80],[-560,-150,8,90],[-846,214,7,46],[-660,60,7,52],[-420,60,6,60],[-205,40,8,84],[-90,190,6,56],[0,-40,8,150],[-250,-120,9,170],[90,-140,8,190],[330,-160,9,170],[520,-120,9,150],[250,110,7,60],[420,250,7,50],[600,100,7,60],[-350,470,7,60],[-215,560,8,66],[-370,700,8,62],[-180,800,8,66],[-300,960,8,62],[-262,330,7,70],[1236,-120,8,120],[1330,-190,8,120],[1500,-300,8,110],[1590,-420,8,110],[1290,190,7,60],[1500,250,7,56],[1580,330,7,60]]){const y=height(x,z);if(y<-3)continue;add({x,z,r:Math.max(r,7.5),y0:Math.max(y,0)-1,y1:Math.max(y,0)+Math.max(h,104),p:h>130?12:10.5,k:'wind',on:one})}
  SEATS.forEach(([x,z,R],i)=>{const y=height(x,z);add({x,z,r:R*.62,y0:y-1,y1:y+130,p:11.5,k:'wake',i,on:()=>UP(i)?1:0})});
  const r=rng(303);for(let i=0,n=0;i<400&&n<12;i++){const x=640+r()*640,z=-200+r()*330;if(region(x,z)!==RI.sand||slope(x,z)>.4)continue;if(AIRS.some(a=>Math.hypot(a.x-x,a.z-z)<85))continue;n++;const y=height(x,z);if(y<1)continue;add({x,z,r:7.5,y0:y-1,y1:y+100,p:10,k:'heat',on:one})}
  return AIRS}
/* 그 자리에서 위로 밀어 주는 빠르기 */
let hit=null;export const last=()=>hit;
export function lift(x,y,z,s=now()){hit=null;const L=cell.get(key(x,z));let v=0;if(L)for(const a of L){if(y<a.y0||y>a.y1)continue;const d=Math.hypot(x-a.x,z-a.z);if(d>a.r)continue;const o=a.on(s);if(!o)continue;const p=a.p*o*smooth(a.y1,a.y1-9,y)*smooth(a.r,a.r*.72,d);if(p>v){v=p;hit=a}}return v}
