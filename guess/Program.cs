namespace Guess;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var form = new GameForm();
        if (args.Contains("--check")) form.Shown += (_, _) => form.Check();
        Application.Run(form);
    }
}
