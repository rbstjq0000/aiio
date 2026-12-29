# mulli.js랑 hwamyeon.js를 팽이.html 한 장으로 합침
import os
d=os.path.dirname(os.path.abspath(__file__)); R=lambda n:open(os.path.join(d,n),encoding='utf8').read() if os.path.exists(os.path.join(d,n)) else ''
h='<!DOCTYPE html>\n<html lang="ko"><head><meta charset="utf-8"><title>팽이 해 보기</title>\n<style>html,body{margin:0;height:100%;background:#6f6a62;overflow:hidden;user-select:none}canvas{display:block}</style></head><body><canvas id="c"></canvas>\n<script>\n'+R('mulli.js')+'</script>\n<script>\n'+R('hwamyeon.js')+'</script></body></html>\n'
open(os.path.join(d,'..','팽이.html'),'w',encoding='utf8').write(h)
