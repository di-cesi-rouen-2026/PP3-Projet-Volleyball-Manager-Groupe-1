\-- ============================================================
-- 1. CRÉATION DES TABLES
-- ============================================================

@"CREATE TABLE IF NOT EXISTS PARTIE (

&#x20;                                   ID INTEGER PRIMARY KEY AUTOINCREMENT,

&#x20;                                   Nom TEXT NOT NULL UNIQUE)STRICT;

&#x20;                               CREATE TABLE IF NOT EXISTS TOURNOI (

&#x20;                                   ID INTEGER PRIMARY KEY AUTOINCREMENT,

&#x20;                                   division TEXT NOT NULL,

&#x20;                                   id\_partie INTEGER NOT NULL,

&#x20;                                   FOREIGN KEY (id\_partie) REFERENCES PARTIE(id) ON DELETE CASCADE)STRICT;

&#x20;                               CREATE TABLE IF NOT EXISTS EQUIPE (

&#x20;                                   ID INTEGER PRIMARY KEY AUTOINCREMENT,

&#x20;                                   Nom\_Equipe TEXT NOT NULL,

&#x20;                                   ville\_origine TEXT,

&#x20;                                   est\_rival INTEGER DEFAULT 0)STRICT;

&#x20;                               CREATE TABLE IF NOT EXISTS JOUEUR (

&#x20;                                   ID INTEGER PRIMARY KEY AUTOINCREMENT,

&#x20;                                   Nom\_Joueur TEXT NOT NULL,

&#x20;                                   Prenom\_Joueur TEXT NOT NULL,

&#x20;                                   Sexe INTEGER NOT NULL,

&#x20;                                   Portrait TEXT NOT NULL,

&#x20;                                   Attaque INTEGER DEFAULT 50,

&#x20;                                   Defense INTEGER DEFAULT 50,

&#x20;                                   Passe INTEGER DEFAULT 50,

&#x20;                                   Energie INTEGER DEFAULT 100,

&#x20;                                   Blessure INTEGER DEFAULT 0,

&#x20;                                   Prix REAL,

&#x20;                                   Note REAL,

&#x20;                                   id\_equipe INTEGER NULL,

&#x20;                                   FOREIGN KEY (id\_equipe) REFERENCES EQUIPE(id) ON DELETE SET NULL,

&#x20;                                   UNIQUE (Nom\_Joueur,Prenom\_Joueur))STRICT;

&#x20;                               CREATE TABLE IF NOT EXISTS COACH (

&#x20;                                   ID INTEGER PRIMARY KEY AUTOINCREMENT,

&#x20;                                   Nom\_Coach TEXT NOT NULL,

&#x20;                                   Prenom\_Coach TEXT NOT NULL,

&#x20;                                   boost\_attaque INTEGER DEFAULT 0,

&#x20;                                   boost\_defense INTEGER DEFAULT 0,

&#x20;                                   boost\_passe INTEGER DEFAULT 0,

&#x20;                                   prix REAL,

&#x20;                                   id\_equipe INTEGER NULL,

&#x20;                                   FOREIGN KEY (id\_equipe) REFERENCES EQUIPE(id) ON DELETE SET NULL,

&#x20;                                   UNIQUE (Nom\_Coach,Prenom\_Coach))STRICT;

&#x20;                               CREATE TABLE IF NOT EXISTS MATCH (

&#x20;                                   ID INTEGER PRIMARY KEY AUTOINCREMENT,

&#x20;                                   date\_match TEXT NOT NULL,

&#x20;                                   score\_equipe1 INTEGER DEFAULT 0,

&#x20;                                   score\_equipe2 INTEGER DEFAULT 0,

&#x20;                                   vainqueur TEXT NULL,

&#x20;                                   perdant TEXT NULL,

&#x20;                                   id\_tournoi INTEGER NOT NULL,

&#x20;                                   id\_equipe\_domicile INTEGER NOT NULL,

&#x20;                                   id\_equipe\_exterieur INTEGER NOT NULL,

&#x20;                                   FOREIGN KEY (id\_tournoi) REFERENCES TOURNOI(id) ON DELETE CASCADE,

&#x20;                                   FOREIGN KEY (id\_equipe\_domicile) REFERENCES EQUIPE(id),

&#x20;                                   FOREIGN KEY (id\_equipe\_exterieur) REFERENCES EQUIPE(id))STRICT;"

\-- ============================================================
-- 2. INSERTION DE DONNÉES TEST
-- ============================================================



&#x20;           @"

&#x20;           INSERT OR IGNORE INTO EQUIPE (Nom\_Equipe, ville\_origine, est\_rival) VALUES

&#x20;               ('Volley Rouen', 'Rouen', 0),

&#x20;               ('Le Havre Club', 'Le Havre', 1),

&#x20;               ('Big Quevilly', 'Petit-Quevilly', 0),

