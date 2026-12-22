namespace FMenuLoader;
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length > 0 && args[0] == "--self-test") return SelfTests.Run(args.Length > 1 ? args[1] : AppContext.BaseDirectory);
        if (args.Length > 0) return 2;
        Application.Run(new InjectorForm());
        return 0;
    }
}