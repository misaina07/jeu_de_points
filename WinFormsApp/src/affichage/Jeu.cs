using System.Text;
using WinFormsApp.src.service;

namespace WinFormsApp.src.affichage;

public partial class Jeu : Form
{
    private readonly Label lblJoueurTour = new Label();
    private readonly Label lblScores = new Label();
    private readonly Label lblEtat = new Label();
    private readonly NumericUpDown numTailleX = new NumericUpDown();
    private readonly NumericUpDown numTailleY = new NumericUpDown();
    private readonly NumericUpDown numNbMarquer = new NumericUpDown();
    private readonly Button btnAppliquer = new Button();
    private readonly Button btnChargerPartie = new Button();
    private readonly Button btnActionTour = new Button();
    private readonly Button btnAbandon = new Button();
    private readonly DoubleBufferedPanel panelDessin = new DoubleBufferedPanel();

    private readonly PartieService partieService = new PartieService();
    private readonly string nomPartie;
    private readonly DateTime datePartie;
    private readonly int nbJoueurs;
    private readonly int? partieId;
    private readonly List<JoueurEtat> joueurs = new List<JoueurEtat>();
    private readonly List<PointEtat> points = new List<PointEtat>();
    private readonly List<LigneMarqueeEtat> lignesMarquees = new List<LigneMarqueeEtat>();

    private int tailleX;
    private int tailleY;
    private int joueurCourantIndex;
    private int canonGaucheY;
    private int canonDroiteY;
    private int nbMarquer = 3;
    private int puissanceCanon = 5;
    private bool attentePlacementPoint;
    private bool attenteTirCanon;
    private bool partieTerminee;
    private Rectangle grilleActuelle = Rectangle.Empty;
    private int cellSizeActuel;

    public Jeu(string nomPartie, DateTime datePartie, int tailleX, int tailleY, int nbJoueurs, int nbMarquer, int? partieId)
    {
        this.nomPartie = nomPartie;
        this.datePartie = datePartie;
        this.tailleX = tailleX;
        this.tailleY = tailleY;
        this.nbJoueurs = nbJoueurs;
        this.nbMarquer = nbMarquer;
        this.partieId = partieId;

        InitialiserJoueurs();

        InitialiserUi();
        ReinitialiserCanons();
        MettreAJourLabelJoueur();
        MettreAJourScores();

        Shown += Jeu_Shown;
    }

    private void InitialiserJoueurs()
    {
        var palette = new[] { Color.Crimson, Color.RoyalBlue, Color.SeaGreen, Color.DarkOrange };
        for (int i = 0; i < nbJoueurs; i++)
        {
            joueurs.Add(new JoueurEtat
            {
                Index = i,
                Nom = $"Joueur {i + 1}",
                Couleur = palette[i % palette.Length],
                Score = 0
            });
        }
    }

    private void InitialiserUi()
    {
        Text = "Jeu de points - Partie";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1100, 700);
        ClientSize = new Size(1200, 760);
        DoubleBuffered = true;
        KeyPreview = true;
        KeyDown += Jeu_KeyDown;

