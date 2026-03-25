# Languages & Base
- C# (WinForm)
- PostgreSQL

# Jeu
- dimension de la feuille donnee (ex: 9x9)
- charger partie
- vainqueur = joueur avec + pts

# Regles
- ligne de 5 points = 1pts
- Choix lors d'un tour de joueur :
    - utiliser canon 
        - Puissance 1 -> 9 
        (position tir proportionnel % nb points abscisse du plateaux , 
        ex : nb pts = 45 -> 9 en puissance et si puissance 5 -> 25 eme pts venant de la droite)
    - placer points
    - abandonner
- Chaque partie est sauvergarder et peuvent etre charger
- les traits ne peuvent pas se couper sauf si elles appartiennent au joueur et se coupe sur un/plusieur points des cases

# Utilisation 
- Controle puissance canon : touche clavier (ex: ctrl + 9 -> puissance 9)

