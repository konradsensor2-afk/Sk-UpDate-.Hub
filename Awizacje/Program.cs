namespace SK.Awizacje;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new OknoGlowne());
    }
}
