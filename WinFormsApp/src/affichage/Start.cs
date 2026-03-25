using WinFormsApp.src.service;

namespace WinFormsApp.src.affichage;

public partial class Start : Form
{
    private readonly Label lblTitre = new Label();
    private readonly Label lblNomPartie = new Label();
    private readonly TextBox txtNomPartie = new TextBox();
    private readonly Label lblNbJoueurs = new Label();
    private readonly NumericUpDown numNbJoueurs = new NumericUpDown();
    private readonly Label lblTailleX = new Label();
    private readonly NumericUpDown numTailleX = new NumericUpDown();
    private readonly Label lblTailleY = new Label();
    private readonly NumericUpDown numTailleY = new NumericUpDown();
    private readonly Label lblNbMarquer = new Label();
    private readonly NumericUpDown numNbMarquer = new NumericUpDown();
    private readonly Button btnNouvellePartie = new Button();
    private readonly ListBox lstParties = new ListBox();
    private readonly Button btnCharger = new Button();
    private readonly Button btnQuitter = new Button();
    private readonly Label lblInfoDb = new Label();

    private readonly List<PartieMenuItem> parties = new List<PartieMenuItem>();
    private readonly PartieService partieService = new PartieService();

    public string NomPartie { get; private set; } = "Nouvelle partie";
    public DateTime DatePartie { get; private set; } = DateTime.Now;
    public int TailleX { get; private set; } = 10;
    public int TailleY { get; private set; } = 10;
    public int NbJoueurs { get; private set; } = 2;
    public int NbMarquer { get; private set; } = 3;
    public int? PartieId { get; private set; }

    public Start()
    {
        InitialiserUi();
        ChargerParties();
    }

    private void InitialiserUi()
    {
        Text = "Jeu de points - Start";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(640, 520);
        ClientSize = new Size(700, 700);

        lblTitre.Text = "Options";
        lblTitre.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        lblTitre.AutoSize = true;
        lblTitre.Location = new Point(24, 20);

        lblNomPartie.Text = "Nom partie";
        lblNomPartie.AutoSize = true;
        lblNomPartie.Location = new Point(24, 84);

        txtNomPartie.Text = "Nouvelle partie";
        txtNomPartie.Location = new Point(24, 104);
        txtNomPartie.Size = new Size(210, 27);

        lblNbJoueurs.Text = "Nb joueurs";
        lblNbJoueurs.AutoSize = true;
        lblNbJoueurs.Location = new Point(248, 84);

        numNbJoueurs.Minimum = 2;
        numNbJoueurs.Maximum = 4;
        numNbJoueurs.Value = 2;
        numNbJoueurs.Location = new Point(248, 104);
        numNbJoueurs.Size = new Size(90, 27);

        lblTailleX.Text = "points X";
        lblTailleX.AutoSize = true;
        lblTailleX.Location = new Point(352, 84);

        numTailleX.Minimum = 2;
        numTailleX.Maximum = 40;
        numTailleX.Value = 10;
        numTailleX.Location = new Point(352, 104);
        numTailleX.Size = new Size(90, 27);

        lblTailleY.Text = "points Y";
        lblTailleY.AutoSize = true;
        lblTailleY.Location = new Point(456, 84);

        numTailleY.Minimum = 2;
        numTailleY.Maximum = 40;
        numTailleY.Value = 10;
        numTailleY.Location = new Point(456, 104);
        numTailleY.Size = new Size(90, 27);

        lblNbMarquer.Text = "nbMarquer";
        lblNbMarquer.AutoSize = true;
        lblNbMarquer.Location = new Point(24, 146);

        numNbMarquer.Minimum = 2;
        numNbMarquer.Maximum = 10;
        numNbMarquer.Value = 3;
        numNbMarquer.Location = new Point(24, 166);
        numNbMarquer.Size = new Size(90, 27);

        btnNouvellePartie.Text = "Nouvelle partie";
        btnNouvellePartie.Size = new Size(220, 42);
        btnNouvellePartie.Location = new Point(560, 96);
        btnNouvellePartie.Click += BtnNouvellePartie_Click;

        lstParties.Location = new Point(24, 240);
        lstParties.Size = new Size(640, 280);

        lblInfoDb.AutoSize = true;
        lblInfoDb.Location = new Point(24, 212);

        btnCharger.Text = "Charger partie selectionnee";
        btnCharger.Size = new Size(220, 42);
        btnCharger.Location = new Point(24, 540);
        btnCharger.Click += BtnCharger_Click;

        btnQuitter.Text = "Quitter";
        btnQuitter.Size = new Size(120, 42);
        btnQuitter.Location = new Point(544, 540);
        btnQuitter.Click += BtnQuitter_Click;

        Controls.Add(lblTitre);
        Controls.Add(lblNomPartie);
        Controls.Add(txtNomPartie);
        Controls.Add(lblNbJoueurs);
        Controls.Add(numNbJoueurs);
        Controls.Add(lblTailleX);
        Controls.Add(numTailleX);
        Controls.Add(lblTailleY);
        Controls.Add(numTailleY);
        Controls.Add(lblNbMarquer);
        Controls.Add(numNbMarquer);
        Controls.Add(btnNouvellePartie);
        Controls.Add(lblInfoDb);
        Controls.Add(lstParties);
        Controls.Add(btnCharger);
        Controls.Add(btnQuitter);
    }

