from PIL import Image, ImageDraw, ImageFont
import math,random,os
random.seed(11)
os.chdir(os.path.dirname(os.path.abspath(__file__)))
os.makedirs('Assets/Resources',exist_ok=True)
gold='#deb676'
cream='#ffedbb'
red='#ac1f28'
black='#141416'
def start(w,h,c):
    global im,d
    im=Image.new('RGB',(w,h),c)
    d=ImageDraw.Draw(im)
def save(name):
    noise=Image.effect_noise(im.size,54).convert('RGB')
    Image.blend(im,noise,.12).save('Assets/Resources/'+name+'.png')
def label(x,y,t,size,color=cream):
    d.text((x,y),t,font=ImageFont.truetype('georgiab.ttf',size),anchor='mm',fill=color)
start(1024,1024,black)
for i in range(12):
    a=i*30-90
    c='#65336d' if i%6==0 else red if (i-(i>6))%2 else black
    d.pieslice((0,0,1023,1023),a-15,a+15,c,gold,5)
    r=math.radians(a)
    label(512+392*math.cos(r),512+392*math.sin(r),'00' if i==6 else str(i-(i>6)),76)
for r in [500,477,314,300,269,225,172,140]:
    d.ellipse((512-r,512-r,512+r,512+r),'#421f14' if r==300 else None,gold,5)
save('Wheel')
start(2048,1024,'#095136')
for b in (12,25,48):
    d.rounded_rectangle((b,b,2048-b,1024-b),68,outline=gold,width=5)
for i in range(10):
    x=124+i*200
    d.ellipse((x-86,144,x+86,316),red if i%2==0 else black,gold,5)
    label(x,227,str(i+1),87)
for i in range(5):
    x=224+i*400
    d.rounded_rectangle((x-174,387,x+174,610),22,outline=gold,width=5)
    label(x,494,f'{i*2+1} – {i*2+2}',74)
for i in range(2):
    x=524+1000*i
    d.rounded_rectangle((x-440,680,x+440,895),48,red if not i else black,gold,6)
    label(x,784,['КРАСНОЕ','ЧЁРНОЕ'][i],74)
save('Bets')
start(512,512,'#481119')
for i in range(-1,4):
    for j in range(-1,4):
        x,y=i*256,j*256
        for r in (116,98,63,38):
            d.regular_polygon((x,y,r),4,45,outline='#905132',width=4)
        d.ellipse((x-14,y-14,x+14,y+14),'#bb8154')
save('Carpet')
start(512,512,'#53291e')
for i in range(512):
    v=random.randrange(-14,15)
    d.line([(x,i+6*math.sin(.012*x+i*.04)) for x in range(0,522,8)],(76+v,36+v,21+v))
save('Walnut')
start(512,512,'#08472c')
save('Felt')
