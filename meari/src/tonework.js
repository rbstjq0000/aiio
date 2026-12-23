// 악기 소리를 뒤에서 만든다
import{KIT,FX,drums,hall}from'./tone.js';
const out=(k,n,i,d)=>postMessage([k,n,i,d],[d.buffer]);
drums().forEach((d,i)=>out('D','',i,d));hall().forEach((d,i)=>out('H','',i,d));
for(const k of['wave','wind','st_wood','st_grass','st_stone','puff','gull','brush'])out('F',k,0,FX[k]());
const A=['pad','harp','bass','reed','celesta'],B=['flute','guitar','marimba','piano','string','voice'];
for(const k of A)for(const m of KIT[k].r)out('K',k,m,KIT[k].f(m));postMessage(['core']);
for(const k of B)for(const m of KIT[k].r)out('K',k,m,KIT[k].f(m));
for(const k in FX)if(!['wave','wind','st_wood','st_grass','st_stone','puff','gull','brush'].includes(k))out('F',k,0,FX[k]());postMessage(['done']);
