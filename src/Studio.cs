using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Markup;
using Microsoft.Win32;

namespace XytlxGlyphDeck {
    public sealed class Studio {
        public Window Window {get;private set;}
        readonly Trial trial;
        readonly ComboBox families;
        readonly Slider dial;
        readonly string initial;
        bool busy;
        bool ready;
        T Part<T>(string name) where T:FrameworkElement {return (T)Window.FindName(name);}
        Button Btn(string name) {return Part<Button>(name);}
        TextBlock Text(string name) {return Part<TextBlock>(name);}
        Brush Accent {get {return (Brush)Window.FindResource("Accent");}}
        string FontName {get {return families.SelectedItem as string;}}
        int Size {get {return (int)dial.Value;}}

        public Studio() {
            var asm=typeof(Studio).Assembly;
            trial=new Trial(Path.GetDirectoryName(asm.Location));
            using(var stream=asm.GetManifestResourceStream("Studio.xaml"))
                Window=(Window)XamlReader.Load(stream);
            var area=SystemParameters.WorkArea;
            Window.Height=Math.Min(Window.Height,area.Height);
            Window.Width=Math.Min(Window.Width,area.Width);
            trial.Progress=message=>Window.Dispatcher.InvokeAsync(()=>Text("Detail").Text=message);
            Text("Location").Text="试用目录  "+trial.Home;
            families=Part<ComboBox>("Typeface");
            dial=Part<Slider>("SizeDial");
            var zh=XmlLanguage.GetLanguage("zh-cn");
            var names=Fonts.SystemFontFamilies.Select(f=>f.FamilyNames.ContainsKey(zh)?f.FamilyNames[zh]:f.Source)
                .Where(StyleChoice.Allowed).Distinct().OrderBy(n=>n).ToList();
            var priority=new[]{"微软雅黑","Microsoft YaHei UI","等线","宋体","黑体","楷体","Segoe UI","Consolas","Arial"};
            var sorted=priority.Where(names.Contains).Concat(names.Except(priority)).ToArray();
            initial=sorted.First();
            families.ItemsSource=sorted;
            families.SelectionChanged+=delegate {Preview(false);};
            dial.ValueChanged+=delegate {Preview(false);};
            Btn("Reset").Click+=delegate {Choose(initial,14);};
            Btn("CustomView").Click+=delegate {Preview(false);};
            Btn("DefaultView").Click+=delegate {Preview(true);};
            Btn("HelpButton").Click+=delegate {Guide(true);};
            Btn("Back").Click+=delegate {Guide(false);};
            Btn("GetZip").Click+=Download;
            Btn("HelpZip").Click+=Download;
            Btn("Undo").Click+=Undo;
            Btn("Apply").Click+=Apply;
            Btn("Launch").Click+=Launch;
            Window.PreviewKeyDown+=delegate(object sender,KeyEventArgs e) {
                if(e.Key==Key.Escape && Part<Border>("HelpLayer").Visibility==Visibility.Visible) Guide(false);
            };
            Window.Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs e) {
                if(busy) {e.Cancel=true; Text("State").Text="请等当前操作完成后再关闭";}
            };
            Choose(initial,14);
            Refresh(true);
        }

