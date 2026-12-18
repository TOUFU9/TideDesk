using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace TideDesk {
static class Native {
 [StructLayout(LayoutKind.Sequential)]public struct Last{public uint size,tick;}
 [StructLayout(LayoutKind.Sequential,Pack=1)]public struct Blend{public byte op,flags,opacity,alpha;}
 [StructLayout(LayoutKind.Sequential)]public struct Header{
  public int size,width,height;public short planes,bits;public int compression,image,x,y,used,important;
 }
 [DllImport("user32.dll")]public static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")]public static extern bool GetLastInputInfo(ref Last info);
 [DllImport("user32.dll")]public static extern bool RegisterHotKey(IntPtr h,int id,int mod,int key);
 [DllImport("user32.dll")]public static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll")]public static extern int GetWindowLong(IntPtr h,int i);
 [DllImport("user32.dll")]public static extern int SetWindowLong(IntPtr h,int i,int value);
 [DllImport("user32.dll")]public static extern bool DestroyIcon(IntPtr h);
 [DllImport("user32.dll")]public static extern bool UpdateLayeredWindow(IntPtr wnd,IntPtr screen,ref Point dest,ref Size size,IntPtr src,ref Point origin,int key,ref Blend blend,int flags);
 [DllImport("gdi32.dll")]public static extern IntPtr CreateCompatibleDC(IntPtr src);
 [DllImport("gdi32.dll")]public static extern IntPtr CreateDIBSection(IntPtr dc,ref Header info,int usage,out IntPtr data,IntPtr file,int offset);
 [DllImport("gdi32.dll")]public static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")]public static extern bool DeleteObject(IntPtr o);
 [DllImport("gdi32.dll")]public static extern bool DeleteDC(IntPtr dc);
 public static uint Idle(){
  Last l=new Last{size=8};return GetLastInputInfo(ref l)?unchecked((uint)Environment.TickCount-l.tick):uint.MaxValue;
 }
}
class Layer : IDisposable {
 IntPtr dc,dib,old; Bitmap bitmap;public Graphics canvas;
 public Layer(int w,int h){
  dc=Native.CreateCompatibleDC(IntPtr.Zero);
  Native.Header bi=new Native.Header{size=40,width=w,height=-h,planes=1,bits=32};
  IntPtr data;dib=Native.CreateDIBSection(dc,ref bi,0,out data,IntPtr.Zero,0);
  if(dib==IntPtr.Zero)throw new InvalidOperationException("无法创建透明窗口");
  old=Native.SelectObject(dc,dib);bitmap=new Bitmap(w,h,w*4,PixelFormat.Format32bppPArgb,data);
  canvas=TideDesk.Paint.Quality(Graphics.FromImage(bitmap));
 }
 public bool Show(IntPtr handle,Point dest,byte opacity){
  canvas.Flush();Size size=bitmap.Size;Point zero=Point.Empty;Native.Blend b=new Native.Blend{opacity=opacity,alpha=1};
  return Native.UpdateLayeredWindow(handle,IntPtr.Zero,ref dest,ref size,dc,ref zero,0,ref b,2);
 }
 public void Dispose(){canvas.Dispose();bitmap.Dispose();Native.SelectObject(dc,old);Native.DeleteObject(dib);Native.DeleteDC(dc);}
}
class Record{
 public double total,focus;public bool paused,locked;
 public void Tick(double dt,uint idle){
  if(locked||paused||dt>3||dt<=0)return;
  if(focus>0){total+=Math.Min(focus,dt);focus=Math.Max(0,focus-dt);}
  else if(idle<300000)total+=dt;
 }
 public string Format(){
  int v=(int)(focus>0?Math.Ceiling(focus):total);
  if(focus>0)return "专注  "+(v/60).ToString("00")+"∶"+(v%60).ToString("00");
  return (v/3600)+" 小时 "+(v/60%60)+" 分";
 }
}
partial class Tank:Form{
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TideDesk");
 string PathData {get{return Path.Combine(folder,"reef.txt");}}
 readonly Record log=new Record();
 readonly NotifyIcon tray=new NotifyIcon();
 readonly ContextMenuStrip menu=new ContextMenuStrip();
 readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 readonly Stopwatch watch=Stopwatch.StartNew();
 Layer layer; Ocean sea; Icon appIcon;
 bool shoot,shark=true,piranha=true,buddy=true;bool glass,pass=true,wide,preview,hidden,altMenu,quiet,init,saveWarn,hover=true;
 double stamp,lastWrite,until,nextFeed,hoverTime,toastTill;
 string toast="";Point anchor;Rectangle area;
 bool IsWide {get{return wide||preview||shoot;}}
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.ExStyle|=0x80000|0x80|0x8000000|(pass?32:0);return cp;}}
 public Tank(){
  Text="潮汐鱼缸 · TideDesk";FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
  ShowInTaskbar=false;TopMost=true;AutoScaleMode=AutoScaleMode.None;
  using(var b=new Bitmap(64,64)){
   using(var g=TideDesk.Paint.Quality(Graphics.FromImage(b))){TideDesk.Paint.Dot(g,TideDesk.Paint.C(0x00537c),32,32,32,32);g.TranslateTransform(35,33);TideDesk.Paint.Creature(g,0,0);}
   IntPtr ic=b.GetHicon();using(var shell=Icon.FromHandle(ic))appIcon=(Icon)shell.Clone();Native.DestroyIcon(ic);
  }
  Icon=appIcon;tray.Icon=appIcon;tray.Text="潮汐鱼缸 · 点击打开菜单";
  menu.ShowImageMargin=false;menu.Font=new Font("Microsoft YaHei UI",10f);
  tray.MouseClick+=(s,e)=>ShowMenu();
  MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Right)ShowMenu();else if(e.Button==MouseButtons.Left)sea.Feed(e.X,e.Y);};
  timer.Interval=40;timer.Tick+=(s,e)=>Frame();
  Microsoft.Win32.SystemEvents.SessionSwitch+=Session;
 }
 void Session(object sender,Microsoft.Win32.SessionSwitchEventArgs a){
  if(a.Reason==Microsoft.Win32.SessionSwitchReason.SessionLock||a.Reason==Microsoft.Win32.SessionSwitchReason.RemoteDisconnect||a.Reason==Microsoft.Win32.SessionSwitchReason.ConsoleDisconnect)log.locked=true;
  if(a.Reason==Microsoft.Win32.SessionSwitchReason.SessionUnlock||a.Reason==Microsoft.Win32.SessionSwitchReason.RemoteConnect||a.Reason==Microsoft.Win32.SessionSwitchReason.ConsoleConnect)log.locked=false;
 }
 void LoadState(){
  if(!File.Exists(PathData))return;
  try{string[] a=File.ReadAllLines(PathData);long seconds;
   if(a.Length>=5&&long.TryParse(a[0],out seconds)&&seconds>=0&&seconds<int.MaxValue){log.total=seconds;wide=a[1]=="1";quiet=a[2]=="1";log.paused=a[3]=="1";hover=a[4]!="0";glass=a.Length>5&&a[5]=="1";if(a.Length>=9){shark=a[6]!="0";piranha=a[7]!="0";buddy=a[8]!="0";}}
  }catch(IOException){saveWarn=true;}catch(UnauthorizedAccessException){saveWarn=true;}
 }
 void Save(){
  try{
   Directory.CreateDirectory(folder);
   File.WriteAllLines(PathData+".tmp",new[]{((long)log.total).ToString(),wide?"1":"0",quiet?"1":"0",log.paused?"1":"0",hover?"1":"0",glass?"1":"0",shark?"1":"0",piranha?"1":"0",buddy?"1":"0"});
   if(File.Exists(PathData))File.Replace(PathData+".tmp",PathData,null);else File.Move(PathData+".tmp",PathData);
   saveWarn=false;
  }catch(IOException){saveWarn=true;}catch(UnauthorizedAccessException){saveWarn=true;}
 }
 protected override void OnShown(EventArgs e){
  base.OnShown(e);altMenu=Native.RegisterHotKey(Handle,1,0x4003,(int)Keys.Q);tray.Visible=true;
  bool fresh=!File.Exists(PathData);LoadState();
  if(fresh){wide=true;}
  Rebuild();init=true;stamp=watch.Elapsed.TotalSeconds;
  Notify((fresh?"人家上班摸鱼，我上班喂鱼   ·   停一停，撒鱼食":"潮汐鱼缸")+"    "+(altMenu?"Ctrl + Alt + Q 打开菜单":"点击托盘小鱼打开菜单"),4);
  Frame();timer.Start();
 }
 void Rebuild(){
  area=Screen.PrimaryScreen.WorkingArea;
  int h=(int)Math.Min(area.Height*(IsWide?.355:.112),area.Width*(IsWide?.34:.16));h=Math.Max(55,h);
  Bounds=new Rectangle(area.Left,area.Bottom-h,area.Width,h);
  if(sea!=null)sea.backdrop.Dispose();if(layer!=null)layer.Dispose();
  sea=new Ocean(Width,Height,!IsWide,preview?6:Ocean.Level(log.total));sea.shoot=shoot;sea.buddy=buddy;sea.shark=shark;sea.piranha=piranha;layer=new Layer(Width,Height);
 }
 void Notify(string message,int seconds=4){toast=message;toastTill=watch.Elapsed.TotalSeconds+seconds;}
 void Frame(){
  double now=watch.Elapsed.TotalSeconds,delta=now-stamp;stamp=now;
  uint idle=Native.Idle();double before=log.focus;int was=Ocean.Level(log.total);
  log.Tick(delta,idle);
  if(before>0&&log.focus==0){Notify("专注完成  ·  休息一下，看看小鱼吧");tray.ShowBalloonTip(3500,"潮汐鱼缸","专注完成，记得休息一下。",ToolTipIcon.Info);}
  if(was!=Ocean.Level(log.total)){
   string msg="新伙伴游来了  ·  "+Ocean.Names[Ocean.Level(log.total)];Notify(msg,7);tray.ShowBalloonTip(4000,"潮汐鱼缸",msg,ToolTipIcon.Info);
   if(!preview)Rebuild();Save();
  }
  if(now-lastWrite>15){Save();lastWrite=now;}
  if(preview&&now>=until){preview=false;Rebuild();Notify("已回到你的鱼缸   ·   指针停留投喂   ·   托盘小鱼打开菜单",5);}
  if(log.locked||hidden){timer.Interval=500;return;}
  if(Screen.PrimaryScreen.WorkingArea!=area)Rebuild();
  timer.Interval=(idle>60000?110:quiet?70:IsWide?40:45);
  Point cur=Cursor.Position;cur.Offset(-Left,-Top);
  bool inside=ClientRectangle.Contains(cur)&&cur.Y>6&&!menu.Visible;
  if(!inside||Math.Abs(cur.X-anchor.X)+Math.Abs(cur.Y-anchor.Y)>10){anchor=cur;hoverTime=now;}
  if(pass&&hover&&inside&&now-hoverTime>.65&&now>nextFeed&&now-hoverTime<1.35){sea.Feed(cur.X,cur.Y);nextFeed=now+2;}
  sea.Update((float)Math.Min(.12,delta),inside?cur.X:-1,cur.Y);
  Graphics g=layer.canvas;g.Clear(Color.Transparent);sea.glass=glass&&!preview;sea.Draw(g);
  if(!shoot&&(toastTill>now||log.focus>0||preview)){
   string s=toastTill>now?toast:preview?"全图鉴试游  ·  "+(int)Math.Ceiling(until-now)+" s":log.Format()+(log.paused?"  已暂停":"");
   float fs=Math.Min(19,Math.Max(13,Width/110f));
   using(var f=new Font("Microsoft YaHei UI",fs,FontStyle.Bold,GraphicsUnit.Pixel)){
    float w=g.MeasureString(s,f).Width+26,x=(Width-w)/2,y=Math.Max(12,Height*.06f);
    using(var p=new Pen(TideDesk.Paint.C(0x031731,182),fs*2)){p.StartCap=p.EndCap=System.Drawing.Drawing2D.LineCap.Round;g.DrawLine(p,x+fs,y+fs,x+w-fs,y+fs);}
    TideDesk.Paint.Label(g,s,x+13,y+fs*.32f,fs,Color.White,true);
   }
  }
  if(!layer.Show(Handle,Location,(byte)(quiet&&!shoot?153:255))){timer.Stop();MessageBox.Show("系统未能绘制透明窗口，请重新打开鱼缸。");Close();}
 }
 void Row(string text,Action run){
  var item=menu.Items.Add(text);item.Enabled=run!=null;
  if(run!=null)item.Click+=(s,e)=>{run();if(!IsDisposed)Save();};
 }
 void ShowMenu(){
  if(menu.Visible){menu.Close();return;}
  while(menu.Items.Count>0){var old=menu.Items[0];menu.Items.RemoveAt(0);old.Dispose();}
  int current=Ocean.Level(log.total);
  Row("潮汐鱼缸   /   "+(log.paused?"已暂停":log.focus>0?log.Format():"累计 "+log.Format()),null);
  if(saveWarn)Row("进度暂时无法保存，请检查本机权限",null);
  if(current<6)Row("下一位   "+Ocean.Names[current+1]+"   ·   累计 "+Ocean.Goal(current+1),null);
  menu.Items.Add(new ToolStripSeparator());
  Row(hidden?"显示鱼缸":"暂时隐藏鱼缸",()=>{hidden=!hidden;if(hidden)Hide();else Show();});
  Row(shoot?"结束喂鱼拍摄，回到日常模式":"喂鱼拍摄   ·   宽景无提示",()=>{shoot=!shoot;preview=false;toastTill=0;hidden=false;Show();Rebuild();});
  var cast=new ToolStripMenuItem("选择出镜角色");
  var white=new ToolStripMenuItem("大白鲨"){Checked=shark};white.Click+=(s,e)=>{sea.shark=shark=!shark;Save();};
  var red=new ToolStripMenuItem("红腹食人鱼"){Checked=piranha};red.Click+=(s,e)=>{sea.piranha=piranha=!piranha;Save();};
  var yellow=new ToolStripMenuItem("奶龙"){Checked=buddy,Enabled=Guest.Ready};yellow.Click+=(s,e)=>{sea.buddy=buddy=!buddy;Save();};
  cast.DropDownItems.AddRange(new ToolStripItem[]{white,red,yellow});menu.Items.Add(cast);
  Row(preview?"结束试游，回到我的鱼缸":"深海巡游   ·   全图鉴试游 30 秒",()=>{shoot=false;preview=!preview;until=watch.Elapsed.TotalSeconds+30;toastTill=0;hidden=false;Show();Rebuild();});
  Row(IsWide?"切换到任务栏小景":"切换到宽景模式",()=>{wide=!IsWide;shoot=false;preview=false;toastTill=0;hidden=false;Show();Rebuild();});
  Row(glass?"恢复珊瑚水景":"全透明背景   ·   只留鱼群和气泡",()=>{glass=!glass;if(preview){preview=false;Rebuild();}});
  Row(quiet?"恢复鲜艳色彩":"调淡水景并降低帧率",()=>quiet=!quiet);
  Row(pass?"开启点击投喂   ·   右键菜单":"恢复鼠标穿透",()=>{
    pass=!pass;int ex=Native.GetWindowLong(Handle,-20);Native.SetWindowLong(Handle,-20,pass?ex|32:ex&~32);
    Notify(pass?"已开启鼠标穿透":"单击水面投喂   ·   右键恢复穿透");
  });
  if(pass)Row(hover?"关闭悬停投喂":"开启悬停投喂",()=>hover=!hover);
  menu.Items.Add(new ToolStripSeparator());
  Row(log.focus>0?"结束这次专注":"开始 25 分钟专注   ·   阅读也计时",()=>{log.focus=log.focus>0?0:1500;log.paused=false;});
  Row(log.paused?"继续累计时长":"暂停累计时长",()=>log.paused=!log.paused);
  var sub=new ToolStripMenuItem("成长图鉴    "+(current+1)+" / 7");
  for(int i=0;i<7;i++)sub.DropDownItems.Add((current>=i?"已解锁    ":"待解锁    ")+Ocean.Names[i]+"    "+(i==0?"初始":Ocean.Goal(i)));
  menu.Items.Add(sub);
  Row("退出潮汐鱼缸",()=>Close());
  int w=menu.GetPreferredSize(Size.Empty).Width,h=menu.GetPreferredSize(Size.Empty).Height;Point p=Cursor.Position;Rectangle desk=Screen.FromPoint(p).WorkingArea;menu.Show(new Point(Math.Max(desk.Left,Math.Min(p.X,desk.Right-w)),Math.Max(desk.Top,Math.Min(p.Y,desk.Bottom-h))));
 }
 protected override void WndProc(ref Message m){
  if(m.Msg==0x312&&init){ShowMenu();return;}base.WndProc(ref m);
 }
 protected override void OnFormClosed(FormClosedEventArgs e){
  timer.Stop();timer.Dispose();if(init)Save();
  Microsoft.Win32.SystemEvents.SessionSwitch-=Session;
  if(altMenu)Native.UnregisterHotKey(Handle,1);
  tray.Visible=false;tray.Dispose();menu.Dispose();appIcon.Dispose();
  if(layer!=null)layer.Dispose();if(sea!=null)sea.backdrop.Dispose();base.OnFormClosed(e);
 }
 [STAThread]public static void Main(string[] args){
  Native.SetProcessDPIAware();Application.EnableVisualStyles();
  bool unique;using(var guard=new Mutex(true,@"Local\TideDesk_Aquarium_1",out unique)){
   if(!unique){MessageBox.Show("鱼缸已经在运行。点击任务栏托盘中的小鱼，或按 Ctrl + Alt + Q 打开菜单。","潮汐鱼缸");return;}
   Application.Run(new Tank());
  }
 }
}
}





