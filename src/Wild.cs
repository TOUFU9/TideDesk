using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
namespace TideDesk {
static partial class Paint {
 // Smooth longitudinal profiles. Values are half-depth at uniformly spaced body stations.
 static readonly float[][] depths={
  new float[]{3.3f,5,9,14,18,20,21,21,20,18,15,10,0},
  new float[]{3,6,11,18,23,26,27,26,24,19,13,7,0},
  new float[]{2,3,4,6,7,8,8,8,7,6,5,3.6f,0},
  new float[]{5,10,17,24,29,32,33,32,29,24,17,10,0},
  new float[]{3.8f,5.4f,8.1f,11.8f,15.8f,18.5f,19.5f,19,17.5f,14.3f,10.7f,6.2f,0}
 };
 static float sat(float x){return Math.Min(1,Math.Max(0,x));}
 static float curve(float[] f,float t){
  float a=t*(f.Length-1);int i=Math.Min(f.Length-2,(int)a);a-=i;
  float b=f[Math.Max(0,i-1)],c=f[i],d=f[i+1],e=f[Math.Min(f.Length-1,i+2)];
  return c+.5f*a*(d-b+a*(2*b-5*c+4*d-e+a*(3*(c-d)+e-b)));
 }
 static int blend(int a,int b,float w){
  w=sat(w);return ((int)((a>>16)*(1-w)+(b>>16)*w)<<16)|((int)((a>>8&255)*(1-w)+(b>>8&255)*w)<<8)|(int)((a&255)*(1-w)+(b&255)*w);
 }
 static int channel(float x){return Math.Min(255,Math.Max(0,(int)x));}
 static readonly Dictionary<int,Bitmap> skins=new Dictionary<int,Bitmap>();
 static Bitmap Skin(int n,int left,int right){
  Bitmap im;if(skins.TryGetValue(n,out im))return im;
  int res=n==4?3:4,w=(right-left)*res,h=72*res;
  im=new Bitmap(w,h,PixelFormat.Format32bppArgb);
  var rnd=new Random(177+n);
  int[] pixels=new int[w*h];
  for(int ix=0;ix<w;ix++){
   float x=(ix+.5f)/w,rad=curve(depths[n],x);
   if(x>.84f){float f=(x-.84f)/.16f;rad=curve(depths[n],.84f)*(float)Math.Sqrt((1-f)*(1-.61f*f));}
    float center=n==4?-1.1f*x*x:n==3?1.6f*x*x:0;
   for(int iy=0;iy<h;iy++){
    float y=(iy+.5f)/res-36-center,q=y/rad;
    if(Math.Abs(q)>=1)continue;
    float z=(float)Math.Sqrt(1-q*q),lump=S(48*x+q*2)+S(109*x-q*4)+S(187*x+q*8);
    float noise=(float)rnd.NextDouble()-.5f;
    int c=0;float shine=0;
    if(n==4){
     float split=.23f+.077f*S(17*x)+.025f*lump+.021f*S(245*x)+.025f*noise;
     c=blend(0x152d3a,0x7694a0,(q+.95f)*.88f);
     c=blend(c,0xf5f6eb,(q-split)*12+.52f);
    }else if(n==3){
     c=blend(0x182f38,0xb1c7b8,(q+.9f)*1.25f);
     c=blend(c,0xd8dfc6,q*4+.5f);
     c=blend(c,0xff4413,(q-.21f+.08f*lump+.55f*(x-.65f)+noise*.29f)*5);
     if(x<.76f && q<.32f && S(x*101+S(q*16)*1.5)+Co(y*1.04+x*20) >1.72)c=blend(c,0x121b22,.65f);
    }else if(n==2){
     c=blend(0x115585,x<.62?0xf02a26:0xdfebcf,(q+.23f)*3);
     c=blend(c,0x09ebff,(.29f-Math.Abs(q+.21f-.13f*Co(x*4)))*14);
    }else if(n==1){
     c=blend(0xfbb000,0xffe455,1-Math.Abs(q));
     float d=Math.Abs(x-.847f+q*.065f);
     c=blend(c,0x111525,(.065f-d)*110);
     if(x<.26f && x>.12f)c=0x252739;
     if(x>.36f&&x<.75f&&Math.Abs(q)<.74f)c=blend(c,0xf18306,.2f+.18f*Co(x*158-q*4));
    }else{
     float d=Math.Min(Math.Abs(x-.13f-.007f*lump)-.04f,Math.Min(Math.Abs(x-.479f-.066f*Co(4*q)-.01f*S(q*9))-.071f,Math.Abs(x-.76f+.029f*Co(q*4)+.03f*q)-.054f));
     c=blend(0xff5a05,0xfba526,q*.74f+.22f);
     c=blend(c,0x211628,(.034f-d)*140);c=blend(c,0xfffdf1,(.005f-d)*160);
    }
    if(n!=4 && x<.74f){
     float freq=n==3?1.4f:1.1f,row=(float)Math.Floor(y/freq);
     float m=Co((x*(right-left)/freq+row*.5f)*6.283+S(y*2.7));
     shine+=m*9+(m>.67 && noise>.25 ? (n==3?90:27):0);
    }
    float spec=(float)Math.Exp(-Math.Pow((q+.52f+.046*lump)*4.9,2))*.86f;
    float light=.53f+.44f*z-.14f*q+.12f*S(x*2.8f);
    if(n==4&&q>.22f)light+=.14f;
    shine+=spec*(n==4?34:24)+noise*(n==3?38:14)+Math.Max(0,-q-.87f)*310;
    shine+=Math.Max(0,S(26*x+q*1.9)+Co(56*x-q*3)-1.25f)*Math.Max(0,-q)*50;
    pixels[iy*w+ix]=unchecked((int)0xff000000)|(channel((c>>16)*light+shine*.84f)<<16)|(channel((c>>8&255)*light+shine)<<8)|channel((c&255)*light+shine*1.12f+6);
   }
  }
  var data=im.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
  System.Runtime.InteropServices.Marshal.Copy(pixels,0,data.Scan0,pixels.Length);im.UnlockBits(data);skins[n]=im;return im;
 }
 static void Iris(Graphics g,float x,float y,float r,int rim){
  Dot(g,C(0x10151b,178),x,y,r*1.25f,r*1.21f);Dot(g,C(rim),x,y,r,r);
  Dot(g,C(0x071116),x+.15f,y,r*.72f,r*.77f);Dot(g,C(0xe2ffff,207),x+r*.32f,y-r*.44f,r*.21f,r*.16f);
 }
 static void Fin(Graphics g,int baseCol,int tip,float ox,float oy,params float[] xy){
  using(var path=new GraphicsPath()){
   path.AddClosedCurve(Pts(xy),.24f);var b=path.GetBounds();b.Inflate(.1f,.2f);
   using(var gr=new LinearGradientBrush(b,C(tip,210),C(baseCol,236),b.Top+ b.Height/2<oy?90f:270f))g.FillPath(gr,path);
   var state=g.Save();g.SetClip(path,CombineMode.Intersect);
   for(int i=0;i<18;i++){float u=i/17f;Line(g,C(0xfdffdd,66),.48f,ox,oy,b.Left+b.Width*u,b.Top+(oy<b.Top+b.Height/2?b.Height:0));}
   g.Restore(state);using(var p=new Pen(C(tip,212),.76f))g.DrawPath(p,path);
  }
 }
 static void Jaw(Graphics g,float x,float y,float length,float bite,bool shark){
  var st=g.Save();g.TranslateTransform(x,y);float h=(shark?1.1f:1.4f)+bite*(shark?5.5f:5);
  Fade(g,shark?0xe0e8e1:0xc7381d,shark?0x879ca1:0x89240e,0,0,length,-2,length+1,h*.68f,length*.66f,h+2,1,4);
  Blob(g,0x301422,0,0,length*.68f,-1,length,-2,length-1,h*.42f,length*.56f,h);
  for(int k=1;k<8;k++){
   float f=k/8f,a=length*f,b=-1.7f*f,sz=Math.Min(h*.49f,2.2f)*S(f*3.14f);
   using(var brush=new SolidBrush(C(0xfff6de)))g.FillPolygon(brush,Pts(new[]{a-1,b,a+1,b-.15f,a-.25f,b+sz}));
  }
  Line(g,C(0x192832),.8f,-1,0,length*.58f,-.8f,length,-2);g.Restore(st);
 }
 static void GreatWhite(Graphics g,float t,float bite){
  float u=S(t),v=Co(t),k=u*5;
  var st=g.Save();g.TranslateTransform(-72,0);g.ScaleTransform(.83f+.17f*v,1);g.RotateTransform(6*u);
  Fade(g,0x215263,0x607e8a,6,0,-7,-6,-21,-26,-33,-36,-32,-30,-26,-24,-16,0,-26,21,-32,29,-23,25,-4,7);
  Line(g,C(0xadc5c7,180),1,-32,-35,-20,-24,-9,-9,0,-2);g.Restore(st);
  Fade(g,0x254451,0x0c2736,-24,-14,-11,-21,-4,-40,0,-44,8,-29,20,-15);
  Line(g,C(0xa6e1e7,146),.83f,0,-43,7,-29,19,-16);
  Blob(g,0x203b4b,-57,-5,-53,-12,-49,-9,-42,-5);
  Blob(g,0x7c9496,-59,4,-54,10,-42,6);
  Blob(g,0x759096,-43,9,-40,19,-22,12);
  Fade(g,0x4c727e,0x162e43,38,10,26,27,11,35,14,13);
  g.DrawImage(Skin(4,-75,100),-75,-36,175,72);
  for(int i=0;i<5;i++){
   float x=32+i*4f;Line(g,C(0x132935,228),1.3f,x,-9+i*.62f,x+1.7f,-1,x-.2f,8-i*.42f);
   Line(g,C(0xc4d6d2,117),.6f,x+1,-8+i*.62f,x+2.8f,-1,x+.8f,7-i*.42f);
  }
  Fade(g,0x304e60,0x0b263d,33,6,19,12,-12,38+k,-21,41+k,-10,26,11,9);
  Line(g,C(0x8aabb5,155),.82f,31,8,9,22,-20,41+k);
  Jaw(g,63,4,25,bite,true);Iris(g,75,-4.6f,2.2f,0x425666);
  Dot(g,C(0x263944),92,-2,.95f,.65f);
 }
 static void RedBelly(Graphics g,float t,float bite){
  var st=g.Save();g.TranslateTransform(-40,0);g.ScaleTransform(.8f+.19f*Co(t),1);g.RotateTransform(S(t)*8);
  Fade(g,0x182d38,0x78291e,3,-4,-25,-23,-21,-5,-22,4,-26,24,-10,14,2,4);
  for(int i=-6;i<=6;i++)Line(g,C(0xffb28b,82),.6f,0,0,-21,i*3);g.Restore(st);
  Fin(g,0x426678,0x192634,-7,-27,-28,-15,-24,-35,-21,-44,1,-34,9,-28);
  Fin(g,0xa6381e,0x361926,-3,24,-32,16,-24,29,-13,39,11,31,7,23);
  Blob(g,0x292d34,-37,-10,-33,-18,-28,-14,-26,-10);
  g.DrawImage(Skin(3,-43,57),-43,-36,100,72);
  Line(g,C(0x40251f,181),1.3f,30,-20,24,-9,21,9,27,18,37,17);
  Line(g,C(0xffdfc6,155),1,31,-18,25,-7,23,9,28,16);
  Fin(g,0xc6572d,0x5f201e,24,7,25,6,6,11,-2,20,15,18,24,12+S(t)*3);
  Iris(g,39,-8,4.8f,0xff5c18);Dot(g,C(0x162334),49,-5,1,.7f);
  Jaw(g,39,3,17,bite,false);
 }
 static void ReefFish(Graphics g,int n,float t){
  int col=n==0?0xf67718:n==1?0xffcb13:0xe84e41;
  float u=S(t),h=n==0?21:n==1?27:8;
  var z=g.Save();g.TranslateTransform(-31,0);g.ScaleTransform(.77f+.22f*Co(t),1);g.RotateTransform(u*7);
  if(n==2)Fade(g,0x40f7ff,0xfe2b18,2,0,-20,-9,-16,0,-20,9);
  else{
   Fade(g,col,0xad4004,4,0,-15,-12,-21,-11,-22,0,-21,11,-15,12);
   Line(g,C(0x24222a),2,-20,-10,-21,0,-20,10);
   for(int i=-5;i<=5;i++)Line(g,C(0xffffc5,116),.6f,1,0,-20,i*2);
  }
  g.Restore(z);
  Fin(g,col,n==2?0x39b9bf:0x3e2826,-4,-h*.68f,-25,-h*.35f,-18,-h*1.22f,-9,-h*1.28f,-5,-h*1.12f,5,-h*1.33f,20,-h*.76f);
  Fin(g,col,0x642821,-8,h*.6f,-26,h*.39f,-21,h*.94f,-13,h*1.08f,1,h*.8f);
  g.DrawImage(Skin(n,-33,46),-33,-36,79,72);
  if(n<2){
   Line(g,C(0x58251e,140),.7f,26,-11,23,1,26,10,32,12);
   Fin(g,col,0x7b3019,22,4,22,1,7,4,4,10+4*u,13,14+3*u,21,9);
   Line(g,C(0x43201b),.77f,39,3,43,3,46,1);
  }
  Iris(g,34,n==2?-1:-4,n==2?2.4f:3.55f,0xffac39);
 }
}}
