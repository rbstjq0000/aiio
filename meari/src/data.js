// 섬에서 나는 것들. 표만 있고 셈은 없다
import{REG,RI}from'./island.js';
const R=id=>RI[id];
/* 물고기: 이름, 지역, 물(s 바다 l 민물), 때(a 늘 d 낮 n 밤 k 노을·새벽), 드문 정도 1~5, 크기 cm, 빛깔 둘, 모양(0 통통 1 날씬 2 납작 3 가오리 4 뱀장어 5 오징어 6 새우 7 복어 8 해파리 9 고둥) */
const F=`port|항구고등어|s|a|1|18-42|#3f7fa8|#e8f4f6|1;port|노을전갱이|s|k|2|15-35|#ff9a6a|#ffe3b8|1;port|줄무늬돔|s|d|2|20-55|#e2b64a|#3b3a44|0;port|종소리복어|s|a|3|12-30|#f2d58a|#ffffff|7;port|등불오징어|s|n|3|18-48|#ffd58a|#ff8f6a|5;port|금빛방어|s|k|5|70-140|#ffcf5a|#2f6f8f|1
breath|구름빙어|s|a|1|8-16|#dff2f6|#ffffff|1;breath|온천새우|l|a|1|5-14|#ffb8a0|#fff0e6|6;breath|하얀김송어|l|d|2|25-55|#eef4f0|#ffb0a0|1;breath|거품메기|l|n|3|30-80|#a9c4c0|#f2fff8|4;breath|김서린잉어|l|k|4|35-85|#ffffff|#ff8f6a|0;breath|작은숨고래|s|d|5|90-180|#6f9fb8|#ffffff|0
eye|버들치|l|a|1|7-15|#8fa86a|#eef2d0|1;eye|감은눈붕어|l|a|1|12-32|#6f8f6a|#d9e0b0|0;eye|하프미꾸라지|l|d|2|10-24|#a8895a|#f0e0b0|4;eye|유리메기|l|n|3|20-45|#cfeee6|#8fd0c8|4;eye|달무늬잉어|l|n|4|40-90|#fdf6e0|#6f7fc0|0;eye|꿈꾸는뱀장어|l|n|5|60-150|#b0a0e8|#e8e0ff|4
ridge|얼음빙어|s|a|1|8-18|#cfe6ff|#ffffff|1;ridge|서리송어|s|d|2|25-60|#9fc4e8|#f2f8ff|1;ridge|눈꽃가자미|s|a|2|20-45|#e6eef8|#a8bcd8|2;ridge|파란대구|s|n|3|45-95|#5f86c0|#dce8f8|0;ridge|별눈명태|s|n|4|35-70|#8fa8d8|#fff3b0|1;ridge|흰등철갑상어|s|k|5|110-220|#f4f8ff|#7f93b8|1
mirror|하늘송사리|l|a|1|3-7|#9fd8f0|#ffffff|1;mirror|거울붕어|l|a|1|14-34|#c8d6d0|#f6fff8|0;mirror|논우렁이|l|d|2|3-8|#8a7a5a|#d8c89a|9;mirror|연잎가물치|l|d|3|40-85|#4f7f4a|#c8dc8a|4;mirror|두하늘메기|l|k|4|45-100|#ffb08a|#6fb8e8|4;mirror|물징자라|l|n|5|25-60|#7a8a4a|#ffd76a|2
wind|깃털멸치|s|a|1|5-12|#e8f0d8|#9fc0a0|1;wind|휘파람꽁치|s|a|1|22-38|#5f9fc0|#f0fff4|1;wind|민들레복어|s|d|2|10-26|#ffe27a|#fffdf0|7;wind|바람날치|s|d|3|20-45|#6fc0e0|#e8fbff|1;wind|풍차가오리|s|k|4|50-120|#c0a070|#fff3d8|3;wind|구름만새기|s|k|5|80-160|#8fe0c0|#ffe27a|1
sand|모래무지|l|a|1|10-24|#e8c890|#fff3d8|1;sand|사막가재|l|n|2|8-20|#e0704a|#ffc48a|6;sand|붉은샘돔|l|d|2|18-40|#e2674f|#ffd8b0|0;sand|신기루메기|l|d|3|35-75|#f2d0a0|#d8f0f0|4;sand|황금모래장어|s|n|4|50-120|#ffc84a|#fff0c0|4;sand|거문고농어|s|k|5|70-130|#c2553c|#ffe2a0|0
star|별빛오징어|s|n|1|15-35|#b8a8ff|#fff8d0|5;star|보라해파리|s|a|2|15-50|#c890f0|#f4e0ff|8;star|유성갈치|s|n|3|60-140|#e0e8ff|#8fa0f0|4;star|은하문어|s|n|4|40-95|#6f5fc0|#ffb8f0|5;star|혜성다랑어|s|k|4|90-190|#4f5fa8|#ffe08a|1;star|밤하늘개복치|s|n|5|120-260|#3a3f78|#d8d0ff|2
coral|산호흰동가리|s|a|1|5-12|#ff8a4a|#ffffff|0;coral|무지개새우|s|a|1|4-11|#ff9fb8|#8fe8e0|6;coral|파랑비늘돔|s|d|2|25-55|#3fb0e0|#ffe27a|0;coral|물장구복어|s|d|3|14-32|#6fe0c8|#ffffff|7;coral|나팔고둥|s|k|3|10-28|#ffb7a6|#fff3e0|9;coral|분홍만타|s|k|5|120-280|#ff9fb0|#fff0f0|3`;
/* 풀과 열매 */
const Pn=`port|감|#f28a3a|0;port|해송 솔방울|#9a6a44|1;port|노을쑥|#c8a86a|2;port|갯메꽃|#f5a6c0|3;port|귤빛버섯|#f2a04a|4
breath|하얀이끼|#e8f4ec|5;breath|김꽃|#ffffff|3;breath|온천박하|#8fd8c0|2;breath|자작수액|#f0dca0|6;breath|눈솜풀|#f4f8ff|7
eye|버들가지|#a8c878|2;eye|물박하|#7fd0b0|2;eye|졸음꽃|#c8b4f4|3;eye|은방울풀|#f4fff8|3;eye|수련|#ffd0e0|3
ridge|얼음이끼|#b8dcf8|5;ridge|눈딸기|#f05a6a|0;ridge|전나무열매|#5f8a7a|1;ridge|서리꽃|#d0e8ff|3;ridge|바위솔|#8fb890|2
heart|두근버섯|#e2574c|4;heart|심장딸기|#e0344a|0;heart|고사리|#5fa85a|2;heart|도토리|#a8743f|1;heart|북소리이끼|#8fc060|5
mirror|벼이삭|#e8cc6a|2;mirror|연꽃|#ff9ec2|3;mirror|갈대솜|#e0d0a8|7;mirror|미나리|#7fc060|2;mirror|물별꽃|#ffffff|3
wind|민들레솜|#ffffff|7;wind|바람귀리|#d8c878|2;wind|유채꽃|#ffd84a|3;wind|포플러잎|#c8d850|2;wind|해바라기씨|#6a5a48|1
sand|선인장꽃|#ff7f9a|3;sand|대추야자|#a85a34|0;sand|붉은샐비어|#e2483f|2;sand|모래장미|#e8a888|3;sand|사막허브|#a8b870|2
star|별꽃|#c8e0ff|3;star|달맞이꽃|#fff08a|3;star|수정잎|#b8a0ff|2;star|보라라벤더|#a07fe0|2;star|밤이슬|#a8d8ff|6
coral|코코넛|#8a5a3a|0;coral|산호초롱|#ff8f8a|3;coral|무지개해초|#6fd0a0|2;coral|분홍소금풀|#ffb8c8|5;coral|조개꽃|#ffe0c8|3`;
/* 돌: 이름, 지역(없으면 어디나), 드문 정도, 빛깔 */
const M=`|조약돌|1|#a8a4a0;|구리조각|1|#d08a5a;|은조각|2|#d8e0e8;|맑은수정|2|#dff4ff;|금조각|3|#ffd05a;|고래뼈조각|4|#fff6e4;|노래결정|5|#ff9fc8
port|노을석|2|#ff9a5a;breath|숨돌|2|#fff0dc;eye|눈물옥|3|#8fd8b8;ridge|서리수정|2|#a8d4ff;heart|심장석|3|#e8304a;mirror|거울운모|2|#d0e4e0;wind|바람호박|3|#ffb43a;sand|사막장미석|2|#e08a70;star|별똥별조각|4|#c8b4ff;coral|분홍진주|3|#ffc4d4`;
/* 소리벌레: 이름, 지역, 때, 드문 정도, 빛깔, 모양(0 나비 1 풍뎅이 2 잠자리 3 반디) */
const B=`port|노을나비|k|1|#ff9a6a|0;port|종풍뎅이|a|2|#e0b04a|1;port|부두잠자리|d|1|#6fa8c0|2;port|등불반디|n|3|#ffe08a|3
breath|김나비|d|1|#ffffff|0;breath|온천잠자리|a|1|#8fd8d0|2;breath|숨풍뎅이|k|2|#f0e0c8|1;breath|구름나비|k|4|#d8ecf4|0
eye|졸음나비|a|1|#c8b4f4|0;eye|하프잠자리|d|2|#a8d8a0|2;eye|물결풍뎅이|n|2|#6fb0a0|1;eye|꿈반디|n|4|#d8c8ff|3
ridge|눈나비|a|1|#f0f8ff|0;ridge|서리풍뎅이|d|2|#a0c8f0|1;ridge|얼음잠자리|k|3|#c8e8ff|2;ridge|오로라나비|n|5|#8ff0d0|0
heart|두근풍뎅이|a|1|#d84a4a|1;heart|잎새나비|d|1|#8fc860|0;heart|북잠자리|d|2|#e0803a|2;heart|숲반디|n|2|#d8ff8a|3
mirror|논잠자리|d|1|#f06a4a|2;mirror|연꽃나비|d|2|#ffb0d0|0;mirror|거울풍뎅이|k|3|#d8f0f0|1;mirror|물별반디|n|3|#a8f0ff|3
wind|솜털나비|d|1|#fffbe0|0;wind|풍차잠자리|a|1|#d8c060|2;wind|해바라기풍뎅이|d|2|#ffc83a|1;wind|바람나비|k|4|#a8f0a0|0
sand|모래풍뎅이|a|1|#e0a860|1;sand|사막나비|k|2|#ff8a60|0;sand|불잠자리|d|3|#ff5a3a|2;sand|황금풍뎅이|n|4|#ffd84a|1
star|별반디|n|1|#c8d8ff|3;star|보라나비|a|2|#b890ff|0;star|유성잠자리|n|3|#fff0a8|2;star|은하나비|n|5|#8f7fff|0
coral|산호나비|d|1|#ff9f9a|0;coral|파도잠자리|a|1|#5fd0e0|2;coral|조개풍뎅이|k|2|#ffd8d0|1;coral|무지개나비|k|4|#ffb0f0|0`;
const cutt=s=>s.trim().split(/[;\n]/).map(r=>r.trim()).filter(Boolean).map(r=>r.split('|'));
export const FISH=cutt(F).map(([r,n,w,t,s,z,a,b,k],i)=>({id:'f'+i,c:'fish',n,r:R(r),w,t,s:+s,z:z.split('-').map(Number),a,b,k:+k}));
export const PLANT=cutt(Pn).map(([r,n,a,k],i)=>({id:'p'+i,c:'plant',n,r:R(r),a,k:+k,s:i%5===4?3:i%5>1?2:1}));
export const STONE=cutt(M).map(([r,n,s,a],i)=>({id:'s'+i,c:'stone',n,r:r?R(r):-1,s:+s,a}));
export const BUG=cutt(B).map(([r,n,t,s,a,k],i)=>({id:'b'+i,c:'bug',n,r:R(r),t,s:+s,a,k:+k}));
/* 함께 먹는 밥: 재료 → 힘. 곁에 있는 사람도 같이 먹는다 */
const D=`노을 감떡|감,바람귀리|run|따끈한 온천죽|온천박하,벼이삭|st|구운 솔방울 과자|해송 솔방울,해바라기씨|st|버들 차|버들가지,물박하|calm|눈딸기 빙수|눈딸기,얼음이끼|glide|두근 버섯국|두근버섯,귤빛버섯|run|심장딸기 파이|심장딸기,바람귀리|jump|연잎밥|연꽃,벼이삭|st|미나리 전|미나리,도토리|luck|유채꿀빵|유채꽃,자작수액|glide|대추야자 떡|대추야자,벼이삭|run|선인장 화채|선인장꽃,수련|swim|별꽃 젤리|별꽃,밤이슬|luck|달맞이 차|달맞이꽃,보라라벤더|calm|코코넛 국수|코코넛,무지개해초|swim|갯마을 샐러드|갯메꽃,무지개해초|swim|서리꽃 사탕|서리꽃,자작수액|jump|고사리 비빔밥|고사리,벼이삭|st|사막 향신 구이|붉은샐비어,사막허브|luck|구름 솜사탕|민들레솜,눈솜풀|glide`;
export const DISH=(()=>{const a=D.split('|'),o=[];for(let i=0;i<a.length;i+=3)o.push({id:'d'+i/3,c:'dish',n:a[i],m:a[i+1].split(','),e:a[i+2]});return o})();
export const EFF={run:'달리기가 빨라집니다',st:'힘이 천천히 닳습니다',calm:'쉬는 동안 악기 솜씨가 더 늡니다',glide:'우산이 더 천천히 가라앉습니다',jump:'더 높이 뜁니다',luck:'드문 것이 더 자주 나옵니다',swim:'헤엄이 빨라집니다'};
export const IT={};for(const L of[FISH,PLANT,STONE,BUG,DISH])for(const o of L)IT[o.id]=o;
export const byName=Object.fromEntries(Object.values(IT).map(o=>[o.n,o]));
export const SP=FISH.length+PLANT.length+STONE.length+BUG.length;
/* 지역마다 되찾은 음 수로 얻는 것: [음 수, 종류(i 악기 t 옷 h 모자 n 목 u 우산), 번호] */
export const REWARD={port:[[10,'t',3],[20,'i',3],[30,'h',8]],breath:[[10,'t',5],[20,'i',1],[30,'h',12]],eye:[[10,'h',3],[20,'i',0],[30,'u',4]],ridge:[[10,'h',6],[20,'u',7],[30,'t',11]],heart:[[10,'h',9],[20,'i',4],[30,'t',6]],mirror:[[10,'t',8],[20,'i',2],[30,'h',7]],wind:[[10,'h',5],[20,'i',5],[30,'u',3]],sand:[[10,'t',9],[20,'i',6],[30,'u',5]],star:[[10,'h',11],[20,'u',6],[30,'h',13]],coral:[[10,'h',10],[20,'i',7],[30,'t',7]]};
/* 만들어 입는 것: 여러 지역 재료가 함께 든다 */
export const MAKE=[['t',10,{'은조각':3,'민들레솜':6,'갯메꽃':4}],['h',4,{'도토리':8,'북소리이끼':4}],['h',2,{'붉은샐비어':5,'구리조각':3}],['n',2,{'눈솜풀':8,'보라라벤더':5}],['u',1,{'구리조각':4,'물별꽃':5}],['u',2,{'바람호박':2,'유채꽃':8}],['i',1,{'버들가지':6,'은조각':2}],['i',0,{'맑은수정':3,'버들가지':8}],['i',2,{'전나무열매':6,'심장석':2}],['i',3,{'은조각':5,'서리수정':3}],['i',4,{'도토리':10,'사막장미석':3}],['i',5,{'바람호박':3,'포플러잎':8}],['i',6,{'고래뼈조각':1,'대추야자':6}],['i',7,{'분홍진주':3,'별꽃':6}]];
export const TOOL=[['낚싯대','fish'],['곡괭이','mine'],['잠자리채','bug'],['바구니','pick']];
export const toolCost=(k,l)=>[{'구리조각':3,'해송 솔방울':4},{'은조각':4,'갈대솜':6},{'금조각':3,'서리수정':4,'사막장미석':4},{'고래뼈조각':2,'별똥별조각':3,'분홍진주':4}][l-1];
/* 솜씨: 많이 할수록 는다. 처음엔 빠르고 뒤로 갈수록 더디다 */
export const lvOf=x=>Math.floor(Math.pow(Math.max(0,x)/18,1/1.72))+1;export const xpOf=l=>Math.ceil(18*Math.pow(l-1,1.72));
