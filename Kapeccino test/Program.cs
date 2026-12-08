namespace Kapeccino_test;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        
        
        Application.Run(new LoginForm(new LoyaltyStore()));
    }
}