using Npgsql;
using System.Text.RegularExpressions;

namespace WinFormsApp.src.service;

public sealed class PartieResume
{
    public int Id { get; init; }
    public string Nom { get; init; } = string.Empty;
    public DateTime DatePartie { get; init; }
    public int TailleX { get; init; }
    public int TailleY { get; init; }
    public int NbJoueurs { get; init; }
    public int NbMarquer { get; init; }
}

public sealed class PointSauvegarde
{
    public int X { get; init; }
    public int Y { get; init; }
    public int IndexJoueur { get; init; }
    public bool EstMarque { get; set; }
}

public sealed class LigneSauvegarde
{
    public int X1 { get; init; }
    public int Y1 { get; init; }
    public int X2 { get; init; }
    public int Y2 { get; init; }
    public int IndexJoueur { get; init; }
}

public sealed class PartieEtatCharge
{
    public int EventCount { get; init; }
    public int JoueurTourIndex { get; init; }
    public Dictionary<int, int> ScoresParJoueur { get; init; } = new Dictionary<int, int>();
    public List<PointSauvegarde> Points { get; init; } = new List<PointSauvegarde>();
    public List<LigneSauvegarde> Lignes { get; init; } = new List<LigneSauvegarde>();
}

public sealed class PartieService
{
    public PartieEtatCharge ChargerEtatPartie(int partieId)
    {
        var etat = new PartieEtatCharge();

        if (partieId <= 0 || !Connexion.IsAvailable())
        {
            return etat;
        }

        using var connection = Connexion.CreateConnection();
        connection.Open();

        var points = new List<PointSauvegarde>();
        var lignes = new List<LigneSauvegarde>();
        var scores = new Dictionary<int, int>();
        int eventCount = 0;

        const string sqlEvents = @"
            SELECT type_evenement, details
            FROM evenements
            WHERE partie_id = @partieId
            ORDER BY date_evenement ASC, id ASC";

        using (var cmdEvents = new NpgsqlCommand(sqlEvents, connection))
        {
            cmdEvents.Parameters.AddWithValue("partieId", partieId);
            using var reader = cmdEvents.ExecuteReader();
            while (reader.Read())
            {
                eventCount++;
                var type = reader.GetString(0);
                var details = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                RejouerEvenement(type, details, points, lignes, scores);
            }
        }

        // Fallback pour anciennes parties qui n'avaient pas encore les evenements de score.
        if (scores.Count == 0)
        {
            const string sqlScores = @"
                SELECT pj.ordre, j.score
                FROM partie_joueurs pj
                JOIN joueurs j ON j.id = pj.joueur_id
                WHERE pj.partie_id = @partieId";

            using var cmdScores = new NpgsqlCommand(sqlScores, connection);
            cmdScores.Parameters.AddWithValue("partieId", partieId);
            using var reader = cmdScores.ExecuteReader();
            while (reader.Read())
            {
                var index = reader.GetInt32(0) - 1;
                var score = reader.GetInt32(1);
                if (index >= 0)
                {
                    scores[index] = score;
                }
            }
        }

        int joueurTourIndex = 0;
        const string sqlTour = @"
            SELECT COALESCE(pj.ordre, 1)
            FROM parties p
            LEFT JOIN partie_joueurs pj ON pj.partie_id = p.id AND pj.joueur_id = p.joueur_tour_id
            WHERE p.id = @partieId";

        using (var cmdTour = new NpgsqlCommand(sqlTour, connection))
        {
            cmdTour.Parameters.AddWithValue("partieId", partieId);
            var ordreObj = cmdTour.ExecuteScalar();
            if (ordreObj is not null && ordreObj != DBNull.Value)
            {
                joueurTourIndex = Math.Max(0, Convert.ToInt32(ordreObj) - 1);
            }
        }

        return new PartieEtatCharge
        {
            EventCount = eventCount,
            JoueurTourIndex = joueurTourIndex,
            ScoresParJoueur = scores,
            Points = points,
            Lignes = lignes
        };
    }

    public void MettreAJourScoreJoueur(int joueurId, int score)
    {
        if (joueurId <= 0 || !Connexion.IsAvailable())
        {
            return;
        }

        using var connection = Connexion.CreateConnection();
        connection.Open();

        const string sql = @"
            UPDATE joueurs
            SET score = @score
            WHERE id = @joueurId";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("joueurId", joueurId);
        command.Parameters.AddWithValue("score", score);
        command.ExecuteNonQuery();
    }

