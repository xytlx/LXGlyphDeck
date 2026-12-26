using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Windows.Automation;
using System.Runtime.InteropServices;
using System.Text;

class Gui {
    [DllImport("user32.dll")] static extern IntPtr GetLastActivePopup(IntPtr w);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr w);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr w,StringBuilder s,int n);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr w,uint id,IntPtr param,IntPtr other);
    static IntPtr win;
    static Process app;
    static string dir;
    static void Log(string message) {
        File.AppendAllText(Path.Combine(dir,"gui.log"),message+"\n");
    }
    static AutomationElement Find(AutomationElement start,string id) {
        return start.FindFirst(TreeScope.Descendants,new PropertyCondition(AutomationElement.AutomationIdProperty,id));
    }
    static AutomationElement Get(string id) {return Find(AutomationElement.FromHandle(win),id);}
    static void Wait(Func<bool> ok,int ms,string label) {
        var timer=Stopwatch.StartNew();
        do {
            if(ok()) {Log("PASS "+label);return;}
            Thread.Sleep(260);
        }while(timer.ElapsedMilliseconds<ms);
        throw new Exception(label);
    }
    static void Click(string id) {
        var el=Get(id);
        if(el==null || !el.Current.IsEnabled)throw new Exception("Cannot click "+id);
        ((InvokePattern)el.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
        Thread.Sleep(450);
    }
    static IntPtr Dialog() {
        IntPtr h=win;
        Wait(delegate { h=GetLastActivePopup(win);return h!=win && h!=IntPtr.Zero && IsWindowVisible(h); },12000,"dialog");
        var title=new StringBuilder(255);
        GetWindowText(h,title,255);
        Log(title.ToString());
        Thread.Sleep(350);
        return h;
    }
    static void Answer(IntPtr h,int id) {
        PostMessage(h,0x111,new IntPtr(id),IntPtr.Zero);
        Thread.Sleep(650);
    }
    static void Choose(string source) {
        Click("Apply");
        var dialog=Dialog();
        var top=AutomationElement.FromHandle(dialog);
        var combobox=Find(top,"FileNameControlHost");
        var input=Find(combobox??top,"1148")??Find(combobox??top,"1001");
        if(input==null)throw new Exception("No path input");
        ((ValuePattern)input.GetCurrentPattern(ValuePattern.Pattern)).SetValue(source);
        Thread.Sleep(300);
        Answer(dialog,1);
        var confirm=Dialog();
        if(confirm==dialog)throw new Exception("same picker");
        Answer(confirm,1);
    }
    static string Status(){return Get("State").Current.Name+" "+Get("Detail").Current.Name;}
    static void Main(string[] args) {
        dir=Path.GetDirectoryName(args[0]);
        if(!dir.Contains(@"\.qa\") || File.Exists(Path.Combine(dir,"gui.log")))return;
        try {
            app=Process.Start(new ProcessStartInfo(args[0]) {UseShellExecute=false, WorkingDirectory=dir});
            Wait(delegate {app.Refresh();win=app.MainWindowHandle;return win!=IntPtr.Zero;},16000,"main");
            Log(Status());
            if(!Status().Contains("Optional trial"))throw new Exception("Expected English start");
            Click("Chinese");
            if(!Status().Contains("试用"))throw new Exception("Expected Simplified Chinese");
            Click("English");
            Click("Chinese");
            Click("HelpButton");
            Click("Back");
            Click("Apply");
            Answer(Dialog(),2);
            if(Directory.Exists(Path.Combine(dir,"CF-Trial")))throw new Exception("cancel");
            Log("PASS cancel");
            string bad=Path.Combine(dir,"bad.zip");
            File.WriteAllText(bad,"sample");
            Choose(bad);
            Wait(()=>Status().Contains("停止"),10000,"bad zip");
            Log(Status());
            var fonts=Get("Typeface");
            var popup=(ExpandCollapsePattern)fonts.GetCurrentPattern(ExpandCollapsePattern.Pattern);
            popup.Expand();
            Thread.Sleep(700);
            var consolas=fonts.FindFirst(TreeScope.Descendants,new PropertyCondition(AutomationElement.NameProperty,"Consolas"));
            if(consolas==null)throw new Exception("Consolas not visible");
            ((SelectionItemPattern)consolas.GetCurrentPattern(SelectionItemPattern.Pattern)).Select();
            popup.Collapse();
            Wait(()=>Get("Typeface").Current.Name.Length>0,3000,"select font");
            Click("Reset");
            var slider=(RangeValuePattern)Get("SizeDial").GetCurrentPattern(RangeValuePattern.Pattern);
            slider.SetValue(15);
            if(args[1]=="--preview-only") {
                Click("DefaultView");
                Click("CustomView");
                Click("English");
                if(Directory.Exists(Path.Combine(dir,"CF-Trial")))throw new Exception("Unexpected trial");
                if(!app.CloseMainWindow() || !app.WaitForExit(8000))throw new Exception("preview exit");
                Log("PASS GUI");
                return;
            }
            Choose(args[1]);
            Wait(()=>Status().Contains("15 px") && Get("Launch").Current.IsEnabled,125000,"create");
            Log(Status());
            Click("Launch");
            Wait(()=>Status().Contains("已请求"),65000,"launch");
            string code=Path.Combine(dir,@"CF-Trial\Code\Code.exe");
            Process target=null;
            Wait(delegate{
                foreach(var p in Process.GetProcessesByName("Code")) {
                    try { if(p.MainWindowHandle!=IntPtr.Zero && string.Equals(p.MainModule.FileName,code,StringComparison.OrdinalIgnoreCase)) {
                        target=p;return true;
                    }} catch(System.ComponentModel.Win32Exception){} catch(InvalidOperationException){}
                }return false;
            },50000,"real isolated Code window");
            Click("Undo");
            Answer(Dialog(),1);
            Wait(()=>Status().Contains("请保存并关闭"),13000,"stop while running");
            if(target.HasExited)throw new Exception("unexpected exit");
            target.CloseMainWindow();
            if(!target.WaitForExit(24000))throw new Exception("Code exit");
            Thread.Sleep(2500);
            Click("Undo");
            Answer(Dialog(),1);
            Wait(()=>Status().Contains("已恢复") && !Get("Undo").Current.IsEnabled,65000,"restore");
            app.CloseMainWindow();
            if(!app.WaitForExit(8000))throw new Exception("app exit");
            Log("PASS GUI");
        } catch(Exception e) {
            Log("FAIL "+e);
            try {Log(Status());}catch{}
            Environment.ExitCode=1;
        } finally {
            if(app!=null && !app.HasExited)app.Kill();
        }
    }
}
