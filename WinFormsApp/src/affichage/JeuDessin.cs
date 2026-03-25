namespace WinFormsApp.src.affichage;

public partial class Jeu
{
    private void DessinerJeu(Graphics g)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(Color.WhiteSmoke);

        var content = panelDessin.ClientRectangle;
        if (content.Width < 120 || content.Height < 120)
        {
            return;
        }

        const int sideBarWidth = 60;
        const int padding = 24;

        var gridArea = new Rectangle(
            content.X + sideBarWidth + padding,
            content.Y + padding,
            content.Width - (2 * sideBarWidth) - (2 * padding),
            content.Height - (2 * padding));

        var colonnes = Math.Max(1, tailleX - 1);
        var lignes = Math.Max(1, tailleY - 1);
        var cellSize = Math.Max(8, Math.Min(gridArea.Width / colonnes, gridArea.Height / lignes));
        var gridWidth = cellSize * colonnes;
        var gridHeight = cellSize * lignes;

        var gridRect = new Rectangle(
            gridArea.X + (gridArea.Width - gridWidth) / 2,
            gridArea.Y + (gridArea.Height - gridHeight) / 2,
            gridWidth,
            gridHeight);

        grilleActuelle = gridRect;
        cellSizeActuel = cellSize;

        using var gridPen = new Pen(Color.DimGray, 1);
        for (int x = 0; x < tailleX; x++)
        {
            var xx = gridRect.Left + x * cellSize;
            g.DrawLine(gridPen, xx, gridRect.Top, xx, gridRect.Bottom);
        }

        for (int y = 0; y < tailleY; y++)
        {
            var yy = gridRect.Top + y * cellSize;
            g.DrawLine(gridPen, gridRect.Left, yy, gridRect.Right, yy);
        }

        DessinerLignesMarquees(g, gridRect, cellSize);
        DessinerPoints(g, gridRect, cellSize);

        var leftBar = new Rectangle(gridRect.Left - sideBarWidth, gridRect.Top, 16, gridRect.Height);
        var rightBar = new Rectangle(gridRect.Right + sideBarWidth - 16, gridRect.Top, 16, gridRect.Height);

        using var barBrush = new SolidBrush(Color.SlateGray);
        g.FillRectangle(barBrush, leftBar);
        g.FillRectangle(barBrush, rightBar);

        DessinerCanon(g, leftBar.Right + 4, gridRect.Top, cellSize, canonGaucheY, Color.Crimson, true);
        DessinerCanon(g, rightBar.Left - 28, gridRect.Top, cellSize, canonDroiteY, Color.RoyalBlue, false);
    }

    private void DessinerPoints(Graphics g, Rectangle gridRect, int cellSize)
    {
        // Rayon un peu plus petit pour garder les intersections lisibles.
        float rayon = Math.Max(2f, cellSize * 0.16f);

        foreach (var point in points)
        {
            var joueur = joueurs[point.IndexJoueur];
            float cx = gridRect.Left + point.X * cellSize;
            float cy = gridRect.Top + point.Y * cellSize;

            using var brush = new SolidBrush(joueur.Couleur);
            g.FillEllipse(brush, cx - rayon, cy - rayon, rayon * 2, rayon * 2);

            using var contour = new Pen(Color.Black, point.EstMarque ? 2.6f : 1.2f);
            g.DrawEllipse(contour, cx - rayon, cy - rayon, rayon * 2, rayon * 2);
        }
    }

    private void DessinerLignesMarquees(Graphics g, Rectangle gridRect, int cellSize)
    {
        foreach (var ligne in lignesMarquees)
        {
            var couleur = Color.FromArgb(180, joueurs[ligne.IndexJoueur].Couleur);
            using var pen = new Pen(couleur, Math.Max(2f, cellSize * 0.12f));

            var p1 = new PointF(
                gridRect.Left + ligne.X1 * cellSize,
                gridRect.Top + ligne.Y1 * cellSize);

            var p2 = new PointF(
                gridRect.Left + ligne.X2 * cellSize,
                gridRect.Top + ligne.Y2 * cellSize);

            g.DrawLine(pen, p1, p2);
        }
    }

    private static void DessinerCanon(Graphics g, int x, int yGridTop, int cellSize, int positionY, Color color, bool versDroite)
    {
        var y = yGridTop + positionY * cellSize - 6;
        var canonRect = new Rectangle(x, y, 24, 12);

        using var brush = new SolidBrush(color);
        g.FillRectangle(brush, canonRect);

        var tubeStart = versDroite ? new Point(canonRect.Right, canonRect.Top + 6) : new Point(canonRect.Left, canonRect.Top + 6);
        var tubeEnd = versDroite ? new Point(canonRect.Right + 14, canonRect.Top + 6) : new Point(canonRect.Left - 14, canonRect.Top + 6);
        using var pen = new Pen(color, 3);
        g.DrawLine(pen, tubeStart, tubeEnd);
    }
}
