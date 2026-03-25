namespace WinFormsApp.src.affichage;

public partial class Main
{
    private void Main_Shown(object? sender, EventArgs e)
    {
        while (true)
        {
            using var start = new Start();
            if (start.ShowDialog(this) != DialogResult.OK)
            {
                break;
            }

            using var jeu = new Jeu(start.NomPartie, start.DatePartie, start.TailleX, start.TailleY, start.NbJoueurs, start.NbMarquer, start.PartieId);
            var resultatJeu = jeu.ShowDialog(this);
            if (resultatJeu != DialogResult.Retry)
            {
                break;
            }
        }

        Close();
    }
}
