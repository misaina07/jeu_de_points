namespace WinFormsApp.src.affichage;

public partial class Main : Form
{
    public Main()
    {
        InitializeComponent();
        ShowInTaskbar = false;
        Opacity = 0;
        WindowState = FormWindowState.Minimized;
        Shown += Main_Shown;
    }
}

