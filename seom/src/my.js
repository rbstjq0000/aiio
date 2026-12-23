// 내 것: 가방, 연장, 솜씨, 기운, 도감
import{IT,info,need as needXp,SK,JOB,JLV}from'./data.js';import{fire}from'./g.js';import{clamp}from'./base.js';
export const fresh=()=>({v:1,id:Math.random().toString(36).slice(2,10),name:'',look:{b:0,t:0,h:1,n:0,u:0,nc:0},bag:{},tl:{},gi:100,mx:100,sk:{},job:{},buf:null,got:{},pal:{},pos:null,step:0,seen:{},day:{},trip:{},rest:{},set:{mus:.8,fx:.8,q:null},made:{},cnt:{},born:Date.now()});
export let my=fresh();export const setMy=o=>{my=Object.assign(fresh(),o);return my};
export const cnt=id=>my.bag[id]||0;
/* at 은 화면에서 날아올 자리 */
export function give(id,n=1,at){if(n<=0)return;my.bag[id]=(my.bag[id]||0)+n;if(!my.got[id]&&IT[id]){my.got[id]=Date.now();fire('first',id)}fire('bag',id,n,at);save()}
export function take(id,n=1){if(cnt(id)<n)return false;my.bag[id]-=n;if(my.bag[id]<=0)delete my.bag[id];fire('bag',id,-n);save();return true}
export const can=need=>Object.entries(need).every(([k,v])=>!v||cnt(k)>=v);
export const pay=need=>{if(!can(need))return false;for(const k in need)if(need[k])take(k,need[k]);return true};
export const lack=need=>Object.entries(need).filter(([k,v])=>v&&cnt(k)<v).map(([k,v])=>[k,v-cnt(k)]);
/* 솜씨 */
const LV=[0];for(let l=0;l<99;l++)LV.push(LV[l]+needXp(l));
export const lvOf=x=>{let l=0;while(l<98&&x>=LV[l+1])l++;return l};
export const lv=k=>lvOf(my.sk[k]||0);
export const lvBar=k=>{const x=my.sk[k]||0,l=lvOf(x);return[l,(x-LV[l])/(LV[l+1]-LV[l]),LV[l+1]-x]};
export function xp(k,n){const a=lv(k);my.sk[k]=(my.sk[k]||0)+n;const b=lv(k);if(b>a)fire('lv',k,b);save()}
/* 직업. 솜씨가 5, 15, 30 이 되면 하나씩 위로 */
export const jobLv=k=>my.job[k]||0;
export const jobCan=k=>{const l=lv(k),j=jobLv(k);return JOB[k]&&j<3&&l>=JLV[j]&&(j===0||true)};
export const jobName=()=>{let b=null;for(const k in my.job)if(my.job[k]&&(!b||my.job[k]>my.job[b]))b=k;return b?JOB[b].n[my.job[b]-1]:''};
export const perk=(k,l)=>jobLv(k)>=l;
/* 기운 */
export const buff=()=>my.buf&&my.buf.t>Date.now()?my.buf.k:'';
export function tire(n){if(buff()==='든든')n*=.55;const a=my.gi;my.gi=clamp(my.gi-n,0,my.mx);if(a>12&&my.gi<=12)fire('tired');fire('gi')}
export function rest(n){my.gi=clamp(my.gi+n,0,my.mx);fire('gi')}
/* 연장: 손에 하나씩. u 는 손때 */
export const tool=k=>my.tl[k];
export function addTool(k){if(my.tl[k])return false;my.tl[k]={u:0};if(!my.got[k]){my.got[k]=Date.now();fire('first',k)}fire('tool',k);save();return true}
let tm=0;export function save(){if(tm)return;tm=setTimeout(()=>{tm=0;fire('save')},900)}
