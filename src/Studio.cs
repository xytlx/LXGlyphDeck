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

namespace LXGlyphDeck {
    public sealed class Studio {
        public Window Window {get;private set;}
        readonly Trial trial;
        readonly ComboBox families;
        readonly Slider dial;
        readonly string initial;
        bool originalView;
        bool busy;
        bool remembered = true;

        void ShowLanguage(bool redraw) {
            foreach(string key in new[]{"English","Chinese"}) {
                bool active=CopyText.Chinese==(key=="Chinese");
                Btn(key).Background=active?Brushes.White:Brushes.Transparent;
                Btn(key).Foreground=active?Accent:(Brush)Window.FindResource("Dim");
                Btn(key).FontWeight=active?FontWeights.Bold:FontWeights.Normal;
                Btn(key).ToolTip=remembered ? CopyText.Get(key=="English"?92:93) : CopyText.Get(94);
            }
            Text("Location").Text=CopyText.Get(34)+trial.Home;
            if(redraw) {
                bool keep=originalView;
                Refresh(false);
                Preview(keep);
            }
        }
        void SetLanguage(bool chinese) {
            if (busy)return;
            remembered=CopyText.Select(Window,chinese);
            ShowLanguage(true);
        }
        void ShowSample() {
            string value=Part<TextBox>("TryText").Text;
            Text("Specimen").Text=String.IsNullOrWhiteSpace(value)?CopyText.Get(6):value;
            Text("Specimen").FontSize=value.Length>6?30:46;
        }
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
            CopyText.Paint(Window);
            var area=SystemParameters.WorkArea;
            Window.Height=Math.Min(Window.Height,area.Height);
            Window.Width=Math.Min(Window.Width,area.Width);
            trial.Progress=message=>Window.Dispatcher.InvokeAsync(()=>Text("Detail").Text=message);
            Text("Location").Text=CopyText.Get(34)+trial.Home;
            families=Part<ComboBox>("Typeface");
            dial=Part<Slider>("SizeDial");
            var zh=XmlLanguage.GetLanguage("zh-cn");
            var names=Fonts.SystemFontFamilies.Select(f=>f.FamilyNames.ContainsKey(zh)?f.FamilyNames[zh]:f.Source)
                .Where(StyleChoice.Allowed).Distinct().OrderBy(n=>n).ToList();
            var priority=new[]{"微软雅黑","Microsoft YaHei UI","等线","宋体","黑体","楷体","Segoe UI","Consolas","Arial"};
            var sorted=priority.Where(names.Contains).Concat(names.Except(priority)).ToArray();
            initial=sorted.Contains("Segoe UI") ? "Segoe UI" : sorted.First();
            families.ItemsSource=sorted;
            Btn("English").Click+=delegate {SetLanguage(false);};
            Btn("Chinese").Click+=delegate {SetLanguage(true);};
            Part<TextBox>("TryText").TextChanged+=delegate {ShowSample();};
            ShowLanguage(false);
            families.SelectionChanged+=delegate {Preview(false);};
            dial.ValueChanged+=delegate {Preview(false);};
            Btn("Reset").Click+=delegate {Part<TextBox>("TryText").Clear(); Choose(initial,14);};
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
                if(busy) {e.Cancel=true; Text("State").Text=CopyText.Get(40);}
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
            originalView=original;
            ShowSample();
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
            Text("PreviewHint").Text=original?CopyText.Get(41):
                Size>=16?CopyText.Get(42):
                CopyText.Get(18);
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
            if(!Confirm(CopyText.Get(43),CopyText.Get(44)+Trial.Download)) return;
            try {Process.Start(new ProcessStartInfo(Trial.Download){UseShellExecute=true});}
            catch(Exception) {MessageBox.Show(Window,CopyText.Get(45)+Trial.Download,CopyText.Get(46));}
        }
        void Status(string title,string note,bool error=false) {
            Text("State").Foreground=error?Brushes.Maroon:Accent;
            Text("State").Text=title;
            Text("Detail").Text=note;
        }
        void Failure(Exception e) {
            string note=e is InvalidDataException ? e.Message :
                CopyText.Get(47)+e.Message;
            Status(CopyText.Get(48),note,true);
        }
        void Refresh(bool load) {
            bool exists=trial.Exists;
            ready=false;
            Btn("Launch").Visibility=Btn("Undo").Visibility=exists?Visibility.Visible:Visibility.Collapsed;
            Btn("Apply").Content=exists?CopyText.Get(49):CopyText.Get(22);
            Btn("Apply").Style=exists?(Style)Window.FindResource(typeof(Button)):(Style)Window.FindResource("Primary");
            Btn("Apply").IsEnabled=!exists;
            Btn("Launch").IsEnabled=Btn("Undo").IsEnabled=false;
            if(!exists) {
                Status(CopyText.Get(50),CopyText.Get(51));
                return;
            }
            try {
                var style=trial.Read();
                Btn("Undo").IsEnabled=style!=null;
                Btn("Apply").IsEnabled=Btn("Launch").IsEnabled=ready=true;
                if(style==null) {
                    Status(CopyText.Get(52),CopyText.Get(53));
                    Preview(true);
                } else {
                    if(load && families.Items.Contains(style.Family)) Choose(style.Family,style.Pixels);
                    Status(CopyText.Get(54)+style.Family+"  "+style.Pixels+" px",
                        families.Items.Contains(style.Family)?CopyText.Get(55):CopyText.Get(56));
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
            Status(CopyText.Get(57),CopyText.Get(58));
            try {
                await Task.Run(operation);
                Refresh(false);
                if(launching) Status(CopyText.Get(59),CopyText.Get(60));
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
                    Title=CopyText.Get(61),
                    Filter=CopyText.Get(62),
                    CheckFileExists=true,Multiselect=false,RestoreDirectory=true, DereferenceLinks=false
                };
                if(picker.ShowDialog(Window)!=true)return;
                string source=picker.FileName;
                if(!Confirm(CopyText.Get(50),CopyText.Get(63)+choice+CopyText.Get(64)+source+CopyText.Get(65)+trial.Home+
                    CopyText.Get(66)))return;
                await Run(()=>trial.Create(source,family,pixels));
            } else {
                if(!Confirm(CopyText.Get(67),CopyText.Get(68)+trial.Home+"\n\n"+choice+CopyText.Get(69)))return;
                await Run(()=>trial.Apply(family,pixels));
            }
        }
        async void Undo(object sender,RoutedEventArgs e) {
            if(Confirm(CopyText.Get(70),CopyText.Get(71)+trial.Home))
                await Run(trial.Restore);
        }
        async void Launch(object sender,RoutedEventArgs e) {
            await Run(()=>{using(var process=Process.Start(trial.LaunchInfo())){}},true);
        }
    }
}