&#x20;               ('Évreux VC', 'Évreux', 0);

&#x20;           INSERT OR IGNORE INTO COACH (Nom\_Coach, Prenom\_Coach, boost\_attaque, boost\_defense, boost\_passe, prix, id\_equipe) VALUES

&#x20;               ('Dupont', 'Michel', 5, 2, 3, 15000.00, 1),

&#x20;               ('Le Gall', 'Antoine', 3, 6, 2, 18000.00, 2),

&#x20;               ('Benali', 'Youssef', 4, 4, 5, 20000.00, 3),

&#x20;               ('Moreau', 'Jean-Paul', 2, 3, 4, 12000.00, 4);

&#x20;           INSERT OR IGNORE INTO JOUEUR (Nom\_Joueur, Prenom\_Joueur, Sexe, Portrait, Attaque, Defense, Passe, Energie, Blessure, Prix, Note, id\_equipe) VALUES

&#x20;           -- FC Rouen (7 joueurs)

&#x20;               ('Martin', 'Lucas',         0, 'Personnages/Perso\_H (1).png', 78, 45, 70, 100, 0, 45000.00, 7.5, 1),

&#x20;               ('Bernard', 'Thomas',       0, 'Personnages/Perso\_H (2).png', 50, 82, 60, 100, 0, 50000.00, 7.8, 1),

&#x20;               ('Petit', 'Hugo',           0, 'Personnages/Perso\_H (3).png', 85, 30, 65, 100, 0, 60000.00, 8.1, 1),

&#x20;               ('Robert', 'Alexandre',     0, 'Personnages/Perso\_H (4).png', 40, 79, 72, 100, 0, 42000.00, 7.2, 1),

&#x20;               ('Richard', 'Maxime',       0, 'Personnages/Perso\_H (5).png', 65, 68, 84, 100, 0, 55000.00, 8.0, 1),

&#x20;               ('Durand', 'Enzo',          0, 'Personnages/Perso\_H (6).png', 72, 55, 78, 100, 0, 48000.00, 7.4, 1),

&#x20;               ('Dubois', 'Gabriel',       0, 'Personnages/Perso\_H (7).png', 30, 85, 50, 100, 0, 52000.00, 7.6, 1),

&#x20;           -- Le Havre AC (7 joueurs)

&#x20;               ('Morel', 'Mathis',         0, 'Personnages/Perso\_H (8).png', 88, 35, 75, 100, 0, 75000.00, 8.4, 2),

&#x20;               ('Laurent', 'Clément',      0, 'Personnages/Perso\_H (9).png', 45, 84, 68, 100, 0, 58000.00, 7.9, 2),

&#x20;               ('Simon', 'Léo',            0, 'Personnages/Perso\_H (10).png', 70, 70, 80, 100, 0, 62000.00, 8.0, 2),

&#x20;               ('Michel', 'Julien',        0, 'Personnages/Perso\_H (11).png', 82, 40, 62, 100, 0, 54000.00, 7.7, 2),

&#x20;               ('Lefebvre', 'Nathan',      0, 'Personnages/Perso\_H (12).png', 35, 80, 55, 100, 0, 46000.00, 7.3, 2),

&#x20;               ('Leroy', 'Romain',         0, 'Personnages/Perso\_H (13).png', 68, 62, 85, 100, 0, 61000.00, 8.2, 2),

&#x20;               ('Roux', 'Antoine',         0, 'Personnages/Perso\_H (14).png', 75, 50, 72, 100, 0, 50000.00, 7.5, 2),   

&#x20;           -- US Quevilly (6 joueurs)

&#x20;               ('David', 'Florian',        0, 'Personnages/Perso\_H (15).png', 74, 48, 69, 100, 0, 38000.00, 7.1, 3),

&#x20;               ('Bertrand', 'Alexis',      0, 'Personnages/Perso\_H (16).png', 42, 76, 64, 100, 0, 40000.00, 7.3, 3),

&#x20;               ('Fournier', 'Valentin',    0, 'Personnages/Perso\_H (17).png', 60, 65, 77, 100, 0, 41000.00, 7.2, 3),

&#x20;               ('Girard', 'Arthur',        0, 'Personnages/Perso\_H (18).png', 79, 32, 61, 100, 0, 43000.00, 7.4, 3),

&#x20;               ('Bonnet', 'Louis',         0, 'Personnages/Perso\_H (19).png', 38, 78, 58, 100, 0, 39000.00, 7.0, 3),

&#x20;               ('Dupuis', 'Raphaël',       0, 'Personnages/Perso\_H (20).png', 66, 60, 73, 100, 0, 42000.00, 7.3, 3),

&#x20;           -- Évreux FC (6 joueurs)