    private static void RejouerEvenement(string type, string details, List<PointSauvegarde> points, List<LigneSauvegarde> lignes, Dictionary<int, int> scores)
    {
        switch (type)
        {
            case "reset_plateau":
                points.Clear();
                lignes.Clear();
                scores.Clear();
                return;

            case "placer_point":
            {
                if (!TryParsePointDetails(details, out int indexJoueur, out int x, out int y))
                {
                    return;
                }

                if (points.Any(p => p.X == x && p.Y == y))
                {
                    return;
                }

                points.Add(new PointSauvegarde
                {
                    X = x,
                    Y = y,
                    IndexJoueur = indexJoueur,
                    EstMarque = false
                });
                return;
            }

            case "effacement_point":
            {
                if (!TryParseXY(details, out int x, out int y))
                {
                    return;
                }

                var cible = points.FirstOrDefault(p => p.X == x && p.Y == y);
                if (cible is not null)
                {
                    points.Remove(cible);
                }

                return;
            }

            case "ligne":
            {
                if (!TryParseLigneDetails(details, out int indexJoueur, out int x1, out int y1, out int x2, out int y2))
                {
                    return;
                }

                lignes.Add(new LigneSauvegarde
                {
                    X1 = x1,
                    Y1 = y1,
                    X2 = x2,
                    Y2 = y2,
                    IndexJoueur = indexJoueur
                });

                MarquerPointsSurSegment(points, x1, y1, x2, y2, indexJoueur);
                return;
            }

            case "score":
            {
                if (!TryParseScoreDetails(details, out int indexJoueur, out int totalScore))
                {
                    return;
                }

                scores[indexJoueur] = totalScore;
                return;
            }
        }
    }

    private static void MarquerPointsSurSegment(List<PointSauvegarde> points, int x1, int y1, int x2, int y2, int indexJoueur)
    {
        int dx = Math.Sign(x2 - x1);
        int dy = Math.Sign(y2 - y1);
        int x = x1;
        int y = y1;

        while (true)
        {
            var point = points.FirstOrDefault(p => p.X == x && p.Y == y && p.IndexJoueur == indexJoueur);
            if (point is not null)
            {
                point.EstMarque = true;
            }

            if (x == x2 && y == y2)
            {
                break;
            }

            x += dx;
            y += dy;
        }
    }

    private static bool TryParsePointDetails(string details, out int indexJoueur, out int x, out int y)
    {
        indexJoueur = -1;
        x = -1;
        y = -1;

        if (!TryParseJoueurIndex(details, out indexJoueur))
        {
            return false;
        }

        return TryParseXY(details, out x, out y);
    }

    private static bool TryParseLigneDetails(string details, out int indexJoueur, out int x1, out int y1, out int x2, out int y2)
    {
        indexJoueur = -1;
        x1 = -1;
        y1 = -1;
        x2 = -1;
        y2 = -1;

        if (!TryParseJoueurIndex(details, out indexJoueur))
        {
            return false;
        }

        var match = Regex.Match(details, @"\((\d+),(\d+)\)->\((\d+),(\d+)\)");
        if (!match.Success)
        {
            return false;
        }

        x1 = Convert.ToInt32(match.Groups[1].Value);
        y1 = Convert.ToInt32(match.Groups[2].Value);
        x2 = Convert.ToInt32(match.Groups[3].Value);
        y2 = Convert.ToInt32(match.Groups[4].Value);
        return true;
    }

    private static bool TryParseScoreDetails(string details, out int indexJoueur, out int totalScore)
    {
        indexJoueur = -1;
        totalScore = 0;

        if (!TryParseJoueurIndex(details, out indexJoueur))
        {
            return false;
        }

        var match = Regex.Match(details, @"total=(\d+)");
        if (!match.Success)
        {
            return false;
        }

        totalScore = Convert.ToInt32(match.Groups[1].Value);
        return true;
    }

    private static bool TryParseJoueurIndex(string details, out int indexJoueur)
    {
        indexJoueur = -1;
        var match = Regex.Match(details, @"joueur=Joueur\s+(\d+)");
        if (!match.Success)
        {
            return false;
        }

        indexJoueur = Math.Max(0, Convert.ToInt32(match.Groups[1].Value) - 1);
        return true;
    }

    private static bool TryParseXY(string details, out int x, out int y)
    {
        x = -1;
        y = -1;

        var match = Regex.Match(details, @"x=(\d+);y=(\d+)");
        if (!match.Success)
        {
            return false;
        }

        x = Convert.ToInt32(match.Groups[1].Value);
        y = Convert.ToInt32(match.Groups[2].Value);
        return true;
    }

    public List<int> ChargerIdsJoueursPartie(int partieId)
    {
        var ids = new List<int>();

        if (partieId <= 0 || !Connexion.IsAvailable())
        {
            return ids;
        }

        using var connection = Connexion.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT joueur_id
            FROM partie_joueurs
            WHERE partie_id = @partieId
            ORDER BY ordre ASC";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("partieId", partieId);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            ids.Add(reader.GetInt32(0));
        }

