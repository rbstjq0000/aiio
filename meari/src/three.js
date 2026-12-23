// 3D 라이브러리를 두 곳 중 열리는 곳에서 가져온다
const at=['https://cdn.jsdelivr.net/npm/three@0.170.0/build/three.module.min.js','https://unpkg.com/three@0.170.0/build/three.module.min.js'];
let T;for(const u of at){try{T=await import(u);break}catch(e){}}
if(!T)throw new Error('three');
export default T;