        var panelHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 114,
            Padding = new Padding(8)
        };

        lblJoueurTour.AutoSize = true;
        lblJoueurTour.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblJoueurTour.Location = new Point(8, 8);

        lblScores.AutoSize = true;
        lblScores.Location = new Point(8, 38);

        lblEtat.AutoSize = true;
        lblEtat.Location = new Point(8, 66);

        var lblX = new Label
        {
            Text = "points X",
            AutoSize = true,
            Location = new Point(510, 12)
        };

        numTailleX.Minimum = 2;
        numTailleX.Maximum = 100;
        numTailleX.Value = tailleX;
        numTailleX.Location = new Point(565, 9);
        numTailleX.Width = 64;

        var lblY = new Label
        {
            Text = "points Y",
            AutoSize = true,
            Location = new Point(650, 12)
        };

        numTailleY.Minimum = 2;
        numTailleY.Maximum = 100;
        numTailleY.Value = tailleY;
        numTailleY.Location = new Point(705, 9);
        numTailleY.Width = 64;

        var lblNbMarquer = new Label
        {
            Text = "nbMarquer",
            AutoSize = true,
            Location = new Point(790, 12)
        };

        numNbMarquer.Minimum = 2;
        numNbMarquer.Maximum = 10;
        numNbMarquer.Value = nbMarquer;
        numNbMarquer.Location = new Point(870, 9);
        numNbMarquer.Width = 64;

        btnAppliquer.Text = "Appliquer";
        btnAppliquer.Size = new Size(90, 30);
        btnAppliquer.Location = new Point(950, 7);
        btnAppliquer.Click += BtnAppliquer_Click;

        btnActionTour.Text = "Rappel actions";
        btnActionTour.Size = new Size(120, 30);
        btnActionTour.Location = new Point(510, 52);
        btnActionTour.Click += BtnActionTour_Click;

        btnAbandon.Text = "Abandonner";
        btnAbandon.Size = new Size(120, 30);
        btnAbandon.Location = new Point(640, 52);
        btnAbandon.Click += BtnAbandon_Click;

        btnChargerPartie.Text = "Charger partie";
        btnChargerPartie.Size = new Size(120, 30);
        btnChargerPartie.Location = new Point(1050, 7);
        btnChargerPartie.Click += BtnChargerPartie_Click;

        panelHeader.Controls.Add(lblScores);
        panelHeader.Controls.Add(lblEtat);
        panelHeader.Controls.Add(lblJoueurTour);
        panelHeader.Controls.Add(lblX);
        panelHeader.Controls.Add(numTailleX);
        panelHeader.Controls.Add(lblY);
        panelHeader.Controls.Add(numTailleY);
        panelHeader.Controls.Add(lblNbMarquer);
        panelHeader.Controls.Add(numNbMarquer);
        panelHeader.Controls.Add(btnAppliquer);
        panelHeader.Controls.Add(btnActionTour);
        panelHeader.Controls.Add(btnAbandon);
        panelHeader.Controls.Add(btnChargerPartie);

        panelDessin.Dock = DockStyle.Fill;
        panelDessin.BackColor = Color.WhiteSmoke;
        panelDessin.Paint += PanelDessin_Paint;
        panelDessin.Resize += PanelDessin_Resize;
        panelDessin.MouseClick += PanelDessin_MouseClick;

        Controls.Add(panelDessin);
        Controls.Add(panelHeader);
    }

    private void Jeu_Shown(object? sender, EventArgs e)
    {
        InitialiserIdsJoueursDepuisBase();
        ChargerEtatDepuisBase();
        SynchroniserJoueurTourEnBase();

        var etat = partieService.ChargerEtatPartie(partieId ?? 0);
        if (etat.EventCount == 0)
        {
            partieService.AjouterEvenement(partieId, "debut_partie", $"nom={nomPartie};joueurs={nbJoueurs};taille={tailleX}x{tailleY}");
        }

        DemarrerTour();
    }

    private void ChargerEtatDepuisBase()
    {
        if (!partieId.HasValue || partieId.Value <= 0)
        {
            return;
        }

        var etat = partieService.ChargerEtatPartie(partieId.Value);

        points.Clear();
        foreach (var point in etat.Points)
        {
            if (point.IndexJoueur < 0 || point.IndexJoueur >= joueurs.Count)
            {
                continue;
            }

            points.Add(new PointEtat
            {
                X = point.X,
                Y = point.Y,
                IndexJoueur = point.IndexJoueur,
                EstMarque = point.EstMarque
            });
        }

        lignesMarquees.Clear();
        foreach (var ligne in etat.Lignes)
        {
            if (ligne.IndexJoueur < 0 || ligne.IndexJoueur >= joueurs.Count)
            {
                continue;
            }

            lignesMarquees.Add(new LigneMarqueeEtat
            {
                X1 = ligne.X1,
                Y1 = ligne.Y1,
                X2 = ligne.X2,
                Y2 = ligne.Y2,
                IndexJoueur = ligne.IndexJoueur
            });
        }

        for (int i = 0; i < joueurs.Count; i++)
        {
            if (etat.ScoresParJoueur.TryGetValue(i, out var score))
            {
                joueurs[i].Score = score;
            }
        }

        joueurCourantIndex = Math.Max(0, Math.Min(joueurs.Count - 1, etat.JoueurTourIndex));
        MettreAJourScores();
        panelDessin.Invalidate();
    }

    private void InitialiserIdsJoueursDepuisBase()
    {
        if (!partieId.HasValue || partieId.Value <= 0)
        {
            return;
        }

        var ids = partieService.ChargerIdsJoueursPartie(partieId.Value);
        if (ids.Count < joueurs.Count)
        {
            return;
        }

        for (int i = 0; i < joueurs.Count; i++)
        {
            joueurs[i].DbJoueurId = ids[i];
        }
    }

    private void SynchroniserJoueurTourEnBase()
    {
        if (!partieId.HasValue || partieId.Value <= 0)
        {
            return;
        }

        var dbJoueurId = joueurs[joueurCourantIndex].DbJoueurId;
        if (!dbJoueurId.HasValue)
        {
            return;
        }

        partieService.MettreAJourJoueurTour(partieId.Value, dbJoueurId.Value);
    }

    private void RevenirAuStart()
    {
        DialogResult = DialogResult.Retry;
        Close();
    }

    private void AppliquerDimensions()
    {
        tailleX = (int)numTailleX.Value;
        tailleY = (int)numTailleY.Value;
        nbMarquer = (int)numNbMarquer.Value;
        points.Clear();
        lignesMarquees.Clear();
        foreach (var joueur in joueurs)
        {
            joueur.Score = 0;
            if (joueur.DbJoueurId.HasValue)
            {
                partieService.MettreAJourScoreJoueur(joueur.DbJoueurId.Value, 0);
            }
        }
        joueurCourantIndex = 0;
        ReinitialiserCanons();
        MettreAJourLabelJoueur();
        MettreAJourScores();
        lblEtat.Text = "Plateau reinitialise.";
        partieService.AjouterEvenement(partieId, "reset_plateau", $"points={tailleX}x{tailleY};nbMarquer={nbMarquer}");
        panelDessin.Invalidate();
        DemarrerTour();
    }

    private void ReinitialiserCanons()
    {
        canonGaucheY = tailleY / 2;
        canonDroiteY = tailleY / 2;
    }

    private void MettreAJourLabelJoueur()
    {
        lblJoueurTour.Text = $"Joueur tour : {joueurs[joueurCourantIndex].Nom} | {nomPartie} - {datePartie:yyyy-MM-dd}";
    }

    private void MettreAJourScores()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < joueurs.Count; i++)
        {
            if (i > 0)
            {
                sb.Append(" | ");
            }

            sb.Append($"{joueurs[i].Nom}: {joueurs[i].Score}");
        }

        lblScores.Text = sb.ToString();
    }

    private void DeplacerCanon(int delta)
    {
        if (!attenteTirCanon || partieTerminee)
        {
            return;
        }

        int anciennePositionY = EstCanonCoteGauche(joueurCourantIndex) ? canonGaucheY : canonDroiteY;

        if (EstCanonCoteGauche(joueurCourantIndex))
        {
            canonGaucheY = Math.Max(0, Math.Min(tailleY - 1, canonGaucheY + delta));
        }
        else
        {
            canonDroiteY = Math.Max(0, Math.Min(tailleY - 1, canonDroiteY + delta));
        }

        lblEtat.Text = $"{joueurs[joueurCourantIndex].Nom}: position canon Y = {(EstCanonCoteGauche(joueurCourantIndex) ? canonGaucheY : canonDroiteY)}";

        bool canonGauche = EstCanonCoteGauche(joueurCourantIndex);
        int nouvellePositionY = canonGauche ? canonGaucheY : canonDroiteY;
        InvaliderCanon(canonGauche, anciennePositionY);
        InvaliderCanon(canonGauche, nouvellePositionY);
    }

    private bool EstCanonCoteGauche(int indexJoueur)
    {
        return indexJoueur % 2 == 0;
    }

    private void DemarrerTour()
    {
        if (partieTerminee)
        {
            return;
        }

        attentePlacementPoint = true;
        attenteTirCanon = true;
        SynchroniserJoueurTourEnBase();
        partieService.AjouterEvenement(partieId, "debut_tour", $"joueur={joueurs[joueurCourantIndex].Nom}");
        MettreAJourLabelJoueur();
        MettreAJourScores();
        lblEtat.Text = $"{joueurs[joueurCourantIndex].Nom}: clic pour placer un point, ou Haut/Bas + Ctrl+1..9 pour canon.";
    }

    private void PasserAuJoueurSuivant()
    {
        joueurCourantIndex++;
        if (joueurCourantIndex >= joueurs.Count)
        {
            joueurCourantIndex = 0;
        }

        partieService.AjouterEvenement(partieId, "tour_suivant", $"joueur={joueurs[joueurCourantIndex].Nom}");
    }

    private void EssayerPlacerPoint(Point clickLocation)
    {
        if (!attentePlacementPoint || partieTerminee)
        {
            return;
        }

        if (!TryConvertirClickEnCase(clickLocation, out int x, out int y))
        {
            return;
        }

        if (points.Any(p => p.X == x && p.Y == y))
        {
            lblEtat.Text = "Point deja occupe.";
            return;
        }

        points.Add(new PointEtat
        {
            X = x,
            Y = y,
            IndexJoueur = joueurCourantIndex,
            EstMarque = false
        });

        partieService.AjouterEvenement(partieId, "placer_point", $"joueur={joueurs[joueurCourantIndex].Nom};x={x};y={y}");

        var pointsMarques = VerifierEtTracerAlignements(joueurCourantIndex, x, y);
        if (pointsMarques > 0)
        {
            joueurs[joueurCourantIndex].Score += pointsMarques;
            var dbJoueurId = joueurs[joueurCourantIndex].DbJoueurId;
            if (dbJoueurId.HasValue)
            {
                partieService.MettreAJourScoreJoueur(dbJoueurId.Value, joueurs[joueurCourantIndex].Score);
            }
            partieService.AjouterEvenement(partieId, "score", $"joueur={joueurs[joueurCourantIndex].Nom};+{pointsMarques};total={joueurs[joueurCourantIndex].Score}");
        }

        MettreAJourScores();
        attentePlacementPoint = false;
        InvaliderPoint(x, y);

        if (PlateauPlein())
        {
            TerminerPartie("Plateau plein.");
            return;
        }

        PasserAuJoueurSuivant();
        DemarrerTour();
    }

    private int VerifierEtTracerAlignements(int indexJoueur, int xNouveau, int yNouveau)
    {
        int total = 0;
        var directions = new (int dx, int dy)[] { (1, 0), (0, 1), (1, 1), (1, -1) };

        foreach (var direction in directions)
        {
            var alignes = points
                .Where(p => p.IndexJoueur == indexJoueur && SurMemeDroite(xNouveau, yNouveau, p.X, p.Y, direction.dx, direction.dy))
                .OrderBy(p => p.X * direction.dx + p.Y * direction.dy)
                .ToList();

            var indexNouveau = alignes.FindIndex(p => p.X == xNouveau && p.Y == yNouveau);
            if (indexNouveau < 0)
            {
                continue;
            }

            for (int debut = Math.Max(0, indexNouveau - nbMarquer + 1); debut <= Math.Min(indexNouveau, alignes.Count - nbMarquer); debut++)
            {
                var fenetre = alignes.Skip(debut).Take(nbMarquer).ToList();
                if (!SequenceConsecutive(fenetre, direction.dx, direction.dy))
                {
                    continue;
                }

                var nouvelleLigne = new LigneMarqueeEtat
                {
                    X1 = fenetre.First().X,
                    Y1 = fenetre.First().Y,
                    X2 = fenetre.Last().X,
                    Y2 = fenetre.Last().Y,
                    IndexJoueur = indexJoueur
                };

                if (lignesMarquees.Any(l =>
                    l.IndexJoueur == indexJoueur
                    && l.X1 == nouvelleLigne.X1
                    && l.Y1 == nouvelleLigne.Y1
                    && l.X2 == nouvelleLigne.X2
                    && l.Y2 == nouvelleLigne.Y2))
                {
                    continue;
                }

                if (ChevaucheLigneMemeJoueur(nouvelleLigne, indexJoueur))
                {
                    continue;
                }

                if (CoupeLigneAdverse(nouvelleLigne, indexJoueur))
                {
                    continue;
                }

                foreach (var point in fenetre)
                {
                    point.EstMarque = true;
                    InvaliderPoint(point.X, point.Y);
                }

                lignesMarquees.Add(nouvelleLigne);
                InvaliderLigne(nouvelleLigne);
                total++;
                partieService.AjouterEvenement(partieId, "ligne", $"joueur={joueurs[indexJoueur].Nom};({nouvelleLigne.X1},{nouvelleLigne.Y1})->({nouvelleLigne.X2},{nouvelleLigne.Y2})");
            }
        }

        return total;
    }

    private static bool SurMemeDroite(int x0, int y0, int x1, int y1, int dx, int dy)
    {
        return (x1 - x0) * dy == (y1 - y0) * dx;
    }

    private static bool SequenceConsecutive(List<PointEtat> pointsSequence, int dx, int dy)
    {
        for (int i = 1; i < pointsSequence.Count; i++)
        {
            if (pointsSequence[i].X - pointsSequence[i - 1].X != dx || pointsSequence[i].Y - pointsSequence[i - 1].Y != dy)
            {
                return false;
            }
        }

        return true;
    }

    private bool CoupeLigneAdverse(LigneMarqueeEtat nouvelleLigne, int indexJoueur)
    {
        foreach (var existante in lignesMarquees)
        {
            if (existante.IndexJoueur == indexJoueur)
            {
                continue;
            }

            if (SegmentsSeCoupentStrict(nouvelleLigne, existante))
            {
                return true;
            }
        }

        return false;
    }

    private bool ChevaucheLigneMemeJoueur(LigneMarqueeEtat nouvelleLigne, int indexJoueur)
    {
        var pointsNouvelle = EnumererPointsSegment(nouvelleLigne.X1, nouvelleLigne.Y1, nouvelleLigne.X2, nouvelleLigne.Y2);

        foreach (var existante in lignesMarquees)
        {
            if (existante.IndexJoueur != indexJoueur)
            {
                continue;
            }

            if (!SegmentsColineaires(nouvelleLigne, existante))
            {
                continue;
            }

            var pointsExistante = EnumererPointsSegment(existante.X1, existante.Y1, existante.X2, existante.Y2);
            int pointsCommuns = pointsNouvelle.Intersect(pointsExistante).Count();
            if (pointsCommuns >= 2)
            {
                return true;
            }
        }

        return false;
    }

    private static bool SegmentsColineaires(LigneMarqueeEtat a, LigneMarqueeEtat b)
    {
        return SurMemeDroite(a.X1, a.Y1, b.X1, b.Y1, a.X2 - a.X1, a.Y2 - a.Y1)
            && SurMemeDroite(a.X1, a.Y1, b.X2, b.Y2, a.X2 - a.X1, a.Y2 - a.Y1);
    }

    private static HashSet<string> EnumererPointsSegment(int x1, int y1, int x2, int y2)
    {
        var resultat = new HashSet<string>();
        int dx = Math.Sign(x2 - x1);
        int dy = Math.Sign(y2 - y1);
        int x = x1;
        int y = y1;

        while (true)
        {
            resultat.Add($"{x},{y}");
            if (x == x2 && y == y2)
            {
                break;
            }

            x += dx;
            y += dy;
        }

        return resultat;
    }

    private static bool SegmentsSeCoupentStrict(LigneMarqueeEtat a, LigneMarqueeEtat b)
    {
        if (PartagentExtremite(a, b))
        {
            return false;
        }

        return Intersecte(a.X1, a.Y1, a.X2, a.Y2, b.X1, b.Y1, b.X2, b.Y2);
    }

    private static bool PartagentExtremite(LigneMarqueeEtat a, LigneMarqueeEtat b)
    {
        return (a.X1 == b.X1 && a.Y1 == b.Y1)
            || (a.X1 == b.X2 && a.Y1 == b.Y2)
            || (a.X2 == b.X1 && a.Y2 == b.Y1)
            || (a.X2 == b.X2 && a.Y2 == b.Y2);
    }

    private static bool Intersecte(int ax, int ay, int bx, int by, int cx, int cy, int dx, int dy)
    {
        static int Orientation(int x1, int y1, int x2, int y2, int x3, int y3)
        {
            long val = ((long)y2 - y1) * (x3 - x2) - ((long)x2 - x1) * (y3 - y2);
            if (val == 0)
            {
                return 0;
            }

            return val > 0 ? 1 : 2;
        }

        static bool OnSegment(int x1, int y1, int x2, int y2, int x3, int y3)
        {
            return x2 <= Math.Max(x1, x3)
                && x2 >= Math.Min(x1, x3)
                && y2 <= Math.Max(y1, y3)
                && y2 >= Math.Min(y1, y3);
        }

        var o1 = Orientation(ax, ay, bx, by, cx, cy);
        var o2 = Orientation(ax, ay, bx, by, dx, dy);
        var o3 = Orientation(cx, cy, dx, dy, ax, ay);
        var o4 = Orientation(cx, cy, dx, dy, bx, by);

        if (o1 != o2 && o3 != o4)
        {
            return true;
        }

        if (o1 == 0 && OnSegment(ax, ay, cx, cy, bx, by)) return true;
        if (o2 == 0 && OnSegment(ax, ay, dx, dy, bx, by)) return true;
        if (o3 == 0 && OnSegment(cx, cy, ax, ay, dx, dy)) return true;
        if (o4 == 0 && OnSegment(cx, cy, bx, by, dx, dy)) return true;

        return false;
    }

    private bool TryConvertirClickEnCase(Point clickLocation, out int x, out int y)
    {
        x = -1;
        y = -1;

        if (grilleActuelle == Rectangle.Empty || cellSizeActuel <= 0 || !grilleActuelle.Contains(clickLocation))
        {
            return false;
        }

        var xLocal = (clickLocation.X - grilleActuelle.Left) / (float)cellSizeActuel;
        var yLocal = (clickLocation.Y - grilleActuelle.Top) / (float)cellSizeActuel;

        x = (int)Math.Round(xLocal);
        y = (int)Math.Round(yLocal);

        if (x < 0 || y < 0 || x >= tailleX || y >= tailleY)
        {
            return false;
        }

        return true;
    }

    private bool PlateauPlein()
    {
        return points.Count >= tailleX * tailleY;
    }

    private void AbandonnerPartie()
    {
        if (partieTerminee)
        {
            return;
        }

        partieService.AjouterEvenement(partieId, "abandon", $"joueur={joueurs[joueurCourantIndex].Nom}");
        TerminerPartie($"{joueurs[joueurCourantIndex].Nom} abandonne la partie.");
    }

    private void TerminerPartie(string raison)
    {
        partieTerminee = true;
        attentePlacementPoint = false;
        attenteTirCanon = false;

        int meilleurScore = joueurs.Max(j => j.Score);
        var gagnants = joueurs.Where(j => j.Score == meilleurScore).Select(j => j.Nom).ToList();
        var vainqueur = gagnants.Count == 1 ? gagnants[0] : string.Join(", ", gagnants);

        partieService.AjouterEvenement(partieId, "fin_partie", $"raison={raison};vainqueur={vainqueur};score={meilleurScore}");

        var choixFin = MessageBox.Show(
            this,
            $"{raison}\n\nVainqueur: {vainqueur} (score: {meilleurScore})\n\nRejouer ?",
            "Fin du jeu",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1);

        DialogResult = choixFin == DialogResult.Yes ? DialogResult.Retry : DialogResult.OK;
        Close();
    }

    private void TirerCanonAvecPuissance(int puissance)
    {
        if (!attenteTirCanon || partieTerminee)
        {
            return;
        }

        puissanceCanon = Math.Max(1, Math.Min(9, puissance));
        bool gauche = EstCanonCoteGauche(joueurCourantIndex);
        int yImpact = gauche ? canonGaucheY : canonDroiteY;
        int xImpact = CalculerXImpact(puissanceCanon, gauche);
        partieService.AjouterEvenement(partieId, "tir_canon", $"joueur={joueurs[joueurCourantIndex].Nom};puissance={puissanceCanon};x={xImpact};y={yImpact}");

        var cible = points.FirstOrDefault(p => !p.EstMarque && p.X == xImpact && p.Y == yImpact && p.IndexJoueur != joueurCourantIndex);
        if (cible is not null)
        {
            points.Remove(cible);
            lblEtat.Text = $"Canon: point adverse touche en ({xImpact},{yImpact}).";
            partieService.AjouterEvenement(partieId, "effacement_point", $"tireur={joueurs[joueurCourantIndex].Nom};x={xImpact};y={yImpact}");
            InvaliderPoint(xImpact, yImpact);
        }
        else
        {
            lblEtat.Text = $"Canon: aucune cible en ({xImpact},{yImpact}).";
            partieService.AjouterEvenement(partieId, "canon_vide", $"tireur={joueurs[joueurCourantIndex].Nom};x={xImpact};y={yImpact}");
        }

        attenteTirCanon = false;

        PasserAuJoueurSuivant();
        DemarrerTour();
    }

    private void InvaliderCanon(bool gauche, int positionY)
    {
        if (grilleActuelle == Rectangle.Empty || cellSizeActuel <= 0)
        {
            panelDessin.Invalidate();
            return;
        }

        int x = gauche ? grilleActuelle.Left - 40 : grilleActuelle.Right + 16;
        int y = grilleActuelle.Top + positionY * cellSizeActuel - 6;

        // Inclut le rectangle du canon et son tube.
        var zone = gauche
            ? new Rectangle(x - 2, y - 4, 44, 20)
            : new Rectangle(x - 18, y - 4, 44, 20);

        InvaliderZone(zone);
    }

    private void InvaliderPoint(int x, int y)
    {
        if (grilleActuelle == Rectangle.Empty || cellSizeActuel <= 0)
        {
            panelDessin.Invalidate();
            return;
        }

        float rayon = Math.Max(2f, cellSizeActuel * 0.16f);
        int cx = grilleActuelle.Left + x * cellSizeActuel;
        int cy = grilleActuelle.Top + y * cellSizeActuel;
        int r = (int)Math.Ceiling(rayon + 5);
        var zone = new Rectangle(cx - r, cy - r, r * 2, r * 2);
        InvaliderZone(zone);
    }

    private void InvaliderLigne(LigneMarqueeEtat ligne)
    {
        if (grilleActuelle == Rectangle.Empty || cellSizeActuel <= 0)
        {
            panelDessin.Invalidate();
            return;
        }

        int x1 = grilleActuelle.Left + ligne.X1 * cellSizeActuel;
        int y1 = grilleActuelle.Top + ligne.Y1 * cellSizeActuel;
        int x2 = grilleActuelle.Left + ligne.X2 * cellSizeActuel;
        int y2 = grilleActuelle.Top + ligne.Y2 * cellSizeActuel;

        int minX = Math.Min(x1, x2);
        int minY = Math.Min(y1, y2);
        int maxX = Math.Max(x1, x2);
        int maxY = Math.Max(y1, y2);

        var zone = new Rectangle(minX, minY, Math.Max(1, maxX - minX), Math.Max(1, maxY - minY));
        zone.Inflate(10, 10);
        InvaliderZone(zone);
    }

    private void InvaliderZone(Rectangle zone)
    {
        if (zone.Width <= 0 || zone.Height <= 0)
        {
            return;
        }

        var limite = Rectangle.Intersect(zone, panelDessin.ClientRectangle);
        if (!limite.IsEmpty)
        {
            panelDessin.Invalidate(limite);
        }
    }

    private int CalculerXImpact(int puissance, bool gauche)
    {
        int maxIndex = Math.Max(0, tailleX - 1);
        int positionDepuisGauche = (maxIndex * puissance) / 9;

        if (gauche)
        {
            return positionDepuisGauche;
        }

        return maxIndex - positionDepuisGauche;
    }

    private sealed class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    private sealed class JoueurEtat
    {
        public int Index { get; init; }
        public string Nom { get; init; } = string.Empty;
        public Color Couleur { get; init; }
        public int Score { get; set; }
        public int? DbJoueurId { get; set; }
    }

    private sealed class PointEtat
    {
        public int X { get; init; }
        public int Y { get; init; }
        public int IndexJoueur { get; init; }
        public bool EstMarque { get; set; }
    }

    private sealed class LigneMarqueeEtat
    {
        public int X1 { get; init; }
        public int Y1 { get; init; }
        public int X2 { get; init; }
        public int Y2 { get; init; }
        public int IndexJoueur { get; init; }
    }

}
