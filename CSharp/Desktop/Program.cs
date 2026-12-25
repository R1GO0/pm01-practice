namespace Desktop;
internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var form = new Form1();
        if (args.Contains("--check"))
        {
            form.Show();
            form.Check();
            return;
        }
        Application.Run(form);
    }
}
