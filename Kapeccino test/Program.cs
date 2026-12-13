using System;
using System.Windows.Forms;

namespace Kapeccino_test;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

        var store = new LoyaltyStore();
        Application.Run(new LoginForm(store));
    }
}