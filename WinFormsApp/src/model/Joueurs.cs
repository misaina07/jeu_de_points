namespace WinFormsApp.src.model;

public class Joueurs
{
    private int id;
    private string nom = string.Empty;
    private int idCouleur;
    private int score;


    // getters & setters
    public void setId(int id) { this.id = id; }
    public int getId() { return id; }
    public void setNom(string nom) { this.nom = nom; }
    public string getNom() { return nom; }
    public void setIdCouleur(int idCouleur) { this.idCouleur = idCouleur; }
    public int getIdCouleur() { return idCouleur; }
    public void setScore(int score) { this.score = score; }
    public int getScore() { return score; } 

    // methodes

    // constructeurs
    public Joueurs() { }
}