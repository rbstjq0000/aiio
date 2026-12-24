// 말하고, 묻고, 기다리고, 카메라 돌리기. 이야기는 전부 이걸로 짠다
import{G,fire}from'./g.js';import{clamp,smooth}from'./base.js';
export const el=(t,c,h)=>{const e=document.createElement(t);if(c)e.className=c;if(h!=null)e.innerHTML=h;return e};
/* 게임 시계로 기다리기 */
export const TM={t:0,L:[],W:[],F:[]};
export const wait=s=>new Promise(ok=>TM.L.push([TM.t+s,ok]));
export const until=f=>new Promise(ok=>{if(f())ok();else TM.W.push([f,ok])});
export const tween=(d,f,e=smooth)=>new Promise(ok=>TM.F.push({t:0,d,f:u=>f(e(0,1,u),u),ok}));
export const each=f=>{const o={t:0,d:1e9,f:(u,dt)=>f(dt),raw:1,ok(){}};TM.F.push(o);return()=>{const i=TM.F.indexOf(o);if(i>=0)TM.F.splice(i,1)}};
export function tick(dt){TM.t+=dt;for(const e of[...TM.L])if(e[0]<=TM.t){TM.L.splice(TM.L.indexOf(e),1);e[1]()}for(const e of[...TM.W])if(e[0]()){TM.W.splice(TM.W.indexOf(e),1);e[1]()}for(const e of[...TM.F]){e.t+=dt;if(e.raw){e.f(0,dt);continue}const u=clamp(e.t/e.d);e.f(u);if(u>=1){const i=TM.F.indexOf(e);if(i>=0)TM.F.splice(i,1);e.ok()}}talkTick(dt)}
/* 말상자 */
let bx,nm,tx,ar,cur=null;
export function build(root){bx=el('div','say keep');nm=el('b');tx=el('p');ar=el('i');bx.append(nm,tx,ar);root.append(bx);bx.addEventListener('pointerdown',e=>{e.stopPropagation();next()});addEventListener('pointerdown',e=>{if(cur&&!e.target.closest?.('.opts,.keepoff'))next()},true)}
export function next(){const c=cur;if(!c||TM.t-c.t0<.12)return false;if(c.n<c.s.length){c.n=c.s.length;show(c);return true}if(TM.t-c.end<.08)return true;cur=null;const k=c.k;bx.classList.remove('on');k();return true}
export const talking=()=>!!cur;
const show=c=>{tx.innerHTML=c.s.slice(0,Math.floor(c.n)).replace(/\n/g,'<br>')+`<span style="opacity:0">${c.s.slice(Math.floor(c.n)).replace(/\n/g,'<br>')}</span>`;ar.style.opacity=c.n>=c.s.length?1:0;if(c.n>=c.s.length&&!c.end)c.end=TM.t};
function talkTick(dt){const c=cur;if(!c)return;if(c.n<c.s.length){const a=Math.floor(c.n);c.n=Math.min(c.s.length,c.n+dt*(c.v||27));const b=Math.floor(c.n);if(b!==a){show(c);if(b%2===0&&/[가-힣a-z0-9]/i.test(c.s[b-1]||''))G.snd?.voice(c.p)}if(c.who)c.who.talk=.16}else if(!c.end)c.end=TM.t;if(window.AUTO&&TM.t-c.t0>(window.AUTO===2?c.s.length*.05+.6:.14)){c.n=c.s.length;c.end=c.end||TM.t-1;cur=null;bx.classList.remove('on');c.k()}}
/* {나} 내 이름, {야} 부를 때, {누} 누나나 언니 */
export const sub=s=>s.replace(/\{나\}/g,G.name||'나').replace(/\{야\}/g,call()).replace(/\{누\}/g,G.sib||'누나');
/* 사람 이름은 G.cast 에서 찾는다: {n 이름, p 목소리 높이, c 색, f 몸} */
export function say(who,s,o={}){const c=who?G.cast?.[who]||{n:who}:null;s=sub(s);return new Promise(k=>{if(cur){const p=cur;cur=null;p.k()}nm.textContent=sub(c?.n||'');nm.style.background=c?.c||'#c2703a';bx.className='say keep on'+(c?'':' me')+(o.cls?' '+o.cls:'');cur={s,n:0,k,p:o.p??c?.p??(c?1:0),t0:TM.t,v:o.v,who:c?.f?.()};if(o.emo&&cur.who){cur.who.emo=o.emo;cur.who.et=0}if(cur.who){if(cur.who!==G.me)G.spk=cur.who}show(cur)})}
const call=()=>{const n=G.name||'나',c=n.charCodeAt(n.length-1);return n+(c>=0xac00&&c<=0xd7a3?((c-0xac00)%28?'아':'야'):'야')};
export const me=(s,o)=>say(null,s,o);
/* 고르기. 답은 0부터 */
export function ask(who,s,opts,o={}){return new Promise(async ok=>{const c=who?G.cast?.[who]||{n:who}:null;s=sub(s);nm.textContent=sub(c?.n||'');nm.style.background=c?.c||'#c2703a';bx.className='say keep on ask'+(c?'':' me');tx.innerHTML=s.replace(/\n/g,'<br>');ar.style.opacity=0;const b=el('div','opts keepoff');bx.append(b);let sel=-1;const pick=i=>{if(b.done)return;b.done=1;removeEventListener('keydown',kd,true);b.remove();bx.classList.remove('on');G.snd?.play('tap');ok(i)};opts.forEach((t,i)=>{const e=el('button','opt',sub(t));e.addEventListener('pointerdown',v=>{v.stopPropagation()});e.addEventListener('click',v=>{v.stopPropagation();pick(i)});b.append(e)});const kd=e=>{const n=+e.key;if(n>=1&&n<=opts.length){e.stopPropagation();pick(n-1)}else if(['ArrowUp','ArrowDown'].includes(e.code)){e.stopPropagation();e.preventDefault();sel=(sel+(e.code==='ArrowDown'?1:-1)+opts.length)%opts.length;[...b.children].forEach((q,i)=>q.classList.toggle('on',i===sel))}else if((e.code==='Enter'||e.code==='Space')&&sel>=0){e.stopPropagation();e.preventDefault();pick(sel)}};addEventListener('keydown',kd,true);if(window.AUTO){const a=o.auto??window.PICK?.(s,opts)??0;wait(.15).then(()=>pick(a))}})}
/* 까만 막, 큰 글씨 */
let fd,big;export function veil(root){fd=el('div','fade keep');big=el('div','big keep');root.append(fd,big)}
export const fade=(a,d=.6,c='#120e14')=>{fd.style.background=c;const f=+fd.style.opacity||0;return tween(d,u=>{fd.style.opacity=f+(a-f)*u})};
export async function title(a,b,d=2.4){big.innerHTML=`<h1>${a}</h1>${b?`<p>${b}</p>`:''}`;big.classList.add('on');await wait(d);big.classList.remove('on');await wait(.5)}
/* 카메라 */
export const shot=o=>{G.shot=o};
export const cutTo=o=>{G.shot=o;G.snap=1};
/* 사람 사이를 비춘다 */
export const two=(a,b=G.me,o={})=>shot({x:(a.x+b.x)/2,y:(a.y+b.y)/2,z:(a.z+b.z)/2,span:4.6,pitch:.42,up:.72,off:.12,k:3.4,...o});
export const one=(a,o={})=>shot({x:a.x,y:a.y,z:a.z,span:3.2,pitch:.32,up:.78,off:.12,k:3.6,...o});
/* 장면 하나 돌리기. 도는 동안 못 움직인다 */
export async function scene(f,o={}){if(G.busy)await until(()=>!G.busy);G.busy=1;const m=G.me;if(m){m.lock=1;m.stop()}G.ui?.root.classList.add('cut');try{return await f()}finally{G.busy=0;if(!o.hold){G.shot=null;if(m){m.lock=0;m.emo=null}G.ui?.root.classList.remove('cut')}fire('freed')}}