    private void ChargerParties()
    {
        parties.Clear();
        var dbDisponible = Connexion.IsAvailable();

        var partiesDb = partieService.ChargerParties();
        foreach (var partie in partiesDb)
        {
            parties.Add(new PartieMenuItem(partie.Id, partie.Nom, partie.DatePartie, partie.TailleX, partie.TailleY, partie.NbJoueurs, partie.NbMarquer));
        }

        lstParties.Items.Clear();
        foreach (var partie in parties)
        {
            lstParties.Items.Add(partie);
        }

        if (!dbDisponible)
        {
            lblInfoDb.Text = "Connexion PostgreSQL indisponible. Verifiez PGHOST/PGPORT/PGUSER/PGPASSWORD/PGDATABASE.";
            return;
        }

        lblInfoDb.Text = parties.Count == 0
            ? "Aucune partie en base. Creez une nouvelle partie pour commencer."
            : $"{parties.Count} partie(s) chargee(s) depuis PostgreSQL.";
    }

    private void OuvrirNouvellePartie()
    {
        NomPartie = string.IsNullOrWhiteSpace(txtNomPartie.Text) ? "Nouvelle partie" : txtNomPartie.Text.Trim();
        DatePartie = DateTime.Now;
        TailleX = (int)numTailleX.Value;
        TailleY = (int)numTailleY.Value;
        NbJoueurs = (int)numNbJoueurs.Value;
        NbMarquer = (int)numNbMarquer.Value;
        PartieId = partieService.CreerPartie(NomPartie, DatePartie, TailleX, TailleY, NbJoueurs, NbMarquer);

        if (!PartieId.HasValue || PartieId.Value <= 0)
        {
            MessageBox.Show(
                this,
                "Impossible de creer la partie en base. Verifiez la connexion PostgreSQL et les variables PGHOST/PGPORT/PGUSER/PGPASSWORD/PGDATABASE.",
                "Erreur base de donnees",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            ChargerParties();
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void ChargerPartieSelectionnee()
    {
        if (lstParties.SelectedItem is not PartieMenuItem partie)
        {
            MessageBox.Show(this, "Selectionnez une partie dans la liste.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        NomPartie = partie.Nom;
        DatePartie = partie.Date;
        TailleX = partie.TailleX;
        TailleY = partie.TailleY;
        NbJoueurs = partie.NbJoueurs;
        NbMarquer = partie.NbMarquer;
        PartieId = partie.Id;
        DialogResult = DialogResult.OK;
        Close();
    }

    private sealed class PartieMenuItem
    {
        public PartieMenuItem(int id, string nom, DateTime date, int tailleX, int tailleY, int nbJoueurs, int nbMarquer)
        {
            Id = id;
            Nom = nom;
            Date = date;
            TailleX = tailleX;
            TailleY = tailleY;
            NbJoueurs = nbJoueurs;
            NbMarquer = nbMarquer;
        }

        public int Id { get; }
        public string Nom { get; }
        public DateTime Date { get; }
        public int TailleX { get; }
        public int TailleY { get; }
        public int NbJoueurs { get; }
        public int NbMarquer { get; }

        public override string ToString()
        {
            return $"{Nom} - {Date:yyyy-MM-dd} - {NbJoueurs} joueurs ({TailleX}x{TailleY}) - M{NbMarquer}";
        }
    }
}
