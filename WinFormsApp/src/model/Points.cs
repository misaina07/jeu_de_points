namespace WinFormsApp.src.model;
public class Points
{
    private int id;
    private int x;
    private int y;
    private int valeur;

    // getters & setters
    public void setId(int id) { this.id = id; }
    public int getId() { return id; }
    public void setX(int x) { this.x = x; }
    public int getX() { return x; }
    public void setY(int y) { this.y = y; }
    public int getY() { return y; }
    public void setValeur(int valeur) { this.valeur = valeur; }
    public int getValeur() { return valeur; }

    // methodes

    // constructeurs
    public Points() { }
}