// This small framework executable handles Squirrel.Windows lifecycle callbacks.
// The portable desktop program never edits PATH.
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

[assembly: AssemblyMetadata("SquirrelAwareVersion", "1")]
[assembly: AssemblyTitle("Material Settings installation events")]
[assembly: AssemblyCompany("Ding Ding Projects")]
[assembly: AssemblyProduct("Material Settings")]

internal static class SetupEvents
{
    private static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MaterialSettings");
    private static readonly string Bin = Path.Combine(Root,"bin");
    private static readonly string Link = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"Material Settings.lnk");
    private static readonly string Current = Path.Combine(Bin,"current.txt");
    private static readonly string Launcher = Path.Combine(Bin,"MaterialSettings.exe");
    private static readonly string Marker = Path.Combine(Bin,"managed-path.txt");
    private static readonly StringComparison Comparison = StringComparison.OrdinalIgnoreCase;

    [STAThread]
    public static int Main(string[] args)
    {
        try
        {
            var here = Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory).TrimEnd('\\');
            if (here.Equals(Bin, Comparison)) return Forward(args);
            if (!String.Equals(Path.GetDirectoryName(here),Root,Comparison) ||
                !Path.GetFileName(here).StartsWith("app-",Comparison) || !File.Exists(Path.Combine(Root,"Update.exe")))
                return 2;
            string action = args.Length > 0 ? args[0] : "";
            if (action == "--squirrel-obsolete") return 0;
            if (action == "--squirrel-uninstall")
            {
                if (File.Exists(Current) && File.ReadAllText(Current) == Path.GetFileName(here))
                {
                    EditPath(false);
                    Shortcut(false);
                }
                return 0;
            }
            if (action == "--squirrel-install" || action == "--squirrel-updated")
            {
                if (!File.Exists(Path.Combine(here,"MaterialSettings.exe"))) return 3;
                if (Directory.Exists(Bin) && (File.GetAttributes(Bin) & FileAttributes.ReparsePoint) != 0) return 4;
                Directory.CreateDirectory(Bin);
                if (!File.Exists(Launcher))
                    File.Copy(Assembly.GetExecutingAssembly().Location,Launcher,false);
                else if (!File.Exists(Current)) return 5;
                var temp = Current + "." + Guid.NewGuid().ToString("N");
                File.WriteAllText(temp, Path.GetFileName(here));
                if (File.Exists(Current)) File.Replace(temp,Current,null);
                else File.Move(temp,Current);
                EditPath(true);
                Shortcut(true);
                return 0;
            }
            if (action == "--squirrel-firstrun" || action.Length == 0)
            {
                Process.Start(Path.Combine(here,"MaterialSettings.exe"));
                return 0;
            }
            return 6;
        }
        catch (Exception) { return 1; }
    }

    private static void EditPath(bool install)
    {
        using (var key = Registry.CurrentUser.CreateSubKey("Environment"))
        {
            if (key == null) throw new InvalidOperationException();
            bool exists = key.GetValueNames().Contains("Path",StringComparer.OrdinalIgnoreCase);
            var type = exists ? key.GetValueKind("Path") : RegistryValueKind.ExpandString;
            if (type != RegistryValueKind.String && type != RegistryValueKind.ExpandString)
                throw new InvalidDataException();
            var original = (string)key.GetValue("Path","",RegistryValueOptions.DoNotExpandEnvironmentNames);
            if (original == null) throw new InvalidDataException();
            var segments = original.Split(';').ToList();
            var exact = segments.FindIndex(p=>p.Equals(Bin,Comparison));
            string next;
            if (install)
            {
                if (exact >= 0 || segments.Any(s=>Environment.ExpandEnvironmentVariables(s.Trim('"')).TrimEnd('\\').Equals(Bin,Comparison))) return;
                var visible = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';');
                foreach (var entry in visible)
                {
                    var dir = entry.Trim().Trim('"');
                    if (!Path.IsPathRooted(dir) || dir.Equals(Bin,Comparison)) continue;
                    foreach (var ext in new[]{".exe",".cmd",".bat",".com"})
                        if (File.Exists(Path.Combine(dir,"MaterialSettings"+ext))) throw new InvalidOperationException("Launcher name in use.");
                }
                next = original.Length==0 ? Bin : original+";"+Bin;
                if (next.Length > 32766) throw new InvalidOperationException();
            }
            else
            {
                if (exact < 0 || !File.Exists(Marker) || File.ReadAllText(Marker) != Bin) return;
                segments.RemoveAt(exact);
                next = String.Join(";",segments);
            }
            if (!String.Equals((string)key.GetValue("Path","",RegistryValueOptions.DoNotExpandEnvironmentNames),original,StringComparison.Ordinal))
                throw new InvalidOperationException("PATH changed concurrently.");
            key.SetValue("Path",next,type);
            if (!String.Equals((string)key.GetValue("Path",null,RegistryValueOptions.DoNotExpandEnvironmentNames),next,StringComparison.Ordinal))
                throw new InvalidOperationException();
            if (install) File.WriteAllText(Marker,Bin);
            else File.Delete(Marker);
        }
        UIntPtr result;
        SendMessageTimeout(new IntPtr(0xffff),0x001a,IntPtr.Zero,"Environment",2,1000,out result);
    }

    private static void Shortcut(bool create)
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));
        dynamic shortcut = shell.CreateShortcut(Link);
        if (File.Exists(Link) && !String.Equals((string)shortcut.TargetPath,Launcher,Comparison)) return;
        if (!create) { if (File.Exists(Link)) File.Delete(Link); return; }
        shortcut.TargetPath=Launcher;
        shortcut.WorkingDirectory=Bin;
        shortcut.Description="Material Settings";
        shortcut.Save();
    }

    private static int Forward(string[] args)
    {
        string active=File.ReadAllText(Current);
        if(!System.Text.RegularExpressions.Regex.IsMatch(active,@"\Aapp-\d+\.\d+\.\d+(\.\d+)?\z")) return 7;
        var dir=Path.Combine(Root,active);
        var child = new ProcessStartInfo(Path.Combine(dir,"MaterialSettings.exe"),String.Join(" ",args.Select(Quote)))
            { WorkingDirectory=dir,UseShellExecute=false };
        using(var process=Process.Start(child))
        {
            process.WaitForExit();
            return process.ExitCode;
        }
    }

    private static string Quote(string arg)
    {
        var data=new StringBuilder("\"");
        int slashes=0;
        foreach(char c in arg)
        {
            if (c=='\\') { slashes++; continue; }
            data.Append('\\', c=='"' ? 2*slashes+1 : slashes);
            data.Append(c);
            slashes=0;
        }
        data.Append('\\',2*slashes);
        return data.Append('"').ToString();
    }

    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern IntPtr SendMessageTimeout(IntPtr window,uint message,IntPtr parameter,string data,uint flags,uint timeout,out UIntPtr result);
}
