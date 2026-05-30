using LibraryApp.Data;
using LibraryApp.Forms;

namespace LibraryApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        DatabaseInitializer.Initialize();
        Application.Run(new LoginForm());
    }
}