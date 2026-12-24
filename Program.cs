using System.Globalization;

namespace PM01;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}
