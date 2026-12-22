using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FMenuTemplate.Initialization
{
    internal sealed class RuntimeStatus
    {
        public int Pid;
        public long Ticks;
        public string State = "", Message = "";
    }
    internal static class RuntimeStatusStore
    {
        public static string FilePath(int pid) => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FMenu", "Runtime", pid + ".status");
        public static void Write(int pid, string state, string message, string? path = null)
        {
            path = path ?? FilePath(pid);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, pid + "\n" + DateTime.UtcNow.Ticks + "\n" + state + "\n" + message.Replace('\r', ' ').Replace('\n', ' '), new UTF8Encoding(false));
                if (File.Exists(path)) File.Replace(temporary, path, null); else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
        public static RuntimeStatus? Read(int pid, string? path = null)
        {
            try
            {
                using (var stream = new FileStream(path ?? FilePath(pid), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    var lines = new List<string>();
                    string? line;
                    while ((line = reader.ReadLine()) != null) lines.Add(line);
                    if (lines.Count != 4 || !int.TryParse(lines[0], out int actual) || actual != pid || !long.TryParse(lines[1], out long ticks)) return null;
                    return new RuntimeStatus { Pid = actual, Ticks = ticks, State = lines[2], Message = lines[3] };
                }
            }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }
    }
}
