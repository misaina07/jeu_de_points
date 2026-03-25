namespace WinFormsApp.src.affichage;

public partial class Jeu
{
    private void Jeu_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Up)
        {
            DeplacerCanon(-1);
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Down)
        {
            DeplacerCanon(1);
            e.Handled = true;
        }
        else if (e.Control)
        {
            int puissance = e.KeyCode switch
            {
                Keys.D1 or Keys.NumPad1 => 1,
                Keys.D2 or Keys.NumPad2 => 2,
                Keys.D3 or Keys.NumPad3 => 3,
                Keys.D4 or Keys.NumPad4 => 4,
                Keys.D5 or Keys.NumPad5 => 5,
                Keys.D6 or Keys.NumPad6 => 6,
                Keys.D7 or Keys.NumPad7 => 7,
                Keys.D8 or Keys.NumPad8 => 8,
                Keys.D9 or Keys.NumPad9 => 9,
                _ => 0
            };

            if (puissance > 0)
            {
                TirerCanonAvecPuissance(puissance);
                e.Handled = true;
            }
        }
    }

    private void BtnAppliquer_Click(object? sender, EventArgs e)
    {
        AppliquerDimensions();
    }

    private void BtnChargerPartie_Click(object? sender, EventArgs e)
    {
        RevenirAuStart();
    }

    private void BtnActionTour_Click(object? sender, EventArgs e)
    {
        lblEtat.Text = $"{joueurs[joueurCourantIndex].Nom}: clic pour point, Haut/Bas pour viser, Ctrl+1..9 pour tirer.";
    }

    private void BtnAbandon_Click(object? sender, EventArgs e)
    {
        AbandonnerPartie();
    }

    private void PanelDessin_Paint(object? sender, PaintEventArgs e)
    {
        DessinerJeu(e.Graphics);
    }

    private void PanelDessin_Resize(object? sender, EventArgs e)
    {
        panelDessin.Invalidate();
    }

    private void PanelDessin_MouseClick(object? sender, MouseEventArgs e)
    {
        EssayerPlacerPoint(e.Location);
    }
}