&#x20;               ('Fontaine', 'Sébastien',   0, 'Personnages/Perso\_H (21).png', 71, 52, 67, 100, 0, 35000.00, 6.9, 4),

&#x20;               ('Chevalier', 'Benjamin',   0, 'Personnages/Perso\_H (22).png', 40, 75, 61, 100, 0, 37000.00, 7.1, 4),

&#x20;               ('Robin', 'Nicolas',        0, 'Personnages/Perso\_H (23).png', 63, 64, 75, 100, 0, 39000.00, 7.2, 4),

&#x20;               ('Masson', 'Paul',          0, 'Personnages/Perso\_H (24).png', 77, 30, 60, 100, 0, 41000.00, 7.3, 4),

&#x20;               ('Sanchez', 'David',        0, 'Personnages/Perso\_H (25).png', 35, 77, 52, 100, 0, 36000.00, 6.8, 4),

&#x20;               ('Gérard', 'Mathieu',       0, 'Personnages/Perso\_H (26).png', 68, 58, 70, 100, 0, 38000.00, 7.0, 4),

&#x20;           -- Agents Libres

&#x20;               ('Mercier', 'Adrien',       0, 'Personnages/Perso\_H (27).png', 81, 42, 79, 100, 0, NULL, NULL, NULL),

&#x20;               ('Blanc', 'Kevin',          0, 'Personnages/Perso\_H (28).png', 48, 81, 63, 100, 0, NULL, NULL, NULL),

&#x20;               ('Guerin', 'Théo',          0, 'Personnages/Perso\_H (29).png', 73, 50, 71, 100, 0, NULL, NULL, NULL),

&#x20;               ('Boyer', 'Kilian',         0, 'Personnages/Perso\_H (30).png', 62, 66, 76, 100, 0, NULL, NULL, NULL),

&#x20;               ('Ellis', 'Jordan ',        0, 'Personnages/Perso\_H (31).png', 50, 50, 50, 100, 0, NULL, NULL, NULL),

&#x20;               ('Thompson', 'Avery',       0, 'Personnages/Perso\_H (32).png', 55, 45, 60, 100, 0, NULL, NULL, NULL),

&#x20;               ('Morgan',  'Riley',        0, 'Personnages/Perso\_H (33).png', 48, 52, 47, 100, 0, NULL, NULL, NULL),

&#x20;               ('Parker',  'Casey',        0, 'Personnages/Perso\_H (34).png', 60, 40, 55, 100, 0, NULL, NULL, NULL),

&#x20;               ('Philippes',  'Alex',      0, 'Personnages/Perso\_H (35).png', 52, 48, 53, 100, 0, NULL, NULL, NULL),

&#x20;               ('Reed',  'Taylor',         0, 'Personnages/Perso\_H (36).png', 62, 51, 49, 100, 0, NULL, NULL, NULL),

&#x20;               ('Pellet',  'Jules',        0, 'Personnages/Perso\_H (37).png', 57, 43, 77, 100, 0, NULL, NULL, NULL),

&#x20;               ('Omar',  'Mohammed',       0, 'Personnages/Perso\_H (38).png', 82, 65, 78, 100, 0, NULL, NULL, NULL),

&#x20;               ('Hussenet',  'Thierry',    0, 'Personnages/Perso\_H (39).png', 51, 59, 59, 100, 0, NULL, NULL, NULL),

&#x20;               ('Turblin', 'Flavien',      0, 'Personnages/Perso\_H (40).png', 68, 62, 43, 100, 0, NULL, NULL, NULL),

&#x20;               ('Pepin', 'Jeremy',         0, 'Personnages/Perso\_H (41).png', 46, 59, 63, 100, 0, NULL, NULL, NULL),

&#x20;               ('Granez', 'Luc',           0, 'Personnages/Perso\_H (42).png', 39, 59, 58, 100, 0, NULL, NULL, NULL),

&#x20;               ('DuGalles', 'Jean',        0, 'Personnages/Perso\_H (43).png', 50, 50, 51, 100, 0, NULL, NULL, NULL),

&#x20;               ('Corti', 'Killian',        0, 'Personnages/Perso\_H (44).png', 75, 73, 70, 100, 0, NULL, NULL, NULL),

&#x20;               ('Duriff', 'Sylvain',       0, 'Personnages/Perso\_H (45).png', 100, 100, 100, 100, 0, NULL, NULL, NULL),

&#x20;               ('Strondle', 'Valerie',     0, 'Personnages/Perso\_H (46).png', 60, 40, 55, 100, 0, NULL, NULL, NULL),

&#x20;               ('Worcestershire', 'Mike',  0, 'Personnages/Perso\_H (47).png', 52, 70, 53, 100, 0, NULL, NULL, NULL),

&#x20;               ('Mendez', 'Jesus',         0, 'Personnages/Perso\_H (48).png', 59, 81, 68, 100, 0, NULL, NULL, NULL),

