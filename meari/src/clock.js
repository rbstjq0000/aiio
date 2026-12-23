// 모두가 함께 쓰는 시계. 같은 순간에는 누구에게나 같은 해, 같은 박자
import{BAR,FORM}from'./song.js';import{lerp}from'./base.js';
export const DAY=2400; // 섬의 하루는 40분
let off=0;export const shift=s=>{off=s};export const now=()=>Date.now()/1000+off;
/* 하루의 흐름: 앞은 지난 비율, 뒤는 해의 자리(0 한밤, .5 한낮). 노을과 새벽은 천천히, 한낮과 한밤은 빨리 */
const TL=[[0,.262],[.05,.30],[.40,.66],[.52,.735],[.62,.79],[.67,.84],[.90,1.17],[.96,1.225],[1,1.262]];
export const dayT=(s=now())=>{const p=((s%DAY)+DAY)%DAY/DAY;let i=0;while(i<TL.length-2&&TL[i+1][0]<=p)i++;const a=TL[i],b=TL[i+1];return lerp(a[1],b[1],(p-a[0])/(b[0]-a[0]))%1};
export const dayNo=(s=now())=>Math.floor(s/DAY);
/* 다음 노을(광장 합주)까지 남은 초 */
export const DUSK=.52;export const toDusk=(s=now())=>{const p=((s%DAY)+DAY)%DAY/DAY;return((DUSK-p+1)%1)*DAY};
export const part=(t=dayT())=>t<.215||t>.83?'밤':t<.29?'새벽':t<.45?'아침':t<.62?'낮':t<.73?'늦은 낮':'노을';
export const bars=(s=now())=>s/BAR;export const formBar=(s=now())=>Math.floor(s/BAR)%FORM;
/* 실제 날짜(한국 시각 새벽 5시에 바뀐다) */
export const today=()=>Math.floor((Date.now()/1000+off+4*3600)/86400);
