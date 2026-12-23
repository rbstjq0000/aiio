// 악기 소리를 뒤에서 만든다. 급한 것부터
import{KIT,FX,drums,hall}from'./tone.js';
const out=(k,n,i,d)=>postMessage([k,n,i,d],[d.buffer]),F0=['tap'].concat(['chop','mine','dig','rustle','pop','plop','hammer','thud','fall','crack','st_grass','st_sand','st_wood','st_stone','splash','swish','pour','plant','wave']).filter(k=>FX[k]);
for(const k of F0)out('F',k,0,FX[k]());drums().forEach((d,i)=>out('D','',i,d));hall(2.6).forEach((d,i)=>out('H','',i,d));
const A=['bass','guitar','marimba','pad'],B=['reed','flute','celesta','piano','harp','string','voice'];
for(const k of A)for(const m of KIT[k].r)out('K',k,m,KIT[k].f(m));postMessage(['core']);
for(const k of B)for(const m of KIT[k].r)out('K',k,m,KIT[k].f(m));
for(const k in FX)if(!F0.includes(k))out('F',k,0,FX[k]());postMessage(['done']);
