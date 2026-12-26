using System;
using System.Reflection;
using System.Runtime.Versioning;
using System.Windows;

[assembly: AssemblyTitle("LXGlyphDeck")]
[assembly: AssemblyProduct("LXGlyphDeck")]
[assembly: AssemblyVersion("0.2.0.0")]
[assembly: AssemblyFileVersion("0.2.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.8")]
namespace LXGlyphDeck {
    internal static class Program {
        [STAThread]
        static void Main() {
            try {
                var app = new Application();
                app.DispatcherUnhandledException += delegate(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) {
                    MessageBox.Show(CopyText.Get(72) + e.Exception.Message, CopyText.Get(48));
                    e.Handled = true;
                    app.Shutdown(1);
                };
                app.Run(new Studio().Window);
            } catch (Exception ex) { MessageBox.Show(ex.GetBaseException().Message, CopyText.Get(73)); }
        }
    }
}
