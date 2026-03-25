namespace WinFormsApp;
using WinFormsApp.src.affichage;

static class Program
{
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Main());
    }    
}