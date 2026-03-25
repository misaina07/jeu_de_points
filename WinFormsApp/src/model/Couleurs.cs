namespace WinFormsApp.src.model;

public class Couleurs
{
    private int id;
    private string nom = string.Empty;

    // getters & setters
    public void setId(int id) { this.id = id; }
    public int getId() { return id; }
    public void setNom(string nom) { this.nom = nom; }
    public string getNom() { return nom; }

    // methodes

    // constructeurs
    public Couleurs() { }
}
