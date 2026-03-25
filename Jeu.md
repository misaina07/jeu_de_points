# Lancement partie
- choix nouvelle partie :
    - choix nbre de joueur
    - nom partie
    - btn lancer

- charger partie :
    - selectionner partie
    - btn charger

# Jeu
- Premier joueur commence (si nouvelle partie)
- A chaque tour , un option s'ouvre :
    - placer un point (rayon : 0.45 par rapport au bord des cases) 
    - lancer canon et la le joueur doit lancer canon
    - abandonner partie
- Apres tour un joueur , tour du joueur suivant (ex: Joueur 1 -> Joueur 2)

# Score joueur
- si points d'un joueur est aligner (apres avoir placer un point) avec nbre de points aligner egale a celle de nbMarquer de plateau, alors score du joueur +1 
- Regler pour marquer:
    - aligner verticale ou horizontale
    - aligner diagonale
- les points marquer doivent etre dessiner en trait
NB: si un joueur peut marquer (suit condition avant) mais le trait coupe un trait (deja marquer d'un autre joueur) cela n'est pas reconnu comme marquer

# Canon
Controle avec clavier
- Haut et bas : deplacement y
- Ctrl + chiffre (ex: ctrl + 5):
    - chiffre (1 -> 9) : puissance
    - position en x par rapport place canon joueur depend de tailleX du plateau :
        - ex: 
            - place canon droite 
            - tailleX = 20
            - puissance = 7
                9 -> 20
                7 -> ?
                (produits en croix)
                = 15.55
            donc position en x et de 15 venant de la droite
        NB : si position en x apres rapport est decimal en prend seulement la partie entiere
            ex: 18.99 donc c'est 18
- si un joueur lance un canon et que cela touche un point d'un adversaire (points pas marquer) 
alors cette point s'efface

# fin du jeu 
- Un joueur abandonne
- plateau plein (recourvert en integrale par des points)
- Vainqueur : joueur avec plus de score

# affichage
- ajoute affichage des score de chaque joueur dans jeu.cs

# base
- creer connexion.cs :
    PostgreSQL
    - user : postgres
    - mdp : postgres
    - db : JeuPointDB
- enregitre dans base chaque evenemment (ex: placer points , effacement points , score ...)
- ajoute necessaire dans mon db.sql si il faut




