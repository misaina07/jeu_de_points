namespace WinFormsApp.src.affichage;

public partial class Start
{
    private void BtnNouvellePartie_Click(object? sender, EventArgs e)
    {
        OuvrirNouvellePartie();
    }

    private void BtnCharger_Click(object? sender, EventArgs e)
    {
        ChargerPartieSelectionnee();
    }

    private void BtnQuitter_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
