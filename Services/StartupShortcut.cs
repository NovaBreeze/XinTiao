using System;
using System.IO;
using System.Runtime.InteropServices;

namespace XinTiao
{
    // The shortcut itself is the setting. Never recreate it on application launch.
    internal sealed class StartupShortcut
    {
        private readonly string _folder;
        private readonly string _executable = typeof(StartupShortcut).Assembly.Location;
        private string ShortcutPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_folder))
                    throw new IOException("找不到当前用户的启动文件夹。");
                return Path.Combine(_folder, "XinTiao.lnk");
            }
        }

        internal StartupShortcut(string folder)
        {
            _folder = folder;
        }

        internal bool Enabled
        {
            get
            {
                if (!File.Exists(ShortcutPath)) return false;
                // Never claim a shortcut for another copy, or one with custom arguments.
                WithShortcut(link =>
                {
                    if (!string.Equals((string)link.TargetPath, _executable, StringComparison.OrdinalIgnoreCase)
                        || !string.IsNullOrEmpty((string)link.Arguments))
                        throw new IOException("启动文件夹中已有其他同名快捷方式，请先检查 XinTiao.lnk。");
                });
                return true;
            }
            set
            {
                // Recheck ownership at click time, as the folder can change while the menu is open.
                if (value == Enabled) return;
                if (!value)
                {
                    File.Delete(ShortcutPath);
                    return;
                }
                Directory.CreateDirectory(_folder);
                WithShortcut(link =>
                {
                    link.TargetPath = _executable;
                    link.WorkingDirectory = Path.GetDirectoryName(_executable);
                    link.Description = "XinTiao · 人物桌宠";
                    link.Save();
                });
                if (!File.Exists(ShortcutPath)) throw new IOException("未能保存启动快捷方式。");
            }
        }

        private void WithShortcut(Action<dynamic> action)
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) throw new IOException("Windows 快捷方式组件不可用。");
            dynamic shell = Activator.CreateInstance(shellType);
            dynamic link = null;
            try
            {
                link = shell.CreateShortcut(ShortcutPath);
                action(link);
            }
            finally
            {
                if (link != null) Marshal.ReleaseComObject(link);
                Marshal.ReleaseComObject(shell);
            }
        }
    }
}
