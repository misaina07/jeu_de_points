namespace WinFormsApp.src.model;

public class Plateaux
{
    private int id;
    private int tailleX;
    private int tailleY;
    private List<Joueurs> joueurs = new List<Joueurs>();
    private List<Points> points = new List<Points>();
    private int nbMarquer;


    // getters & setters
    public void setId(int id) { this.id = id; }
    public int getId() { return id; }
    public void setTailleX(int tailleX) { this.tailleX = tailleX; }
    public int getTailleX() { return tailleX; }
    public void setTailleY(int tailleY) { this.tailleY = tailleY; }
    public int getTailleY() { return tailleY; }
    public void setNbMarquer(int nbMarquer) { this.nbMarquer = nbMarquer; }
    public int getNbMarquer() { return nbMarquer; }

    // methodes

    // constructeurs
    public Plateaux() { }
}