using System;
using System.Reflection;
using System.Runtime.Versioning;
using System.Windows;

[assembly: AssemblyTitle("XytlxGlyphDeck")]
[assembly: AssemblyProduct("XytlxGlyphDeck")]
[assembly: AssemblyVersion("0.1.1.0")]
[assembly: AssemblyFileVersion("0.1.1.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.8")]
namespace XytlxGlyphDeck {
    internal static class Program {
        [STAThread]
        static void Main() {
            try {
                var app = new Application();
                app.DispatcherUnhandledException += delegate(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) {
                    MessageBox.Show("请重新打开 XytlxGlyphDeck。\n" + e.Exception.Message, "操作已停止");
                    e.Handled = true;
                    app.Shutdown(1);
                };
                app.Run(new Studio().Window);
            } catch (Exception ex) { MessageBox.Show(ex.GetBaseException().Message, "XytlxGlyphDeck 无法打开"); }
        }
    }
}
