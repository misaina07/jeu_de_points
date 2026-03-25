namespace WinFormsApp.src.model;

public class Parties
{
    private int id;
    private string nom = string.Empty;
    private DateTime dateParties;
    private Plateaux Plateau = new Plateaux();
    private Joueurs JoueurTour = new Joueurs();


    // getters & setters
    public void setId(int id) { this.id = id; }
    public int getId() { return id; }
    public void setNom(string nom) { this.nom = nom; }
    public string getNom() { return nom; }
    public void setDateParties(DateTime dateParties) { this.dateParties = dateParties; }
    public DateTime getDateParties() { return dateParties; }
    public void setPlateau(Plateaux Plateau) { this.Plateau = Plateau; }
    public Plateaux getPlateau() { return Plateau; }
    public void setJoueurTour(Joueurs JoueurTour) { this.JoueurTour = JoueurTour; }
    public Joueurs getJoueurTour() { return JoueurTour; }


    // methodes

    // constructeurs
    public Parties() { }
}