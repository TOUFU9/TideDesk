using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Drawing2D; using System.Drawing.Imaging; using System.Linq; namespace TideDesk {
class Ocean {
 public static readonly string[] Names={"珊瑚小丑鱼","柠檬蝶鱼","霓虹灯鱼群","金色海马","月光水母","星斑鳐","深海蓝鲸"};
 public static readonly int[] Goals={0,5,30,60,180,480,1440};
 public static int Level(double seconds){int l=0;while(l<6 && seconds>=Goals[l+1]*60)l++;return l;}
 public static string Goal(int i){return Goals[i]<60?Goals[i]+" 分钟":Goals[i]/60+" 小时";}
 class Swimmer {public int type; public float x,y,v,vy,home,speed,size,seed,dir,phase,bite,wait;}
 class Crumb {public float x,y,life,speed;}
 List<Swimmer> school=new List<Swimmer>();
 List<Crumb> treats=new List<Crumb>();
 Random rng=new Random(2036);
 public Bitmap backdrop;public float W,H,scale,time; public int max;public bool slim,glass; public bool shoot; public bool shark=true,piranha=true,buddy=true; public int bites; public int eaters; public bool Active(int n){if(shoot&&n>0&&n<7)return false;return n==7?piranha:n==8?shark:n==9?buddy:true;}
 float waveAt,fx,fy;
 float R(float x=1){return (float)rng.NextDouble()*x;}
 static float S(double t){return Paint.S(t);}
 static float Co(double t){return Paint.Co(t);}
 static Color C(int c,int a=255){return Paint.C(c,a);}
 static float clamp(float f,float lo,float hi){return Math.Max(lo,Math.Min(hi,f));}
 public Ocean(int w,int h,bool strip,int unlocked){
  slim=strip;H=strip?152:320;scale=Math.Min(h/H,w/650f);W=w/scale;H=h/scale;max=unlocked;
  backdrop=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
  using(var g=Paint.Quality(Graphics.FromImage(backdrop))){g.ScaleTransform(scale,scale);Background(g);}
  Add(6,.19f,.285f,1.42f,28);
  Add(5,.93f,.67f,.86f,-46);
  Add(4,.755f,.47f,.77f,-8);Add(4,.83f,.61f,.61f,-10);
  Add(3,.066f,.64f,.84f,8);
  Add(8,.62f,.335f,1.57f,-66);
  Add(0,.345f,.425f,.93f,38);Add(0,.245f,.505f,.64f,36);Add(0,.288f,.60f,.57f,43);
  for(int i=0;i<5;i++)Add(2,.405f+.032f*i,.725f+S(i*3.8)*.042f,.49f+R(.08f),-42-R(13));
  Add(1,.73f,.66f,.725f,-39);Add(1,.788f,.72f,.57f,-45);
  Add(7,.175f,.69f,1.05f,46);
  Add(9,.864f,.34f,1.01f,-42);
 }
 void Add(int n,float x,float y,float size,float vx){
  if(n<7&&n>max)return;
  if(slim && n==8){y=.49f;size=1.34f;}
  if(slim&&n==6)y=.37f;
  if(max<2 && n==0){if(x>.335f)y=.42f;else if(x<.27f)y=.31f;else y=.65f;}
  school.Add(new Swimmer{type=n,x=x*W,y=y*H,home=y*H,size=size*(slim?.72f:1f),speed=vx,v=vx,seed=R(30),dir=Math.Sign(vx)});
 }
 void Plant(Graphics g,float x,float y,float h,int a,int b){
  for(int i=-2;i<=2;i++){
   float bend=i*h*.18f,ht=h*(.55f+R(.55f)),q=R(.16f)*h;
   Paint.Fade(g,a,b,x,y,x+bend*.5f-h*.08f,y-ht*.48f,x+bend-q,y-ht,x+bend*.5f+h*.03f,y-ht*.52f,x+h*.05f,y);
  }
 }
 void Coral(Graphics g,float x,float y,float length,float angle,int d,int col){
  float x1=x+S(angle)*length,y1=y-Co(angle)*length;
  Paint.Line(g,C(col),Math.Max(1,length*.33f),x,y,x1,y1);
  if(d==0){Paint.Dot(g,C(0xffccaa),x1,y1,1.58f,1.58f);return;}
  Coral(g,x1,y1,length*(.64f+R(.18f)),angle+R(.55f)-.21f,d-1,col);
  Coral(g,x1,y1,length*.71f,angle-(R()>.5f?1:-1)*(.47f+R(.6f)),d-1,col);
 }
 void Background(Graphics g){
  float top=slim?14:12;
  using(var brush=new LinearGradientBrush(new RectangleF(0,-1,W,H+3),C(0x00bfe8),C(0x020c2e),90f)){
   brush.InterpolationColors=new ColorBlend{Colors=new[]{C(0x1abbbf,slim?70:165),C(0x03587a,slim?115:212),C(0x032743,slim?165:248),C(0x010e23,slim?203:255)},Positions=new[]{0f,.29f,.66f,1f}};
   g.FillRectangle(brush,0,top,W,H);
  }
  for(float x=-80;x<W+200;x+=R(230)+105){
   Paint.Glow(g,0x2ce9ed,slim?42:115,x,top+11,210,H*.85f);
   for(int j=0;j<6;j++){
    float l=x+R(143),a=3+R(25);
    using(var beam=new LinearGradientBrush(new RectangleF(0,0,W,H),C(0xb1fff9,6+(int)R(21)),C(0x26cec7,0),90f))
      g.FillPolygon(beam,Paint.Pts(new[]{l,top,l+a,top,l+a-H*.36f,H*.92f,l-H*.53f,H*.92f}));
   }
  }
  for(int i=0;i<W*.16f;i++){
   float x=R(W),y=R(H-top-8)+top+4;Paint.Dot(g,C(0x94ffff,(int)R(115)),x,y,R(1.45f),1);
  }
  float f=slim?.56f:1;
  for(float x=-15;x<W+30;x+=18+R(26)){
   float ht=f*(12+R(37)+18*Co(x*.019));
   Plant(g,x,H+2,Math.Max(8,ht+R(17)),0x12618a,0x08224e);
  }
  for(float x=0;x<W;x+=100+R(142)){
   float yf=H-8, size=(.58f+R(.57f))*f;
   Plant(g,x-18,yf+5,size*84,0x127c7b,0x061837);Plant(g,x+38,yf+8,size*55,0x096274,0x061632);
   for(int i=0;i<3;i++)Coral(g,x+i*6,yf,(14+R(12))*size,(i-1)*.46f,3,i==0?0x7e416a:0xd76d61);
   Paint.Dot(g,C(0x092043),x,yf+12,45*size,21*size);
   Plant(g,x-21,yf+12,size*36,0x149789,0x082144);
  }
  for(float x=0;x<W+30;x+=5+R(15)){
   float y=H+1+S(x*.025f)*4;
   Paint.Dot(g,C(0x030f2b),x,y,18,7+R(8));
   Paint.Dot(g,C(0x13506a),x,y-5,5+R(6),1+R(3));
   if(R()>.69){Paint.Glow(g,0x1aefde,110,x,y-10,9,8);Paint.Dot(g,C(0x91ffde),x,y-11,1.6f,1.2f);}
  }
 }
 public void Feed(float x,float y) {
  fx=clamp(x/scale,24,W-24);fy=clamp(y/scale,21,H-25);waveAt=time+.92f;
  for(int i=0;i<16;i++)treats.Add(new Crumb{x=fx+R(138)-69,y=fy-R(17),life=6+R(2),speed=9+R(8)});
  if(treats.Count>45)treats.RemoveRange(0,treats.Count-45);
 }
 public void Update(float dt,float mx,float my){
  time+=dt;mx/=scale;my/=scale;
  foreach(var c in treats){c.y+=dt*c.speed;c.x+=S(time*3+c.speed)*dt*6;c.life-=dt;}
  treats.RemoveAll(c=>c.y>H-13||c.life<=0);
  foreach(var a in school){
   int id=a.type;if(!Active(id))continue;
   bool big=id==8,red=id==7,pet=id==9;
   bool mobile=id<=2||big||red||pet;
   float t=time+a.seed,baseX=a.speed,baseY=a.home+S(t*1.24)*H*.032f+Co(t*.83)*H*.046f;
   float nose=(big?87:red?55:pet?70:43)*a.size,xx=a.x+nose*a.dir;
   a.wait-=dt;a.bite=Math.Max(0,a.bite-dt*3.8f);
   Crumb closest=null;float dis=float.MaxValue;
   if(mobile&&a.wait<.13f&&(id!=2||S(a.seed)>.65f))foreach(var c in treats){
    if(c.life<5.2f && (c.x-fx)*(c.x-fx)>19600)continue; float d=(c.x-xx)*(c.x-xx)+(c.y-a.y)*(c.y-a.y);
    if(d<dis){dis=d;closest=c;}
   }
   bool mouse=mx>=0&&my>=0&&my<=H;
   if(id==2 || (id==0 && a.size<(slim?.61f:.80f)))closest=null;bool lure=closest!=null||(mobile&&mouse&&a.wait<0&&Math.Abs(a.x-mx)<W*(id>=7?.99f:.47f));
   if(lure){
    float tx=closest==null?mx:closest.x,ty=closest==null?my:closest.y;
    if(closest==null){
     float dist=id==2?185:big?46:red?79:pet?60:156;
     tx+=dist*Co(t*(big?.6:1.25));ty+=S(t*1.45)*H*(big?.055f:id==2?.27f:.145f);
    }
    float side=Math.Abs(tx-a.x)<nose+5?(a.dir>=0?1:-1):Math.Sign(tx-a.x);
    float vMax=big?356:red?448:pet?302:175;
    float target=tx-side*nose*.96f;if(closest==null&&big)target-=side*63;if(closest==null&&pet)target+=side*11;
    if(Math.Sign(a.dir)!=side&&Math.Abs(tx-a.x)>=nose+4)target=tx;
    baseX=clamp((target-a.x)*(big?3.4f:red?5.7f:3.7f),-vMax,vMax);
    baseY=ty;
    if(closest!=null){
     float range=(big?25:red?17:pet?18:13)*a.size;
     if(dis<range*range*4)a.bite=1;
     if(dis<range*range){bites++;eaters|=1<<id;treats.Remove(closest);a.wait=big?2.45f:red?.92f:pet?1.22f:.98f;a.bite=.92f;a.speed=Math.Abs(a.speed)*Math.Sign(a.dir);}
    }
   }else{
    float turn=(big?151:id==6?90:68)*a.size;
    if(a.x<turn)a.speed=Math.Abs(a.speed);if(a.x>W-turn)a.speed=-Math.Abs(a.speed);
    baseX=a.speed*(1+.21f*S(t*1.4));if(a.wait>0){baseX*=big?2.35f:red?3.65f:2.1f;if(big)baseY=H*.29f;if(pet)baseY=H*.73f;}
   }
   foreach(var n in school){
    if(n==a||!Active(n.type)||(pet&&closest!=null))continue;
    float dx=a.x-n.x,dy=a.y-n.y;float rr=(a.size+n.size)*(id==2?18:id==9||n.type==9?53:34);
    if(n.type==9 && big && Math.Abs(dx)<184*a.size && Math.Abs(dy)<93 && closest==null)baseY=n.y+(n.y<H*.5f?115:-115);else if(n.type==8&&!big&&mobile&&Math.Abs(dx)<(pet?146:120)*n.size&&Math.Abs(dy)<(pet?58:40)*n.size){
     baseY=n.y+(dy>0?1:-1)*(pet?102:77);if(id<3)baseX+=dx>0?70:-70;
    }else if(dx*dx+dy*dy<rr*rr&&mobile&&!big){baseY+=dy>0?32:-32;baseX+=dx>0?47:-47;}
   }
   if((pet||big) && closest!=null && Math.Abs(a.x-closest.x)<nose*.83f && Math.Sign(a.dir)==Math.Sign(a.x-closest.x)){baseX=Math.Sign(a.dir)*115; a.wait=1.3f;a.speed=Math.Sign(a.dir)*Math.Abs(a.speed);}
   if(pet&&closest!=null&&a.wait<=0)baseY=closest.y-2;float high=big?44:red?41:id==6?23:pet?44:21,low=big?45:red?40:id==6?32:pet?44:21;
   baseY=clamp(baseY,14+high*a.size,H-8-low*a.size);
   float accel=big?3.1f:red?7:4;
   a.v+=(baseX-a.v)*Math.Min(1,dt*accel);
   a.vy+=(clamp((baseY-a.y)*(red?5.3f:3.2f),-165,165)-a.vy)*Math.Min(1,dt*5.6f);
   float edge=(big?73:pet?73:red?45:26)*a.size;
   a.x=clamp(a.x+dt*a.v,edge,W-edge);a.y+=a.vy*dt;
   if(Math.Abs(a.v)>15&&(!lure||Math.Abs(a.x-(closest!=null?closest.x:mx))>nose+3||Math.Abs(a.dir)<.7f))a.dir+=(Math.Sign(a.v)-a.dir)*Math.Min(1,dt*(big?6f:10));else a.dir+=((a.dir>=0?1:-1)-a.dir)*Math.Min(1,dt*10);
   a.phase+=dt*((big?2.45f:id>=4&&id<=6?1.9f:4.1f)+Math.Abs(a.v)*(big?.012f:.027f));
  }
 }
 public void Draw(Graphics g){
  if(!glass)g.DrawImageUnscaled(backdrop,0,0);
  var root=g.Save();g.ScaleTransform(scale,scale);
  float top=slim?14:12;
  if(!glass)using(var p=new Pen(C(0x8affff,205),1.3f))using(var b=new SolidBrush(C(0x13cade,136))){
   PointF[] a=new PointF[(int)(W/9)+4];
   for(int i=0;i<a.Length-2;i++){float x=i*9;a[i]=Paint.P(x,top-4+3*S(time*1.8f+x*.032f)+1.5f*Co(x*.061f-time*1.29f));}
   a[a.Length-2]=Paint.P(W+10,top+1);a[a.Length-1]=Paint.P(0,top+1);g.FillPolygon(b,a);g.DrawLines(p,a.Take(a.Length-2).ToArray());
  }
  for(int i=0;i<W/14;i++){
   float x=(i*177.31f+1024+308*S(i*11.8))%W+6*S(i+time*.7),y=H-((i*131.47f+128+111*Co(i*9.4)+time*(11+i%17))%(H-top-2)),r=.6f+i%6*.54f;
   using(var p=new Pen(C(0x9cffff,89),.9f))g.DrawEllipse(p,x-r,y-r,2*r,2*r);
   Paint.Dot(g,C(0xbfffff,181),x-r*.38f,y-r*.53f,r*.32f,r*.32f);
  }
  foreach(var a in school){
   if(!Active(a.type))continue;var st=g.Save();g.TranslateTransform(a.x,a.y);
   g.RotateTransform(clamp(a.vy*(a.type==8?.062f:a.type==9?.08f:.18f),-19,19)*a.dir);
   g.ScaleTransform(a.size*(a.dir>=0?1:-1)*(a.type==9?1:.76f+.24f*Math.Abs(a.dir)),a.size);
   Paint.Creature(g,a.type,a.phase+a.seed,a.bite);g.Restore(st);
  }
  foreach(var c in treats){Paint.Dot(g,C(0xff8c30),c.x,c.y,3,3);Paint.Dot(g,C(0xffef94),c.x,c.y-1,2.2f,2.2f);}
  if(waveAt>time){float f=waveAt-time;using(var p=new Pen(C(0xffefb7,(int)(f*255)),2))g.DrawEllipse(p,fx-64+60*f,fy-26+24*f,128-120*f,52-48*f);}
  g.Restore(root);
 }
}

}









