// 저장. 이 기기에 적어 두고, 저장소가 있으면 거기에도 적는다
import{G}from'./g.js';
const KEY='makcha1';
export const fresh=()=>({v:1,name:'',look:{s:0,hr:'baga',hc:'#33262a',top:'tee',c1:'#e2674f'},sib:'누나',ch:'now',st:'',f:{},hue:[],coin:0,got:[],card:{},use:'',best:{},tin:[],pos:null,hour:null,set:{mus:.8,fx:.8,q:null},old:null,t:0,play:0});
export let S=fresh();
let db=null,uid='',tm=0;
const fix=o=>{const f=fresh();const r={...f,...o,look:{...f.look,...(o.look||{})},set:{...f.set,...(o.set||{})}};for(const k of['f','card','best'])if(!r[k]||typeof r[k]!=='object')r[k]={};for(const k of['hue','got','tin'])if(!Array.isArray(r[k]))r[k]=[];return r};
export const put=o=>{S=fix(o);G.set=S.set;return S};
const lget=k=>{try{return JSON.parse(localStorage.getItem(k)||'null')}catch(e){return null}};
export async function load(){const a=lget(KEY);if(a&&a.v===1)put(a);else put({});const C=window.claude;if(typeof C?.use!=='function')return;const to=(p,ms)=>Promise.race([p,new Promise((_,n)=>setTimeout(()=>n(0),ms))]);
  try{const[u,d]=await to(Promise.all([C.use('user'),C.use('db')]),7000);const id=await to(Promise.resolve(u?.id?.()),5000);if(!d||typeof id!=='string')return;uid=id;db=d;const get=async p=>{const s=await d.doc(p).get();return s.exists?s.data():null};
    const[mine,old]=await to(Promise.all([get(`data/users/${id}/bus`),get(`data/users/${id}/me`)]),7000);if(mine&&typeof mine.m==='string'){const r=JSON.parse(mine.m);if(r&&r.v===1&&(r.t||0)>(S.t||0))put(r)}
    if(!S.old&&old&&typeof old.m==='string'){const o=JSON.parse(old.m);if(o&&typeof o==='object')S.old=carry(o)}}catch(e){}}
/* 하던 섬에서 가져올 것: 이름, 가방, 깨운 물건 */
export function carry(o){const n=v=>Math.max(0,Math.min(999,Math.floor(+v||0))),b={};for(const k in o.bag||{})if(/^[\w|가-힣]{1,30}$/.test(k)&&n(o.bag[k]))b[k]=n(o.bag[k]);const p=Object.keys(o.pal&&typeof o.pal==='object'?o.pal:{}).filter(k=>/^[a-z]{2,12}$/.test(k));if(!p.length&&!Object.keys(b).length)return null;return{name:String(o.name||'').slice(0,8),bag:b,pal:p}}
export function localOld(){if(S.old)return;const o=lget('seom1:local:me')||lget('local:me');if(o)S.old=carry(o)}
export function save(now){if(window.NOSAVE)return;S.t=Date.now();const go=()=>{tm=0;const s=JSON.stringify(S);try{localStorage.setItem(KEY,s)}catch(e){}if(db){const w=db.doc(`data/users/${uid}/bus`);Promise.resolve(w.set({m:s})).catch(()=>{})}};if(now){clearTimeout(tm);go()}else if(!tm)tm=setTimeout(go,1200)}
export function wipe(){const k=S.set,o=S.old;put({set:k,old:o});save(1)}
