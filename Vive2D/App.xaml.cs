using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace Vive2D;
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // グローバル例外ハンドラ
        AppDomain.CurrentDomain.UnhandledException += (_, ex) => Log("Unhandled", ex.ExceptionObject as Exception);
        DispatcherUnhandledException += (_, ex) => { Log("Dispatcher", ex.Exception); ex.Handled = true; ShowErr(ex.Exception); };
        TaskScheduler.UnobservedTaskException += (_, ex) => Log("Task", ex.Exception);

        try
        {
            var win = new Views.MainWindow();
            win.Show();
        }
        catch (Exception ex)
        {
            Log("Startup", ex);
            ShowErr(ex);
            Shutdown();
        }
    }

    static void Log(string tag, Exception? ex)
    {
        try
        {
            File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "error.log"),
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {tag}: {ex}\r\n");
        }
        catch { /* ignore */ }
    }

    static void ShowErr(Exception ex) =>
        MessageBox.Show(ex.ToString(), "Vive2D 起動エラー");
}