        return ids;
    }

    public void MettreAJourJoueurTour(int partieId, int joueurId)
    {
        if (partieId <= 0 || joueurId <= 0 || !Connexion.IsAvailable())
        {
            return;
        }

        using var connection = Connexion.CreateConnection();
        connection.Open();

        const string sql = @"
            UPDATE parties
            SET joueur_tour_id = @joueurId
            WHERE id = @partieId";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("partieId", partieId);
        command.Parameters.AddWithValue("joueurId", joueurId);
        command.ExecuteNonQuery();
    }

    public List<PartieResume> ChargerParties()
    {
        var resultats = new List<PartieResume>();

        if (!Connexion.IsAvailable())
        {
            return resultats;
        }

        using var connection = Connexion.CreateConnection();
        connection.Open();

        const string sql = @"
            SELECT p.id, p.nom, p.date_parties, p.nb_joueurs, pl.taillex, pl.tailley, pl.nbmarquer
            FROM parties p
            JOIN plateaux pl ON pl.id = p.plateau_id
            ORDER BY p.date_parties DESC, p.id DESC";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            resultats.Add(new PartieResume
            {
                Id = reader.GetInt32(0),
                Nom = reader.GetString(1),
                DatePartie = reader.GetDateTime(2),
                NbJoueurs = reader.GetInt32(3),
                TailleX = reader.GetInt32(4),
                TailleY = reader.GetInt32(5),
                NbMarquer = reader.GetInt32(6)
            });
        }

        return resultats;
    }

    public int CreerPartie(string nomPartie, DateTime datePartie, int tailleX, int tailleY, int nbJoueurs, int nbMarquer)
    {
        if (!Connexion.IsAvailable())
        {
            return 0;
        }

        using var connection = Connexion.CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        const string insertPlateau = @"
            INSERT INTO plateaux(taillex, tailley, nbmarquer)
            VALUES (@tailleX, @tailleY, @nbMarquer)
            RETURNING id";

        using var cmdPlateau = new NpgsqlCommand(insertPlateau, connection, transaction);
        cmdPlateau.Parameters.AddWithValue("tailleX", tailleX);
        cmdPlateau.Parameters.AddWithValue("tailleY", tailleY);
        cmdPlateau.Parameters.AddWithValue("nbMarquer", nbMarquer);

        var plateauId = Convert.ToInt32(cmdPlateau.ExecuteScalar());

        const string insertPartie = @"
            INSERT INTO parties(nom, date_parties, plateau_id, nb_joueurs, joueur_tour_id)
            VALUES (@nom, @datePartie, @plateauId, @nbJoueurs, NULL)
            RETURNING id";

        using var cmdPartie = new NpgsqlCommand(insertPartie, connection, transaction);
        cmdPartie.Parameters.AddWithValue("nom", nomPartie);
        cmdPartie.Parameters.AddWithValue("datePartie", datePartie);
        cmdPartie.Parameters.AddWithValue("plateauId", plateauId);
        cmdPartie.Parameters.AddWithValue("nbJoueurs", nbJoueurs);

        var partieId = Convert.ToInt32(cmdPartie.ExecuteScalar());

        const string insertJoueur = @"
            INSERT INTO joueurs(nom, score)
            VALUES (@nom, 0)
            RETURNING id";

        const string insertPartieJoueur = @"
            INSERT INTO partie_joueurs(partie_id, joueur_id, ordre)
            VALUES (@partieId, @joueurId, @ordre)";

        int? premierJoueurId = null;

        for (int i = 0; i < nbJoueurs; i++)
        {
            using var cmdJoueur = new NpgsqlCommand(insertJoueur, connection, transaction);
            cmdJoueur.Parameters.AddWithValue("nom", $"Joueur {i + 1}");
            var joueurId = Convert.ToInt32(cmdJoueur.ExecuteScalar());

            if (!premierJoueurId.HasValue)
            {
                premierJoueurId = joueurId;
            }

            using var cmdPartieJoueur = new NpgsqlCommand(insertPartieJoueur, connection, transaction);
            cmdPartieJoueur.Parameters.AddWithValue("partieId", partieId);
            cmdPartieJoueur.Parameters.AddWithValue("joueurId", joueurId);
            cmdPartieJoueur.Parameters.AddWithValue("ordre", i + 1);
            cmdPartieJoueur.ExecuteNonQuery();
        }

        if (premierJoueurId.HasValue)
        {
            const string updateJoueurTour = @"
                UPDATE parties
                SET joueur_tour_id = @joueurTourId
                WHERE id = @partieId";

            using var cmdUpdateTour = new NpgsqlCommand(updateJoueurTour, connection, transaction);
            cmdUpdateTour.Parameters.AddWithValue("partieId", partieId);
            cmdUpdateTour.Parameters.AddWithValue("joueurTourId", premierJoueurId.Value);
            cmdUpdateTour.ExecuteNonQuery();
        }

        transaction.Commit();

        return partieId;
    }

    public void AjouterEvenement(int? partieId, string typeEvenement, string details)
    {
        if (!partieId.HasValue || partieId.Value <= 0 || !Connexion.IsAvailable())
        {
            return;
        }

        using var connection = Connexion.CreateConnection();
        connection.Open();

        const string sql = @"
            INSERT INTO evenements(partie_id, type_evenement, details)
            VALUES (@partieId, @type, @details)";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("partieId", partieId.Value);
        command.Parameters.AddWithValue("type", typeEvenement);
        command.Parameters.AddWithValue("details", details);
        command.ExecuteNonQuery();
    }
}
