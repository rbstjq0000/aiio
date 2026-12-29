# 맞춘 숫자 열여덟 개를 PaengRule.cs에 적음: python -X utf8 paeng/put.py "0.6, 11, ..."
import re, sys
v = [float(x) for x in sys.argv[1].split(',')]; p = 'Assets/Scripts/Matdae/PaengRule.cs'; s = open(p, encoding='utf8', newline='').read(); f = lambda x: ('%.3f' % x).lstrip('0') + 'f'
for n, x in zip(('Bite', 'Base', 'Out', 'Pull_', 'Gy', 'Ok'), v[:4] + v[16:]): s, k = re.subn(r'\b%s = [\d.]+f' % n, '%s = %s' % (n, f(x)), s, count=1); assert k == 1, n
for i, n in enumerate(('세날', '깃날', '발톱날', '방패날')): s, k = re.subn(r'(name = "%s".*?kk = )[\d.]+f(, pw = )[\d.]+f' % n, lambda m: m[1] + f(v[4 + i]) + m[2] + f(v[8 + i]), s, count=1); assert k == 1, n
for i, n in enumerate(('고무촉', '납작촉', '둥근촉', '구슬촉')): s, k = re.subn(r'(name = "%s".*?wr = )[\d.]+f' % n, lambda m: m[1] + f(v[12 + i]), s, count=1); assert k == 1, n
open(p, 'w', encoding='utf8', newline='').write(s)
