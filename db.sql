-- PostgreSQL
-- JeuPointDB

SELECT 'CREATE DATABASE "JeuPointDB"'
WHERE NOT EXISTS (
    SELECT 1
    FROM pg_database
    WHERE datname = 'JeuPointDB'
)\gexec

\c "JeuPointDB";

CREATE TABLE IF NOT EXISTS couleurs (
    id SERIAL PRIMARY KEY,
    nom VARCHAR(255) NOT NULL
);

CREATE TABLE IF NOT EXISTS joueurs (
    id SERIAL PRIMARY KEY,
    nom VARCHAR(255),
    couleur_id INTEGER REFERENCES couleurs(id),
    score INTEGER DEFAULT 0
);

CREATE TABLE IF NOT EXISTS points (
    id SERIAL PRIMARY KEY,
    x INTEGER,
    y INTEGER,
    valeur INTEGER
);

CREATE TABLE IF NOT EXISTS plateaux (
    id SERIAL PRIMARY KEY,
    tailleX INTEGER,
    tailleY INTEGER,
    nbMarquer INTEGER DEFAULT 3
);

CREATE TABLE IF NOT EXISTS parties (
    id SERIAL PRIMARY KEY,
    nom VARCHAR(255) NOT NULL,
    date_parties TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    plateau_id INTEGER REFERENCES plateaux(id),
    joueur_tour_id INTEGER REFERENCES joueurs(id),
    nb_joueurs INTEGER NOT NULL DEFAULT 2
);

CREATE TABLE IF NOT EXISTS partie_joueurs (
    partie_id INTEGER NOT NULL REFERENCES parties(id) ON DELETE CASCADE,
    joueur_id INTEGER NOT NULL REFERENCES joueurs(id) ON DELETE CASCADE,
    ordre INTEGER NOT NULL,
    PRIMARY KEY (partie_id, joueur_id),
    UNIQUE (partie_id, ordre)
);

CREATE TABLE IF NOT EXISTS evenements (
    id SERIAL PRIMARY KEY,
    partie_id INTEGER NOT NULL REFERENCES parties(id) ON DELETE CASCADE,
    date_evenement TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    type_evenement VARCHAR(100) NOT NULL,
    details TEXT
);

CREATE INDEX IF NOT EXISTS idx_evenements_partie_date ON evenements(partie_id, date_evenement);
CREATE INDEX IF NOT EXISTS idx_parties_date ON parties(date_parties);
CREATE INDEX IF NOT EXISTS idx_partie_joueurs_partie_ordre ON partie_joueurs(partie_id, ordre);

