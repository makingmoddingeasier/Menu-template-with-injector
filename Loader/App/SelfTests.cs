using System.Diagnostics;
using System.Runtime.InteropServices;
using FMenuTemplate.Initialization;
using SharpMonoInjector;

namespace FMenuLoader;
internal static class SelfTests
{
    public static int Run(string output)
    {
        Directory.CreateDirectory(output);
        var report = new List<string>(); int count = 0;
        void Check(bool success, string message) { count++; if (!success) throw new Exception(message); }
        try
        {
            string payload = Path.Combine(AppContext.BaseDirectory, "Payload", "F.dll");
            Check(LoaderActions.IsF(payload), "Packaged F payload has no runtime entry point");
            Check(!LoaderActions.IsF(typeof(Program).Assembly.Location), "Injector was mistaken for a menu payload");
            string statusFile = Path.Combine(Path.GetFullPath(output), "runtime-test.status");
            RuntimeStatusStore.Write(Environment.ProcessId, "Loaded", "Line one\nline two", statusFile);
            var state = RuntimeStatusStore.Read(Environment.ProcessId, statusFile);
            Check(state?.State == "Loaded" && state.Message == "Line one line two", "Status round trip failed");
            Check(RuntimeStatusStore.Read(Environment.ProcessId + 1, statusFile) == null, "Wrong process status was accepted");
            RuntimeStatusStore.Write(Environment.ProcessId, "Unloaded", "Done", statusFile);
            Check(RuntimeStatusStore.Read(Environment.ProcessId, statusFile)?.State == "Unloaded", "Unload acknowledgement failed");
            bool rejected = false;
            using (var self = Process.GetCurrentProcess())
            {
                try { LoaderActions.ValidateTarget(new GameTarget(self.Id, self.StartTime.ToUniversalTime().Ticks, self.ProcessName, self.MainModule!.FileName)); }
                catch (IOException) { rejected = true; }
            }
            Check(rejected, "Non-game process was accepted by the app");
            var rights = ProcessAccessRights.PROCESS_CREATE_THREAD | ProcessAccessRights.PROCESS_QUERY_INFORMATION | ProcessAccessRights.PROCESS_VM_OPERATION | ProcessAccessRights.PROCESS_VM_READ | ProcessAccessRights.PROCESS_VM_WRITE;
            IntPtr handle = Native.OpenProcess(rights, false, Environment.ProcessId);
            Check(handle != IntPtr.Zero, "Self-process test handle could not be opened");
            IntPtr kernel = NativeLibrary.Load("kernel32.dll");
            try
            {
                using var injector = new Injector(handle, kernel);
                Check(injector.Is64Bit, "The injector test process is not x64");
                // Executes two harmless Win32 calls inside this test process only; no game is attached.
                Check(injector.ExecuteForTest(NativeLibrary.GetExport(kernel, "GetCurrentProcessId")).ToInt64() == Environment.ProcessId, "Native call trampoline returned the wrong PID");
                Check(injector.ExecuteForTest(NativeLibrary.GetExport(kernel, "GetCurrentProcess")).ToInt64() == -1, "64-bit native return was truncated");
                using var memory = new Memory(handle);
                long value = 0x0102030405060708;
                var pointer = memory.AllocateAndWrite(value);
                Check(memory.ReadLong(pointer) == value, "Native memory round trip failed");
                var text = memory.AllocateAndWrite("F menu");
                Check(memory.ReadBytes(text, 7)[6] == 0, "UTF-8 argument lacked a terminator");
            }
            finally { NativeLibrary.Free(kernel); }
            using (var form = new InjectorForm())
            {
                form.ShowInTaskbar = false; form.Opacity = 0; form.Show(); Application.DoEvents();
                using var image = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                image.Save(Path.Combine(output, "F-Injector-Preview.png"));
                Check(form.Controls.OfType<Button>().Count() == 4, "Injector controls are missing");
                Check(!form.Controls.OfType<Button>().Any(item => item.Text.Contains("Install", StringComparison.OrdinalIgnoreCase)), "Installer remained in the app");
                form.Close();
            }
            report.Add("PASS: " + count + " payload, status, target guard, x64 native self-call, memory, and hidden UI checks.");
            report.Add("No game process was attached or changed by these tests. Live Mono/game injection remains untested.");
            File.WriteAllLines(Path.Combine(output, "self-test.log"), report);
            return 0;
        }
        catch (Exception exception) { report.Add("FAIL: " + exception); File.WriteAllLines(Path.Combine(output, "self-test.log"), report); return 1; }
    }
}