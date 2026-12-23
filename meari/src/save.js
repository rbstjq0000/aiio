// 내 기록. 이 기기에만 남는다
import{hstr}from'./base.js';
const KEY='meari.v1';export const fresh=()=>({v:1,id:Math.random().toString(36).slice(2,10),name:'',look:{b:0,t:0,h:1,n:1,i:1,u:0,nc:0,a:0},pos:null,sh:new Uint8Array(40),gi:Array(10).fill(0),gn:Array(10).fill(0),ins:Array(8).fill(0),med:Array(80).fill(0),bag:{},got:{},best:{},sk:{pick:0,fish:0,mine:0,bug:0,cook:0},buff:null,ech:[],mine:[],pals:{},own:{t:[0,1,2,4],h:[0,1,2],n:[0,1],u:[0,1,2],i:[1]},song:[],dm:{b:Array(10).fill(0),i:Array(8).fill(0),c:Array(10).fill(0),n:0,k:0,day:[0,0],s:Array(80).fill(0)},lt:0,eq:[],gr:[],bd:null,cs:[],rs:0,day:{},st:{t:0,play:0,jump:0,glide:0,run:0,ens:0,hand:0,gift:0},tip:{},set:{mus:.85,fx:.8,all:.9,q:null,name:1,cam:1},start:Date.now()});
const b64=u=>{let s='';for(const v of u)s+=String.fromCharCode(v);return btoa(s)},un=(s,n)=>{const u=new Uint8Array(n);try{const b=atob(s);for(let i=0;i<Math.min(n,b.length);i++)u[i]=b.charCodeAt(i)}catch(e){}return u};
const pack=s=>JSON.stringify({...s,sh:b64(s.sh)});
const merge=(a,b)=>{if(b===null||typeof b!=='object'||Array.isArray(a)!==Array.isArray(b))return a;if(Array.isArray(a)){if(!a.length)return b;const o=a.slice();b.forEach((v,i)=>{o[i]=typeof a[i]==='object'&&a[i]!==null?merge(a[i],v):v});return o}const o={...a};for(const k in b)o[k]=a[k]!==null&&typeof a[k]==='object'?merge(a[k],b[k]):b[k];return o};
const unpack=t=>{try{const o=JSON.parse(t);if(!o||o.v!==1)return null;const sh=un(o.sh||'',40);delete o.sh;const s=merge(fresh(),o);s.sh=sh;return s}catch(e){return null}};
export let store=true;export function load(){let s=null;try{s=unpack(localStorage.getItem(KEY))}catch(e){store=false}return s||fresh()}
export function put(s){try{localStorage.setItem(KEY,pack(s));store=true}catch(e){store=false}}
/* 새 판이 올라와 화면이 다시 열려도 이어지게 */
export async function hot(get){try{const h=window.claude&&window.claude.hot;if(!h)return null;const d=await new Promise(k=>{setTimeout(()=>k(h.data),700);if(typeof h.ready==='function')h.ready(k);else k(h.data)});h.snapshot?.(()=>({m:pack(get())}));return d&&d.m?unpack(d.m):null}catch(e){return null}}
export const wipe=()=>{try{localStorage.removeItem(KEY)}catch(e){}};
export const ex=s=>pack(s),im=t=>unpack(t);
