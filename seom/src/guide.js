// 지금 뭐 하면 되는지 하나만 띄우고, 거기를 콕 짚어준다
import{G,on}from'./g.js';import{el,bt,ic}from'./ui.js';
export class Guide{
  constructor(){this.t=0;this.at=null;this.k='';on('did',()=>this.t=0);on('bag',()=>this.t=Math.min(this.t,.05))}
  craft(){}
  update(dt){const U=G.ui;if((this.t-=dt)<=0){this.t=.25;this.draw()}G.ui.arrow(this.at&&!U.sheet&&!G.pals.wk&&!G.tale.sc?this.at:null)}
  draw(){const U=G.ui,E=U.gd;if(!G.st.can){this.at=null;if(this.k!=='v'){this.k='v';E.replaceChildren(bt([ic('ic_paw'),el('div','',el('h3','','놀러 온 섬'),el('p','','섬 주인이 초대해 주면 같이 할 수 있어요'))],()=>U.open('more'),'gdc'))}return}
    let s=null;try{s=G.tale.task()}catch(e){console.warn(e)}this.at=s?.at||null;const key=s?s.t+s.d:'';if(key===this.k)return;const nw=s&&this.k.slice(0,4)!==key.slice(0,4);if(nw&&this.k)G.snd?.play('step',.7);this.k=key;if(!s)return E.replaceChildren();E.replaceChildren(bt([ic(s.i),el('div','',el('h3','',s.t),el('p','',s.d))],()=>{if(G.where!=='sea')U.open('map')},'gdc'+(nw?' new':'')))}
}