&#x20;               ('Ricket', 'Billy',         0, 'Personnages/Perso\_H (49).png', 57, 43, 58, 100, 0, NULL, NULL, NULL),

&#x20;               ('Chreti', 'Eric',          0, 'Personnages/Perso\_H (50).png', 61, 55, 54, 100, 0, NULL, NULL, NULL),

&#x20;               ('Reboux', 'Manuel',        0, 'Personnages/Perso\_H (51).png', 53, 58, 69, 100, 0, NULL, NULL, NULL),



&#x20;               ('Dupont', 'Marie',         1, 'Personnages/Perso\_F (1).png', 57, 43, 58, 100, 0, NULL, NULL, NULL),

&#x20;               ('Martin', 'Claire',        1, 'Personnages/Perso\_F (2).png', 48, 58, 58, 100, 0, NULL, NULL, NULL),

&#x20;               ('Bernard', 'Sophie',       1, 'Personnages/Perso\_F (3).png', 50, 51, 52, 100, 0, NULL, NULL, NULL),

&#x20;               ('Lefevre', 'Élise',        1, 'Personnages/Perso\_F (4).png', 58, 49, 60, 100, 0, NULL, NULL, NULL),

&#x20;               ('Moreau', 'Julie',         1, 'Personnages/Perso\_F (5).png', 55, 55, 56, 100, 0, NULL, NULL, NULL),

&#x20;               ('Petit', 'Camille',        1, 'Personnages/Perso\_F (6).png', 57, 80, 71, 100, 0, NULL, NULL, NULL),

&#x20;               ('Durand', 'Amélie',        1, 'Personnages/Perso\_F (7).png', 70, 58, 64, 100, 0, NULL, NULL, NULL),

&#x20;               ('Laurent', 'Hélène',       1, 'Personnages/Perso\_F (8).png', 39, 43, 48, 100, 0, NULL, NULL, NULL),

&#x20;               ('Roux', 'Nathalie',        1, 'Personnages/Perso\_F (9).png', 56, 58, 61, 100, 0, NULL, NULL, NULL),

&#x20;               ('Giraud', 'Françoise',     1, 'Personnages/Perso\_F (10).png', 60, 55, 49, 100, 0, NULL, NULL, NULL),

&#x20;               ('Dubois', 'Louise',        1, 'Personnages/Perso\_F (11).png', 51, 56, 68, 100, 0, NULL, NULL, NULL),

&#x20;               ('Lemoine', 'Charlotte',    1, 'Personnages/Perso\_F (12).png', 57, 56, 52, 100, 0, NULL, NULL, NULL),

&#x20;               ('Michel', 'Mathilde',      1, 'Personnages/Perso\_F (13).png', 49, 62, 53, 100, 0, NULL, NULL, NULL),

&#x20;               ('Benoit', 'Amandine',      1, 'Personnages/Perso\_F (14).png', 53, 52, 50, 100, 0, NULL, NULL, NULL),

&#x20;               ('Renard', 'Catherine',     1, 'Personnages/Perso\_F (15).png', 75, 38, 61, 100, 0, NULL, NULL, NULL),

&#x20;               ('Faure',  'Anne',          1, 'Personnages/Perso\_F (16).png', 66, 55, 44, 100, 0, NULL, NULL, NULL),

&#x20;               ('Garnier', 'Émilie',       1, 'Personnages/Perso\_F (17).png', 46, 51, 49, 100, 0, NULL, NULL, NULL),

&#x20;               ('Garcia', 'Sofia',         1, 'Personnages/Perso\_F (18).png', 61, 64, 70, 100, 0, NULL, NULL, NULL),

&#x20;               ('Lopez',  'Isabella',      1, 'Personnages/Perso\_F (19).png', 48, 43, 58, 100, 0, NULL, NULL, NULL),

&#x20;               ('Martinez', 'Ana',         1, 'Personnages/Perso\_F (20).png', 68, 77, 62, 100, 0, NULL, NULL, NULL),

&#x20;               ('Smith', 'María',          1, 'Personnages/Perso\_F (21).png', 57, 57, 58, 100, 0, NULL, NULL, NULL),

&#x20;               ('Jones', 'Olivia',         1, 'Personnages/Perso\_F (22).png', 59, 51, 53, 100, 0, NULL, NULL, NULL),

&#x20;               ('Taylor', 'Emma',          1, 'Personnages/Perso\_F (23).png', 50, 57, 61, 100, 0, NULL, NULL, NULL),

&#x20;               ('Schmidt', 'Anna',         1, 'Personnages/Perso\_F (24).png', 57, 80, 58, 100, 0, NULL, NULL, NULL),

&#x20;               ('Fischer', 'Lena',         1, 'Personnages/Perso\_F (25).png', 56, 48, 67, 100, 0, NULL, NULL, NULL);"

