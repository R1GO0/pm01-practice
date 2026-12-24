using System.Globalization;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
        ApplicationConfiguration.Initialize();
        using var form = new Form1();
        if (args.Contains("--check")) form.Shown += (_, _) => form.Check();
        Application.Run(form);
    }
}
