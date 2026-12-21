using System;
using System.Reflection;
using System.Runtime.Versioning;
using System.Windows;

[assembly: AssemblyTitle("CodeFont")]
[assembly: AssemblyProduct("CodeFont")]
[assembly: AssemblyVersion("0.1.0.0")]
[assembly: AssemblyFileVersion("0.1.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.8")]
namespace CodeFont {
    internal static class Program {
        [STAThread]
        static void Main() {
            try {
                var app = new Application();
                app.DispatcherUnhandledException += delegate(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) {
                    MessageBox.Show("请重新打开 CodeFont。\n" + e.Exception.Message, "操作已停止");
                    e.Handled = true;
                    app.Shutdown(1);
                };
                app.Run(new Studio().Window);
            } catch (Exception ex) { MessageBox.Show(ex.GetBaseException().Message, "CodeFont 无法打开"); }
        }
    }
}