        void Choose(string name,int pixels) {
            families.SelectedItem=name;
            dial.Value=pixels;
            Preview(false);
        }
        void Preview(bool original) {
            if(FontName==null)return;
            var font=new FontFamily(original?"Segoe UI":FontName);
            Text("Specimen").FontFamily=new FontFamily(FontName);
            Text("SizeLabel").Text=Size+" px";
            foreach(string id in new[]{"MenuSample","SideSample","TabSample","StatusSample"}) {
                var sample=Part<FrameworkElement>(id);
                sample.SetValue(TextBlock.FontFamilyProperty,font);
                sample.SetValue(TextBlock.FontSizeProperty,original?(id=="StatusSample"?12.0:13.0):(double)Size);
            }
            foreach(string key in new[]{"DefaultView","CustomView"}) {
                bool active=original==(key=="DefaultView");
                Btn(key).Background=active?Accent:Brushes.Transparent;
                Btn(key).Foreground=active?Brushes.White:(Brush)Window.FindResource("Dim");
            }
            Text("PreviewHint").Text=original?"原样模拟 · 预览对比不会更改下方将应用的选择。":
                Size>=16?"大字可能截断 · 代码、终端和系统原生菜单保持原样。":
                "模拟预览 · 代码、终端和系统原生菜单保持原样。";
        }
        void Guide(bool open) {
            Part<Grid>("Dashboard").Visibility=open?Visibility.Collapsed:Visibility.Visible;
            Part<Border>("HelpLayer").Visibility=open?Visibility.Visible:Visibility.Collapsed;
            Btn(open?"Back":"HelpButton").Focus();
        }
        bool Confirm(string title,string text) {
            return MessageBox.Show(Window,text,title,MessageBoxButton.OKCancel,MessageBoxImage.Information,
                MessageBoxResult.Cancel)==MessageBoxResult.OK;
        }
        void Download(object sender,RoutedEventArgs e) {
            if(!Confirm("从微软下载 VS Code","将在浏览器下载 1.151.1 Windows x64 ZIP（约 364 MB）。\n请保留 ZIP，稍后回到 XytlxGlyphDeck 中选择。不会自动运行。\n\n"+Trial.Download)) return;
            try {Process.Start(new ProcessStartInfo(Trial.Download){UseShellExecute=true});}
            catch(Exception) {MessageBox.Show(Window,"请在浏览器中打开\n"+Trial.Download,"无法打开浏览器");}
        }
        void Status(string title,string note,bool error=false) {
            Text("State").Foreground=error?Brushes.Maroon:Accent;
            Text("State").Text=title;
            Text("Detail").Text=note;
        }
        void Failure(Exception e) {
            string note=e is InvalidDataException ? e.Message :
                "请检查空间和写入权限，把助手放在路径较短的本地文件夹重试。"+e.Message;
            Status("操作已停止",note,true);
        }
        void Refresh(bool load) {
            bool exists=trial.Exists;
            ready=false;
            Btn("Launch").Visibility=Btn("Undo").Visibility=exists?Visibility.Visible:Visibility.Collapsed;
            Btn("Apply").Content=exists?"应用字体":"选择 ZIP 或 Code.exe";
            Btn("Apply").Style=exists?(Style)Window.FindResource(typeof(Button)):(Style)Window.FindResource("Primary");
            Btn("Apply").IsEnabled=!exists;
            Btn("Launch").IsEnabled=Btn("Undo").IsEnabled=false;
            if(!exists) {
                Status("创建独立试用副本","仅支持 VS Code 1.151.1 · Windows x64 全新解压版。不会改动日常安装。");
                return;
            }
            try {
                var style=trial.Read();
                Btn("Undo").IsEnabled=style!=null;
                Btn("Apply").IsEnabled=Btn("Launch").IsEnabled=ready=true;
                if(style==null) {
                    Status("副本已恢复原样","可直接启动，也可重新选择字体。副本的个人设置已保留。");
                    Preview(true);
                } else {
                    if(load && families.Items.Contains(style.Family)) Choose(style.Family,style.Pixels);
                    Status("试用副本  ·  "+style.Family+"  "+style.Pixels+" px",
                        families.Items.Contains(style.Family)?"仅副本生效。可能显示安装损坏提示，恢复原样后重启即可。":"该字体已不在可选列表，请重新选择或恢复原样。");
                }
            } catch(Exception ex) { Failure(ex); }
        }

        async Task Run(Action operation,bool launching=false) {
            if(busy)return;
            busy=true;
            var bar=Part<ProgressBar>("BusyBar");
            Part<Grid>("Dashboard").IsEnabled=false;
            bar.IsIndeterminate=true;
            bar.Visibility=Visibility.Visible;
            Status("请稍候","正在检查试用环境…");
            try {
                await Task.Run(operation);
                Refresh(false);
                if(launching) Status("已请求启动试用副本","请在独立窗口查看效果。保存并关闭副本后，可调整或恢复。");
            } catch(Exception ex) {
                Refresh(false);
                Failure(ex.GetBaseException());
            } finally {
                busy=false;
                bar.IsIndeterminate=false;
                bar.Visibility=Visibility.Collapsed;
                Part<Grid>("Dashboard").IsEnabled=true;
            }
        }
        async void Apply(object sender,RoutedEventArgs e) {
            string family=FontName;
            int pixels=Size;
            string choice=family+"   "+pixels+" px";
            if(!ready) {
                var picker=new OpenFileDialog{
                    Title="选择微软 1.151.1 的 ZIP 或全新解压的 Code.exe",
                    Filter="VS Code 解压版 (*.zip, Code.exe)|*.zip;Code.exe|ZIP 文件|*.zip|解压目录中的 Code.exe|Code.exe",
                    CheckFileExists=true,Multiselect=false,RestoreDirectory=true, DereferenceLinks=false
                };
                if(picker.ShowDialog(Window)!=true)return;
                string source=picker.FileName;
                if(!Confirm("创建独立试用副本","仅在您有权复制和修改该软件时继续。请勿分发修改后的副本。不确定时请取消，仅使用预览。\n\n"+choice+"\n\n来源  "+source+"\n新建  "+trial.Home+
                    "\n\n约需 1.5 GB 可用空间。只修改副本的工作台样式。此方式未经官方支持，会触发安装损坏或 Unsupported 提示。更新可能覆盖样式。\n\n可关闭副本后点「恢复原样」。是否继续？"))return;
                await Run(()=>trial.Create(source,family,pixels));
            } else {
                if(!Confirm("更换副本字体","仅在您有权复制和修改该软件时继续。请勿分发修改后的副本。不确定时请取消，仅使用预览。\n\n仅应用到 "+trial.Home+"\n\n"+choice+"\n\n非官方样式可能触发安装损坏提示。请先关闭试用副本。"))return;
                await Run(()=>trial.Apply(family,pixels));
            }
        }
        async void Undo(object sender,RoutedEventArgs e) {
            if(Confirm("恢复副本原样","将恢复微软原始样式，保留副本的设置和文件。请先关闭试用副本。\n\n"+trial.Home))
                await Run(trial.Restore);
        }
        async void Launch(object sender,RoutedEventArgs e) {
            await Run(()=>{using(var process=Process.Start(trial.LaunchInfo())){}},true);
        }
    }
}
