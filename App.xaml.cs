using System;
using System.IO;
using System.Security.Principal;
using System.Threading;
using System.Windows;

namespace XinTiao
{
    public partial class App : Application
    {
        private Mutex _instance;
        private bool _ownsInstance;
        private EventWaitHandle _reveal;
        private RegisteredWaitHandle _listener;

        protected override void OnStartup(StartupEventArgs e)
        {
            // Acquire before constructing MainWindow, whose fields already open the saves.
            // Keep the name independent of the EXE path and version, including tray launches.
            string name;
            using (var user = WindowsIdentity.GetCurrent())
                name = @"Local\XinTiao." + user.User.Value;

            // An early second launch can signal before the first window finishes loading.
            _reveal = new EventWaitHandle(false, EventResetMode.AutoReset, name + ".Reveal");
            _instance = new Mutex(false, name);
            try { _ownsInstance = _instance.WaitOne(0); }
            catch (AbandonedMutexException) { _ownsInstance = true; }
            if (!_ownsInstance)
            {
                _reveal.Set();
                Shutdown();
                return;
            }

            base.OnStartup(e);
            string directory;
            try
            {
                // Never redirect personal data to the executable or working directory.
                string profile = Environment.GetEnvironmentVariable("USERPROFILE");
                if (string.IsNullOrWhiteSpace(profile) || !Path.IsPathRooted(profile) ||
                    Path.GetPathRoot(profile).Length < 3)
                    throw new IOException("Missing user profile.");
                directory = Directory.CreateDirectory(Path.Combine(profile, ".XinTiao")).FullName;
            }
            catch (Exception error)
            {
                if (!(error is IOException || error is UnauthorizedAccessException ||
                      error is ArgumentException || error is NotSupportedException)) throw;
                MessageBox.Show("无法打开用户目录下的 .XinTiao 文件夹，请检查目录和访问权限。", "XinTiao",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                Shutdown(1);
                return;
            }
            var pet = new MainWindow(directory);
            MainWindow = pet;
            pet.Show();
            _listener = ThreadPool.RegisterWaitForSingleObject(_reveal, delegate
            {
                if (!Dispatcher.HasShutdownStarted)
                    Dispatcher.BeginInvoke(new Action(pet.RevealExisting));
            }, null, Timeout.Infinite, false);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (_listener != null) _listener.Unregister(null);
            if (_reveal != null) _reveal.Dispose();
            if (_ownsInstance) _instance.ReleaseMutex();
            if (_instance != null) _instance.Dispose();
            base.OnExit(e);
        }
    }
}
