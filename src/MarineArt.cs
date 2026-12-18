using System;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace TideDesk {
static partial class Paint {
 public static Color C(int h,int a=255){return Color.FromArgb(Math.Min(255,Math.Max(0,a)),h>>16&255,h>>8&255,h&255);}
 public static float S(double x){return (float)Math.Sin(x);}
 public static float Co(double x){return (float)Math.Cos(x);}
 public static PointF P(float x,float y){return new PointF(x,y);}
 public static PointF[] Pts(float[] a){var r=new PointF[a.Length/2];for(int i=0;i<r.Length;i++)r[i]=P(a[2*i],a[2*i+1]);return r;}
 public static Graphics Quality(Graphics g){g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;return g;}
 public static void Dot(Graphics g,Color c,float x,float y,float w,float h){using(var b=new SolidBrush(c))g.FillEllipse(b,x-w,y-h,w*2,h*2);}
 public static void Line(Graphics g,Color c,float w,params float[] a){
  using(var p=new Pen(c,w)){p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;if(a.Length==4)g.DrawLine(p,a[0],a[1],a[2],a[3]);else g.DrawCurve(p,Pts(a),.5f);}
 }
 public static void Blob(Graphics g,int col,params float[] a){using(var b=new SolidBrush(C(col)))g.FillClosedCurve(b,Pts(a),FillMode.Winding,.5f);}
 public static void Fade(Graphics g,int col,int end,params float[] a){
  using(var path=new GraphicsPath()){path.AddClosedCurve(Pts(a),.5f);var r=path.GetBounds();r.Inflate(.5f,1);using(var b=new LinearGradientBrush(r,C(col),C(end),90f))g.FillPath(b,path);}
 }
 public static void Glow(Graphics g,int col,int opacity,float x,float y,float rx,float ry){
  using(var p=new GraphicsPath()){p.AddEllipse(x-rx,y-ry,rx*2,ry*2);using(var b=new PathGradientBrush(p)){b.CenterColor=C(col,opacity);b.SurroundColors=new[]{C(col,0)};g.FillPath(b,p);}}
 }
 public static void Label(Graphics g,string s,float x,float y,float size,Color col,bool bold=false){
  using(var f=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))using(var b=new SolidBrush(col))g.DrawString(s,f,b,x,y,StringFormat.GenericTypographic);
 }
 static void Eye(Graphics g,float x,float y,float r){
  Dot(g,C(0x142343,150),x,y+.7f,r+1.4f,r+1.4f);Dot(g,C(0xfff5c8),x,y,r+.8f,r+.8f);Dot(g,C(0x08152e),x+.22f,y,r,r);Dot(g,Color.White,x+r*.38f,y-r*.39f,r*.31f,r*.31f);
 }
 public static void Creature(Graphics g,int n,float t,float bite=0){
  float u=S(t),v=Co(t),k=u*7;
  if(n==6){
   Glow(g,0x32eaff,66,3,0,83,42);
   Fade(g,0x0f6496,0x132d6a,-10,3,7,8,-8,16,-30,21+v*4,-18,12);
   Fade(g,0x87fbff,0x115298,-42,k,-53,k-2,-68,k-15,-65,k-6,-62,k+1,-69,k+15,-55,k+10);
   Blob(g,0x114780,-31,-4,-30,-14,-18,-9,-9,-7);
   Fade(g,0x469aca,0x071944,-56,k,-34,k*.5f-6,-15,-11,8,-17,28,-16,45,-9,49,-3,47,5,34,14,10,18,-14,13,-34,k*.5f+6);
   Fade(g,0xe1fff5,0x5fbcdb,-32,6,0,9,21,7,39,6,48,-1,47,6,34,15,14,18,-8,15);
   for(int i=0;i<6;i++){float x=i*3;Line(g,C(0x247e9d,144),.53f,46-x*.5f,5+x*.26f,35-x,10+x*.3f,14-x*.65f,11+x*.4f);}
   Line(g,C(0x83fcff),1,-47,k-1,-22,-8,9,-16,27,-15,41,-11);
   for(int i=0;i<23;i++){float x=-34+i*3.2f;Dot(g,C(0xb8ffff,120+i%3*45),x,-3+S(i*2.6)*2-6*S((x+32)*.041),i%4==0?1:.53f,.54f);}
   Fade(g,0x2067a2,0x99f6ff,12,5,1,8,-9,17+5*v,-25,30+8*v,-4,25+7*v,14,13);
   Line(g,C(0xcefffa),1.1f,-23,29+8*v,-3,24+7*v,10,16);
   Iris(g,26,1,1.43f,0x507387);Line(g,C(0x072341),.85f,32,5,41,4,48,-2);return;
  }
  if(n==5){
   float y=28+15*u;
   Line(g,C(0x78edff),1.5f,-10,1,-38,1,-53,k,-74,-k);
   Fade(g,0x22286e,0x52e3fa,-23,1,-14,-8,14,-y,7,-9,25,-4,27,2,10,7,7,12,16,y,-13,10);
   Fade(g,0x74fdff,0x3346a3,-27,1,1,-9,23,-4,30,-6,24,0,30,6,13,6);
   for(int i=-2;i<=2;i++)Dot(g,C(0xbdfaff),-11+i*5,i*i*.7f,1,1);
   Iris(g,19,-2,1.3f,0x94c5c5);return;
  }
  if(n==4){
   g.ScaleTransform(1+.09f*u,1-.09f*u);Glow(g,0xff60dc,145,0,4,48,48);
   for(int i=-3;i<=3;i++){float x=i*4.3f;
    Line(g,C(i%2==0?0xffb9fd:0xf578ff,205),i%2==0?1.8f:1.1f,x,-1,x+3*u,9,x+4*v,18,x-5*u,26,x+6*S(t+i),i%2==0?44:33);}
   Fade(g,0xffd4fe,0x8e4cff,-22,0,-19,-14,-10,-22,1,-24,14,-20,21,-10,22,0,15,4,8,2,0,5,-9,2,-16,4);
   for(int i=-2;i<=2;i++){Line(g,C(0xffecff,139),1.2f,i*.6f,-22,i*6,-14,i*9,0);Dot(g,C(0xffedfc),i*8.3f,0,2,1.5f);}
   Dot(g,C(0xffffff,188),-9,-15,4,2);return;
  }
  if(n==3){
   Line(g,C(0xf58339),5,1,7,-8,21,-3,30,6,29,8,23,3,21,0,24);
   Blob(g,0xffae56,-6,7,-16,0,-13,9+3*v,-16,13,-4,12);
   Fade(g,0xffd867,0xe95c39,1,18,-7,18,-7,1,-3,-10,-6,-22,2,-29,12,-24,17,-18,25,-16,24,-12,11,-11,6,-8,11,6);
   Dot(g,C(0xffed9b),4,5,6,9); Iris(g,9,-20,2.4f,0xffaf28);
   for(int i=0;i<6;i++)Dot(g,C(0xffd66d),-5+S(i)*2,-20+i*6,2.7f,2.4f);return;
  }
  if(n==7)RedBelly(g,t,bite);
  else if(n==8)GreatWhite(g,t,bite);
  else if(n==9)Guest.Draw(g,t,bite);
  else ReefFish(g,n,t);
 }
}
}

