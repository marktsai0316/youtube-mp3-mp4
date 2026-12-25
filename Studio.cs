using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Text;
class Studio:Form {
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 TextBox url=new TextBox(),folder=new TextBox(),log=new TextBox();
 ComboBox format=new ComboBox();
 Button go=new Button(),browse=new Button();
 ProgressBar bar=new ProgressBar();
 bool busy;
 T Add<T>(T c,string s,int x,int y,int w,int h) where T:Control{
 c.Text=s;c.SetBounds(x,y,w,h);Controls.Add(c);return c;}
 Studio(){
 Text="YouTube 轉檔工具";ClientSize=new Size(640,480);StartPosition=FormStartPosition.CenterScreen;
 FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;BackColor=Color.White;
 Font=new Font("Microsoft JhengHei UI",11);ForeColor=Color.FromArgb(28,44,65);
 Add(new Label(),"YouTube 下載與轉檔",24,20,580,42).Font=new Font(Font.FontFamily,19,FontStyle.Bold);
 Add(new Label(),"限下載自有或已獲授權的單支影片",26,66,580,25);
 Add(new Label(),"影片網址",26,106,110,28);Add(url,"",136,103,476,30);
 Add(new Label(),"輸出格式",26,153,110,28);Add(format,"",136,150,476,32);
 format.DropDownStyle=ComboBoxStyle.DropDownList;
 format.Items.AddRange(new string[]{"MP4　影片 + 聲音（最高 1080p）","MP3　音訊（192 kbps）","MP3　音訊（320 kbps）"});format.SelectedIndex=0;
 Add(new Label(),"儲存位置",26,201,110,28);
 Add(folder,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads"),136,198,389,30).ReadOnly=true;
 Add(browse,"瀏覽",533,196,80,32).Click+=delegate{using(var d=new FolderBrowserDialog()){d.SelectedPath=folder.Text;if(d.ShowDialog()==DialogResult.OK)folder.Text=d.SelectedPath;}};
 Add(go,"開始下載",26,248,409,44).Click+=Run;go.BackColor=Color.Teal;go.ForeColor=Color.White;go.FlatStyle=FlatStyle.Flat;
 Add(new Button(),"開啟資料夾",445,248,168,44).Click+=delegate{if(Directory.Exists(folder.Text))Process.Start("explorer.exe",Quote(folder.Text));else MessageBox.Show("請先選擇現有資料夾");};
 Add(bar,"",26,308,587,6);
 log.Multiline=true;log.ScrollBars=ScrollBars.Vertical;log.ReadOnly=true;Add(log,"等待貼上網址…",26,329,587,126);
 FormClosing+=(s,e)=>{if(busy){e.Cancel=true;MessageBox.Show("請等候下載或轉檔完成。");}};
 }
 static string Quote(string s){return "\""+s+"\"";}
 public static string Video(string s){
 var m=System.Text.RegularExpressions.Regex.Match(s.Trim(),@"(?i)^https?://(?:(?:www\.|m\.|music\.)?youtube\.com/(?:watch\?(?:[^#\s]*&)?v=|shorts/|live/|embed/)|youtu\.be/)([a-z0-9_-]{11})(?:[?&#/].*)?$");
 return m.Success?"https://www.youtube.com/watch?v="+m.Groups[1].Value:null;}
 public static string Args(int i,string dir,string link){
 return "--ignore-config --no-playlist --no-overwrites --windows-filenames --trim-filenames 150 --newline --encoding utf-8 --socket-timeout 20 --js-runtimes "+Quote("deno:"+Path.Combine(root,"deno.exe"))+" --ffmpeg-location "+Quote(Path.Combine(root,"ffmpeg.exe"))+" -o "+Quote(Path.Combine(dir,"%(title)s [%(id)s].%(ext)s"))+
 (i==0?" -f \"bv[height<=1080][ext=mp4]+ba[ext=m4a]/b[height<=?1080][ext=mp4]/bv[height<=1080]+ba/b[height<=?1080]\" --merge-output-format mp4 --recode-video mp4":" -f ba/b -x --audio-format mp3 --audio-quality "+(i==1?"192K":"320K"))+" -- "+Quote(link);}
 async void Run(object sender,EventArgs e){
 string link=Video(url.Text);if(link==null){MessageBox.Show("請貼上有效的 YouTube 影片網址。");return;}
 busy=true;go.Enabled=browse.Enabled=format.Enabled=url.Enabled=false;bar.Style=ProgressBarStyle.Marquee;go.Text="處理中…";log.Clear();
 try{
 Directory.CreateDirectory(folder.Text);
 var info=new ProcessStartInfo(Path.Combine(root,"yt-dlp.exe"),Args(format.SelectedIndex,folder.Text,link)){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8};
 using(var p=new Process{StartInfo=info}){
 DataReceivedEventHandler show=(o,a)=>{if(a.Data!=null)BeginInvoke(new Action(()=>log.AppendText(a.Data+Environment.NewLine)));};
 p.OutputDataReceived+=show;p.ErrorDataReceived+=show;p.Start();p.BeginOutputReadLine();p.BeginErrorReadLine();
 await Task.Run(()=>p.WaitForExit());
 log.AppendText(p.ExitCode==0?"處理完成，請開啟資料夾查看。":"處理失敗，請查看上方錯誤訊息。");}}
 catch(Exception ex){log.AppendText(ex.Message);}
 finally{busy=false;go.Enabled=browse.Enabled=format.Enabled=url.Enabled=true;go.Text="開始下載";bar.Style=ProgressBarStyle.Blocks;}
 }
 [STAThread] static void Main(){Application.EnableVisualStyles();Application.Run(new Studio());}
}

