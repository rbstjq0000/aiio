# 시험 창을 안 보이게 켬. 쓰는 화면 말고 따로 만든 바탕화면에서 돌아서, 앞으로 튀어나오지도 작업 표시줄에 뜨지도 않음
# python quiet.py 초 켤파일 인자...   (초가 지나면 끔. 내가 켠 것만 끔)
import ctypes as C, subprocess, sys
from ctypes import wintypes as W
K = C.WinDLL('kernel32', use_last_error=True); U = C.WinDLL('user32', use_last_error=True)
class SI(C.Structure): _fields_ = [('cb', W.DWORD), ('r', W.LPWSTR), ('desk', W.LPWSTR), ('title', W.LPWSTR)] + [(n, W.DWORD) for n in ('x', 'y', 'xs', 'ys', 'xc', 'yc', 'fill', 'flags')] + [('show', W.WORD), ('cb2', W.WORD), ('r2', C.c_void_p), ('i', W.HANDLE), ('o', W.HANDLE), ('e', W.HANDLE)]
class PI(C.Structure): _fields_ = [('p', W.HANDLE), ('t', W.HANDLE), ('pid', W.DWORD), ('tid', W.DWORD)]
U.CreateDesktopW.restype = W.HANDLE; U.CreateDesktopW.argtypes = [W.LPCWSTR, C.c_void_p, C.c_void_p, W.DWORD, W.DWORD, C.c_void_p]
K.CreateProcessW.argtypes = [W.LPCWSTR, W.LPWSTR, C.c_void_p, C.c_void_p, W.BOOL, W.DWORD, C.c_void_p, W.LPCWSTR, C.POINTER(SI), C.POINTER(PI)]
K.WaitForSingleObject.argtypes = [W.HANDLE, W.DWORD]; K.TerminateProcess.argtypes = [W.HANDLE, W.UINT]; K.GetExitCodeProcess.argtypes = [W.HANDLE, C.POINTER(W.DWORD)]
d = U.CreateDesktopW('makcha_test', None, None, 0, 0x10000000, None)
if not d: sys.exit('바탕화면을 못 만듦 %d. 창이 뜰까 봐 안 켬' % C.get_last_error())
s = SI(); s.cb = C.sizeof(SI); s.desk = 'makcha_test'; p = PI(); line = C.create_unicode_buffer(subprocess.list2cmdline(sys.argv[2:]))
if not K.CreateProcessW(None, line, None, None, False, 0x00004000, None, None, C.byref(s), C.byref(p)): sys.exit('못 켬 %d' % C.get_last_error())
c = W.DWORD()
if K.WaitForSingleObject(p.p, int(float(sys.argv[1]) * 1000)): K.TerminateProcess(p.p, 124); K.WaitForSingleObject(p.p, 5000); sys.exit(124)
K.GetExitCodeProcess(p.p, C.byref(c)); sys.exit(c.value & 255)
