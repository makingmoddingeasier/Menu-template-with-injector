using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using FMenuTemplate.Initialization;
using SharpMonoInjector;

namespace FMenuLoader;

internal sealed record GameTarget(int Pid, long Started, string Name, string Executable)
{
    public override string ToString() => Name + "  (PID " + Pid + ")";
}
internal static class LoaderActions
{
    public static List<GameTarget> Targets()
    {
        var result = new List<GameTarget>();
        foreach (string name in new[] { "Gorilla Tag", "GorillaTag" })
        foreach (var process in Process.GetProcessesByName(name))
        using (process)
        {
            try
            {
                var target = new GameTarget(process.Id, process.StartTime.ToUniversalTime().Ticks, process.ProcessName, process.MainModule!.FileName);
                ValidateTarget(target);
                if (!result.Any(item => item.Pid == target.Pid)) result.Add(target);
            }
            catch (Exception exception) when (exception is ArgumentException or IOException or InvalidOperationException or System.ComponentModel.Win32Exception) { }
        }
        return result;
    }
    public static void ValidateTarget(GameTarget target)
    {
        string name = Path.GetFileNameWithoutExtension(target.Executable).Replace(" ", "");
        if (!name.Equals("GorillaTag", StringComparison.OrdinalIgnoreCase)) throw new IOException("Only the Gorilla Tag process is supported.");
        string game = Path.GetDirectoryName(target.Executable)!;
        if (!File.Exists(Path.Combine(game, "Gorilla Tag_Data", "Managed", "Assembly-CSharp.dll"))) throw new IOException("This is not the supported managed Gorilla Tag build.");
        using var process = Process.GetProcessById(target.Pid);
        if (process.HasExited || process.StartTime.ToUniversalTime().Ticks != target.Started) throw new IOException("That game process has exited. Refresh the list.");
        if (!process.ProcessName.Replace(" ", "").Equals("GorillaTag", StringComparison.OrdinalIgnoreCase)
            || !string.Equals(process.MainModule!.FileName, target.Executable, StringComparison.OrdinalIgnoreCase)) throw new IOException("The process identity did not match Gorilla Tag.");
    }
    public static bool IsF(string path)
    {
        try
        {
            if (AssemblyName.GetAssemblyName(path).Name != "F") return false;
            using var stream = File.OpenRead(path);
            using var pe = new PEReader(stream);
            var reader = pe.GetMetadataReader();
            bool plugin = false, runtime = false;
            foreach (var handle in reader.TypeDefinitions)
            {
                var type = reader.GetTypeDefinition(handle);
                if (reader.GetString(type.Namespace) != "FMenuTemplate.Initialization") continue;
                string name = reader.GetString(type.Name);
                plugin |= name == "Plugin";
                runtime |= name == "RuntimeEntry";
            }
            return plugin && runtime;
        }
        catch (Exception exception) when (exception is IOException or BadImageFormatException or UnauthorizedAccessException) { return false; }
    }
    public static RuntimeStatus? Status(GameTarget target)
    {
        var status = RuntimeStatusStore.Read(target.Pid);
        return status != null && status.Ticks >= target.Started ? status : null;
    }
    public static void Invoke(GameTarget target, byte[] payload, string method)
    {
        if (method != "Load" && method != "Unload") throw new ArgumentException("Unknown F runtime action.");
        ValidateTarget(target);
        using var injector = new Injector(target.Pid);
        if (!injector.Is64Bit) throw new IOException("This tool supports 64-bit Gorilla Tag only.");
        injector.Inject(payload, "FMenuTemplate.Initialization", "RuntimeEntry", method);
    }
    public static async Task WaitFor(GameTarget target, string expected, long after, CancellationToken token)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < deadline)
        {
            token.ThrowIfCancellationRequested();
            var status = Status(target);
            if (status != null && status.Ticks >= after)
            {
                if (status.State == "Error") throw new IOException(status.Message);
                if (status.State == expected) return;
            }
            using (var process = Process.GetProcessById(target.Pid)) if (process.HasExited) throw new IOException("The game exited.");
            await Task.Delay(100, token);
        }
        throw new TimeoutException("The game did not confirm the action. Focus the game and check the menu before retrying.");
    }
}
