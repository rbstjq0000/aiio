# 군대놀이 소리 다듬기. 받은 것은 docs/소리출처.md
import subprocess,sys
S,D=sys.argv[1],sys.argv[2]
def F(a,b): return f"afade=t=out:st={a}:d={b}"
L=[("855841",0,.62,f"volume=-3dB,{F(.3,.32)}","chong_0"),("855842",0,.62,f"volume=-3dB,{F(.3,.32)}","chong_1"),("855843",0,.62,f"volume=-3dB,{F(.3,.32)}","chong_2"),("855654",0,.58,f"volume=-3dB,{F(.28,.3)}","chong_3"),
("182429",0,2.7,f"volume=-1dB,{F(1.6,1.1)}","pung_0"),("587180",0,1.75,f"volume=-2dB,{F(1.1,.65)}","pung_1"),
("674900",0,2,f"volume=7dB,{F(1.3,.7)}","meolli_0"),("674900",2,2,f"volume=7dB,afade=t=in:d=0.03,{F(1.3,.7)}","meolli_1"),("674900",3.9,2,f"volume=7dB,afade=t=in:d=0.03,{F(1.3,.7)}","meolli_2"),("184365",6,3,f"lowpass=f=420,volume=2dB,{F(1.8,1.2)}","meolli_3"),
("536809",0,7.1,f"volume=3dB,{F(6,1.1)}","bihaeng"),("789222",0,.9,f"volume=-1dB,{F(.5,.4)}","swing"),("789388",0,.6,f"volume=-4dB,{F(.3,.3)}","heuk"),
("30932",0,.5,F(.35,.15),"ting_0"),("30932",.535,.44,F(.3,.14),"ting_1"),("30932",.98,.6,F(.4,.2),"ting_2"),("30932",1.6,.7,F(.5,.2),"ting_3"),
("879951",0,10.667,"volume=4dB","haengjin"),("452570",0,.45,"volume=7dB","ttok_0"),("251464",0,.36,"volume=6dB","ttok_1"),("674742",.82,.72,"volume=-2dB","cheolkeok"),("251464",0,.09,f"highpass=f=900,volume=7dB,{F(.03,.06)}","majhim"),("674742",0,.36,"volume=-2dB","jabeum"),
("789388",0,.3,f"lowpass=f=900,volume=-2dB,{F(.1,.2)}","apa"),("504626",0,1.55,F(1.1,.45),"sseureojim"),("506313",.45,2.42,f"volume=-2dB,afade=t=in:d=0.15,{F(2.2,.2)}","hwiik_0"),("398255",2.75,2.42,f"volume=-3dB,afade=t=in:d=0.15,{F(2.2,.2)}","hwiik_1")]
for i,a,t,f,o in L: subprocess.run(["ffmpeg","-hide_banner","-loglevel","error","-y","-ss",f"{a:.3f}","-t",f"{t:.3f}","-i",f"{S}/{i}.mp3","-af",f.replace("=.","=0."),"-ac","1","-ar","44100","-c:a","libvorbis","-q:a","4",f"{D}/{o}.ogg"],check=True)
