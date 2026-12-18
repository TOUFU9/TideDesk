using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
namespace TideDesk{
 // Local game texture. Only texels inside the guest silhouette enter the executable.
 static class Guest {
  const int W=400,H=760;
  static readonly Bitmap body=Read();
  static Bitmap Read(){
   using(var src=typeof(Guest).Assembly.GetManifestResourceStream("guest.tex")){
    if(src==null)return null;
    using(var raw=new Bitmap(src))return new Bitmap(raw);
   }
  }
  public static bool Ready{get{return body!=null;}}
  public static void Draw(Graphics g,float t,float bite){
   if(body==null)return;
   var st=g.Save();
   g.ScaleTransform(-1,1);
   g.RotateTransform(-71+3*Paint.S(t*.65f)-3*bite);
   g.ScaleTransform(.235f,.235f);
   g.TranslateTransform(-200,-370);
   g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   g.DrawImage(body,new Rectangle(0,0,W,588),0,0,W,588,GraphicsUnit.Pixel);
   for(int leg=0;leg<2;leg++){
    var a=g.Save();
    float x=leg==0?152:257;
    g.TranslateTransform(x,583);g.RotateTransform((leg==0?1:-1)*(2+2*Paint.S(t)));g.TranslateTransform(-x,-583);
    int left=leg==0?0:204;
    g.DrawImage(body,new Rectangle(left,584,leg==0?204:196,176),left,584,leg==0?204:196,176,GraphicsUnit.Pixel);
    g.Restore(a);
   }
   g.Restore(st);
  }
 }
}
