using JeuxVolley;
using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;
using System.Windows.Input;
using System.Xml;


public class DatabaseClass
{
    public static SqliteConnection databaseConnection = new SqliteConnection("DataSource=DatabaseVolleyballManager.db");


    public static void CreateDatabase()
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @"CREATE TABLE IF NOT EXISTS PARTIE (
                                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Nom TEXT NOT NULL UNIQUE)STRICT;
                                CREATE TABLE IF NOT EXISTS TOURNOI (
                                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                                    division TEXT NOT NULL,
                                    id_partie INTEGER NOT NULL,
                                    FOREIGN KEY (id_partie) REFERENCES PARTIE(id) ON DELETE CASCADE)STRICT;
                                CREATE TABLE IF NOT EXISTS EQUIPE (
                                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Nom_Equipe TEXT NOT NULL,
                                    ville_origine TEXT,
                                    est_rival INTEGER DEFAULT 0)STRICT;
                                CREATE TABLE IF NOT EXISTS JOUEUR (
                                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Nom_Joueur TEXT NOT NULL,
                                    Prenom_Joueur TEXT NOT NULL,
                                    Sexe INTEGER NOT NULL,
                                    Portrait TEXT NOT NULL,
                                    Attaque INTEGER DEFAULT 50,
                                    Defense INTEGER DEFAULT 50,
                                    Passe INTEGER DEFAULT 50,
                                    Energie INTEGER DEFAULT 100,
                                    Blessure INTEGER DEFAULT 0,
                                    Prix REAL,
                                    Note REAL,
                                    id_equipe INTEGER NULL,
                                    FOREIGN KEY (id_equipe) REFERENCES EQUIPE(id) ON DELETE SET NULL,
                                    UNIQUE (Nom_Joueur,Prenom_Joueur))STRICT;
                                CREATE TABLE IF NOT EXISTS COACH (
                                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Nom_Coach TEXT NOT NULL,
                                    Prenom_Coach TEXT NOT NULL,
                                    boost_attaque INTEGER DEFAULT 0,
                                    boost_defense INTEGER DEFAULT 0,
                                    boost_passe INTEGER DEFAULT 0,
                                    prix REAL,
                                    id_equipe INTEGER NULL,
                                    FOREIGN KEY (id_equipe) REFERENCES EQUIPE(id) ON DELETE SET NULL,
                                    UNIQUE (Nom_Coach,Prenom_Coach))STRICT;
                                CREATE TABLE IF NOT EXISTS MATCH (
                                    ID INTEGER PRIMARY KEY AUTOINCREMENT,
                                    date_match TEXT NOT NULL,
                                    score_equipe1 INTEGER DEFAULT 0,
                                    score_equipe2 INTEGER DEFAULT 0,
                                    vainqueur TEXT NULL,
                                    perdant TEXT NULL,
                                    id_tournoi INTEGER NOT NULL,
                                    id_equipe_domicile INTEGER NOT NULL,
                                    id_equipe_exterieur INTEGER NOT NULL,
                                    FOREIGN KEY (id_tournoi) REFERENCES TOURNOI(id) ON DELETE CASCADE,
                                    FOREIGN KEY (id_equipe_domicile) REFERENCES EQUIPE(id),
                                    FOREIGN KEY (id_equipe_exterieur) REFERENCES EQUIPE(id))STRICT;";
        tableCmd.ExecuteNonQuery();
        databaseConnection.Close();
        InsertStartingValuesIntoDatabase();
    }

    // Portraits personnages sont au chemin du type : 'Personnages/Perso_H (1).png'
    public static void InsertStartingValuesIntoDatabase() 
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @"
            INSERT OR IGNORE INTO EQUIPE (Nom_Equipe, ville_origine, est_rival) VALUES
                ('Volley Rouen', 'Rouen', 0),
                ('Le Havre Club', 'Le Havre', 1),
                ('Big Quevilly', 'Petit-Quevilly', 0),
                ('Évreux VC', 'Évreux', 0);
            INSERT OR IGNORE INTO COACH (Nom_Coach, Prenom_Coach, boost_attaque, boost_defense, boost_passe, prix, id_equipe) VALUES
                ('Dupont', 'Michel', 5, 2, 3, 15000.00, 1),
                ('Le Gall', 'Antoine', 3, 6, 2, 18000.00, 2),
                ('Benali', 'Youssef', 4, 4, 5, 20000.00, 3),
                ('Moreau', 'Jean-Paul', 2, 3, 4, 12000.00, 4);
            INSERT OR IGNORE INTO JOUEUR (Nom_Joueur, Prenom_Joueur, Sexe, Portrait, Attaque, Defense, Passe, Energie, Blessure, Prix, Note, id_equipe) VALUES
            -- FC Rouen (7 joueurs)
                ('Martin', 'Lucas',         0, 'Personnages/Perso_H (1).png', 78, 45, 70, 100, 0, 45000.00, 7.5, 1),
                ('Bernard', 'Thomas',       0, 'Personnages/Perso_H (2).png', 50, 82, 60, 100, 0, 50000.00, 7.8, 1),
                ('Petit', 'Hugo',           0, 'Personnages/Perso_H (3).png', 85, 30, 65, 100, 0, 60000.00, 8.1, 1),
                ('Robert', 'Alexandre',     0, 'Personnages/Perso_H (4).png', 40, 79, 72, 100, 0, 42000.00, 7.2, 1),
                ('Richard', 'Maxime',       0, 'Personnages/Perso_H (5).png', 65, 68, 84, 100, 0, 55000.00, 8.0, 1),
                ('Durand', 'Enzo',          0, 'Personnages/Perso_H (6).png', 72, 55, 78, 100, 0, 48000.00, 7.4, 1),
                ('Dubois', 'Gabriel',       0, 'Personnages/Perso_H (7).png', 30, 85, 50, 100, 0, 52000.00, 7.6, 1),
            -- Le Havre AC (7 joueurs)
                ('Morel', 'Mathis',         0, 'Personnages/Perso_H (8).png', 88, 35, 75, 100, 0, 75000.00, 8.4, 2),
                ('Laurent', 'Clément',      0, 'Personnages/Perso_H (9).png', 45, 84, 68, 100, 0, 58000.00, 7.9, 2),
                ('Simon', 'Léo',            0, 'Personnages/Perso_H (10).png', 70, 70, 80, 100, 0, 62000.00, 8.0, 2),
                ('Michel', 'Julien',        0, 'Personnages/Perso_H (11).png', 82, 40, 62, 100, 0, 54000.00, 7.7, 2),
                ('Lefebvre', 'Nathan',      0, 'Personnages/Perso_H (12).png', 35, 80, 55, 100, 0, 46000.00, 7.3, 2),
                ('Leroy', 'Romain',         0, 'Personnages/Perso_H (13).png', 68, 62, 85, 100, 0, 61000.00, 8.2, 2),
                ('Roux', 'Antoine',         0, 'Personnages/Perso_H (14).png', 75, 50, 72, 100, 0, 50000.00, 7.5, 2),   
            -- US Quevilly (6 joueurs)
                ('David', 'Florian',        0, 'Personnages/Perso_H (15).png', 74, 48, 69, 100, 0, 38000.00, 7.1, 3),
                ('Bertrand', 'Alexis',      0, 'Personnages/Perso_H (16).png', 42, 76, 64, 100, 0, 40000.00, 7.3, 3),
                ('Fournier', 'Valentin',    0, 'Personnages/Perso_H (17).png', 60, 65, 77, 100, 0, 41000.00, 7.2, 3),
                ('Girard', 'Arthur',        0, 'Personnages/Perso_H (18).png', 79, 32, 61, 100, 0, 43000.00, 7.4, 3),
                ('Bonnet', 'Louis',         0, 'Personnages/Perso_H (19).png', 38, 78, 58, 100, 0, 39000.00, 7.0, 3),
                ('Dupuis', 'Raphaël',       0, 'Personnages/Perso_H (20).png', 66, 60, 73, 100, 0, 42000.00, 7.3, 3),
            -- Évreux FC (6 joueurs)
                ('Fontaine', 'Sébastien',   0, 'Personnages/Perso_H (21).png', 71, 52, 67, 100, 0, 35000.00, 6.9, 4),
                ('Chevalier', 'Benjamin',   0, 'Personnages/Perso_H (22).png', 40, 75, 61, 100, 0, 37000.00, 7.1, 4),
                ('Robin', 'Nicolas',        0, 'Personnages/Perso_H (23).png', 63, 64, 75, 100, 0, 39000.00, 7.2, 4),
                ('Masson', 'Paul',          0, 'Personnages/Perso_H (24).png', 77, 30, 60, 100, 0, 41000.00, 7.3, 4),
                ('Sanchez', 'David',        0, 'Personnages/Perso_H (25).png', 35, 77, 52, 100, 0, 36000.00, 6.8, 4),
                ('Gérard', 'Mathieu',       0, 'Personnages/Perso_H (26).png', 68, 58, 70, 100, 0, 38000.00, 7.0, 4),
            -- Agents Libres
                ('Mercier', 'Adrien',       0, 'Personnages/Perso_H (27).png', 81, 42, 79, 100, 0, NULL, NULL, NULL),
                ('Blanc', 'Kevin',          0, 'Personnages/Perso_H (28).png', 48, 81, 63, 100, 0, NULL, NULL, NULL),
                ('Guerin', 'Théo',          0, 'Personnages/Perso_H (29).png', 73, 50, 71, 100, 0, NULL, NULL, NULL),
                ('Boyer', 'Kilian',         0, 'Personnages/Perso_H (30).png', 62, 66, 76, 100, 0, NULL, NULL, NULL),
                ('Ellis', 'Jordan ',        0, 'Personnages/Perso_H (31).png', 50, 50, 50, 100, 0, NULL, NULL, NULL),
                ('Thompson', 'Avery',       0, 'Personnages/Perso_H (32).png', 55, 45, 60, 100, 0, NULL, NULL, NULL),
                ('Morgan',  'Riley',        0, 'Personnages/Perso_H (33).png', 48, 52, 47, 100, 0, NULL, NULL, NULL),
                ('Parker',  'Casey',        0, 'Personnages/Perso_H (34).png', 60, 40, 55, 100, 0, NULL, NULL, NULL),
                ('Philippes',  'Alex',      0, 'Personnages/Perso_H (35).png', 52, 48, 53, 100, 0, NULL, NULL, NULL),
                ('Reed',  'Taylor',         0, 'Personnages/Perso_H (36).png', 62, 51, 49, 100, 0, NULL, NULL, NULL),
                ('Pellet',  'Jules',        0, 'Personnages/Perso_H (37).png', 57, 43, 77, 100, 0, NULL, NULL, NULL),
                ('Omar',  'Mohammed',       0, 'Personnages/Perso_H (38).png', 82, 65, 78, 100, 0, NULL, NULL, NULL),
                ('Hussenet',  'Thierry',    0, 'Personnages/Perso_H (39).png', 51, 59, 59, 100, 0, NULL, NULL, NULL),
                ('Turblin', 'Flavien',      0, 'Personnages/Perso_H (40).png', 68, 62, 43, 100, 0, NULL, NULL, NULL),
                ('Pepin', 'Jeremy',         0, 'Personnages/Perso_H (41).png', 46, 59, 63, 100, 0, NULL, NULL, NULL),
                ('Granez', 'Luc',           0, 'Personnages/Perso_H (42).png', 39, 59, 58, 100, 0, NULL, NULL, NULL),
                ('DuGalles', 'Jean',        0, 'Personnages/Perso_H (43).png', 50, 50, 51, 100, 0, NULL, NULL, NULL),
                ('Corti', 'Killian',        0, 'Personnages/Perso_H (44).png', 75, 73, 70, 100, 0, NULL, NULL, NULL),
                ('Duriff', 'Sylvain',       0, 'Personnages/Perso_H (45).png', 100, 100, 100, 100, 0, NULL, NULL, NULL),
                ('Strondle', 'Valerie',     0, 'Personnages/Perso_H (46).png', 60, 40, 55, 100, 0, NULL, NULL, NULL),
                ('Worcestershire', 'Mike',  0, 'Personnages/Perso_H (47).png', 52, 70, 53, 100, 0, NULL, NULL, NULL),
                ('Mendez', 'Jesus',         0, 'Personnages/Perso_H (48).png', 59, 81, 68, 100, 0, NULL, NULL, NULL),
                ('Ricket', 'Billy',         0, 'Personnages/Perso_H (49).png', 57, 43, 58, 100, 0, NULL, NULL, NULL),
                ('Chreti', 'Eric',          0, 'Personnages/Perso_H (50).png', 61, 55, 54, 100, 0, NULL, NULL, NULL),
                ('Reboux', 'Manuel',        0, 'Personnages/Perso_H (51).png', 53, 58, 69, 100, 0, NULL, NULL, NULL),

                ('Dupont', 'Marie',         1, 'Personnages/Perso_F (1).png', 57, 43, 58, 100, 0, NULL, NULL, NULL),
                ('Martin', 'Claire',        1, 'Personnages/Perso_F (2).png', 48, 58, 58, 100, 0, NULL, NULL, NULL),
                ('Bernard', 'Sophie',       1, 'Personnages/Perso_F (3).png', 50, 51, 52, 100, 0, NULL, NULL, NULL),
                ('Lefevre', 'Élise',        1, 'Personnages/Perso_F (4).png', 58, 49, 60, 100, 0, NULL, NULL, NULL),
                ('Moreau', 'Julie',         1, 'Personnages/Perso_F (5).png', 55, 55, 56, 100, 0, NULL, NULL, NULL),
                ('Petit', 'Camille',        1, 'Personnages/Perso_F (6).png', 57, 80, 71, 100, 0, NULL, NULL, NULL),
                ('Durand', 'Amélie',        1, 'Personnages/Perso_F (7).png', 70, 58, 64, 100, 0, NULL, NULL, NULL),
                ('Laurent', 'Hélène',       1, 'Personnages/Perso_F (8).png', 39, 43, 48, 100, 0, NULL, NULL, NULL),
                ('Roux', 'Nathalie',        1, 'Personnages/Perso_F (9).png', 56, 58, 61, 100, 0, NULL, NULL, NULL),
                ('Giraud', 'Françoise',     1, 'Personnages/Perso_F (10).png', 60, 55, 49, 100, 0, NULL, NULL, NULL),
                ('Dubois', 'Louise',        1, 'Personnages/Perso_F (11).png', 51, 56, 68, 100, 0, NULL, NULL, NULL),
                ('Lemoine', 'Charlotte',    1, 'Personnages/Perso_F (12).png', 57, 56, 52, 100, 0, NULL, NULL, NULL),
                ('Michel', 'Mathilde',      1, 'Personnages/Perso_F (13).png', 49, 62, 53, 100, 0, NULL, NULL, NULL),
                ('Benoit', 'Amandine',      1, 'Personnages/Perso_F (14).png', 53, 52, 50, 100, 0, NULL, NULL, NULL),
                ('Renard', 'Catherine',     1, 'Personnages/Perso_F (15).png', 75, 38, 61, 100, 0, NULL, NULL, NULL),
                ('Faure',  'Anne',          1, 'Personnages/Perso_F (16).png', 66, 55, 44, 100, 0, NULL, NULL, NULL),
                ('Garnier', 'Émilie',       1, 'Personnages/Perso_F (17).png', 46, 51, 49, 100, 0, NULL, NULL, NULL),
                ('Garcia', 'Sofia',         1, 'Personnages/Perso_F (18).png', 61, 64, 70, 100, 0, NULL, NULL, NULL),
                ('Lopez',  'Isabella',      1, 'Personnages/Perso_F (19).png', 48, 43, 58, 100, 0, NULL, NULL, NULL),
                ('Martinez', 'Ana',         1, 'Personnages/Perso_F (20).png', 68, 77, 62, 100, 0, NULL, NULL, NULL),
                ('Smith', 'María',          1, 'Personnages/Perso_F (21).png', 57, 57, 58, 100, 0, NULL, NULL, NULL),
                ('Jones', 'Olivia',         1, 'Personnages/Perso_F (22).png', 59, 51, 53, 100, 0, NULL, NULL, NULL),
                ('Taylor', 'Emma',          1, 'Personnages/Perso_F (23).png', 50, 57, 61, 100, 0, NULL, NULL, NULL),
                ('Schmidt', 'Anna',         1, 'Personnages/Perso_F (24).png', 57, 80, 58, 100, 0, NULL, NULL, NULL),
                ('Fischer', 'Lena',         1, 'Personnages/Perso_F (25).png', 56, 48, 67, 100, 0, NULL, NULL, NULL);";
        tableCmd.ExecuteNonQuery();
        databaseConnection.Close();
    }

    //_________________________________________________________________________________________________________________
    // Fonctions pour ajouter des choses dans les tables :
    public static void InsertValueIntoEquipe(string nom, string villeOrigine, int estRival)
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @"INSERT INTO EQUIPE (Nom_Equipe, ville_origine, est_rival)
                                 VALUES (@nom, @ville_origine, @est_rival)";
        tableCmd.Parameters.AddWithValue("@nom", nom);
        tableCmd.Parameters.AddWithValue("@ville_origine", villeOrigine);
        tableCmd.Parameters.AddWithValue("@est_rival", estRival);

        tableCmd.ExecuteNonQuery();
        databaseConnection.Close();
    }
    public static void InsertValueIntoJoueur(string nom, string prenom, int attaque, int defense, int passe, int energie, int prix, int note, int idEquipe = 1, int blessure = 0)
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @"INSERT INTO JOUEUR (Nom_Joueur, Prenom_Joueur, attaque, defense, passe, energie, blessure, prix, note, id_equipe)
                                 VALUES (@nom, @prenom, @attaque, @defense, @passe, @energie, @blessure, @prix, @note, @idEquipe)";
        tableCmd.Parameters.AddWithValue("@nom", nom);
        tableCmd.Parameters.AddWithValue("@prenom", prenom);
        tableCmd.Parameters.AddWithValue("@attaque", attaque);
        tableCmd.Parameters.AddWithValue("@defense", defense);
        tableCmd.Parameters.AddWithValue("@passe", passe);
        tableCmd.Parameters.AddWithValue("@energie", energie);
        tableCmd.Parameters.AddWithValue("@prix", prix);
        tableCmd.Parameters.AddWithValue("@note", note);
        tableCmd.Parameters.AddWithValue("@idEquipe", idEquipe);
        tableCmd.Parameters.AddWithValue("@blessure", blessure);

        tableCmd.ExecuteNonQuery();
        databaseConnection.Close();
    }
    public static void InsertValueIntoCoach(string nom, string prenom, int boostAttaque, int boostDefense, int boostPasse, int prix, int idEquipe = 1)
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @"INSERT INTO COACH (Nom_Coach, Prenom_Coach, boost_attaque, boost_defense, boost_passe, prix, id_equipe)
                                 VALUES (@nom, @prenom, @boost_attaque, @boost_defense, @boost_passe, @prix, @idEquipe)";
        tableCmd.Parameters.AddWithValue("@nom", nom);
        tableCmd.Parameters.AddWithValue("@prenom", prenom);
        tableCmd.Parameters.AddWithValue("@boost_attaque", boostAttaque);
        tableCmd.Parameters.AddWithValue("@boost_defense", boostDefense);
        tableCmd.Parameters.AddWithValue("@boost_passe", boostPasse);
        tableCmd.Parameters.AddWithValue("@prix", prix);
        tableCmd.Parameters.AddWithValue("@idEquipe", idEquipe);

        tableCmd.ExecuteNonQuery();
        databaseConnection.Close();
    }
    public static void InsertValueIntoMatch(DateOnly date, int idEquipeDomicile, int idEquipeExterieur, int scoreEquipe1, int scoreEquipe2, int vainqueur, int perdant, int idTournoi)
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @"INSERT INTO MATCH (date_match, score_equipe1, score_equipe2, vainqueur, perdant, id_tournoi, id_equipe_domicile, id_equipe_exterieur)
                                 VALUES (@date, @score_equipe1, @score_equipe2, @vainqueur, @perdant, @id_tournoi, @id_equipe_domicile, @id_equipe_exterieur)";
        tableCmd.Parameters.AddWithValue("@date", date);
        tableCmd.Parameters.AddWithValue("@score_equipe1", scoreEquipe1);
        tableCmd.Parameters.AddWithValue("@score_equipe2", scoreEquipe2);
        tableCmd.Parameters.AddWithValue("@vainqueur", vainqueur);
        tableCmd.Parameters.AddWithValue("@perdant", perdant);
        tableCmd.Parameters.AddWithValue("@id_tournoi", idTournoi);
        tableCmd.Parameters.AddWithValue("@id_equipe_domicile", idEquipeDomicile);
        tableCmd.Parameters.AddWithValue("@id_equipe_exterieur", idEquipeExterieur);

        tableCmd.ExecuteNonQuery();
        databaseConnection.Close();
    }
    public static void InsertValueIntoTournoi(string division, int idPartie)
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @"INSERT INTO TOURNOI (division, id_partie)
                                 VALUES (@division, @id_partie)";
        tableCmd.Parameters.AddWithValue("@division", division);
        tableCmd.Parameters.AddWithValue("@id_partie", idPartie);

        tableCmd.ExecuteNonQuery();
        databaseConnection.Close();
    }
    public static void InsertValueIntoPartie(string nom)
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @"INSERT INTO PARTIE (nom)
                                 VALUES (@nom)";
        tableCmd.Parameters.AddWithValue("@nom", nom);

        tableCmd.ExecuteNonQuery();
        databaseConnection.Close();
    }

    //_________________________________________________________________________________________________________________
    // Fonctions pour lire la Base de donnée :
    public static List<Dictionary<string,object?>> ReadAllValueFromTable(string nomTable)
    {
        var listeObjetsDansTable = new List<Dictionary<string, object?>>();
        string SQLiteQuery = $"SELECT * FROM {nomTable}";
        databaseConnection.Open();
        using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
        {
            using(SqliteDataReader databaseReader = databaseCommand.ExecuteReader())
            {
                while (databaseReader.Read())
                {
                    var ligneDeLaTable = new Dictionary<string, object?>();

                    for (int i = 0; i < databaseReader.FieldCount; i++)
                    {
                        ligneDeLaTable[databaseReader.GetName(i)] = databaseReader.IsDBNull(i) ? null : databaseReader.GetValue(i);
                    }

                    listeObjetsDansTable.Add(ligneDeLaTable);
                }
                    
            }
        }
        databaseConnection.Close();
        return listeObjetsDansTable;
    }
    public static Dictionary<string, object?> ObtainLineFromTable(string nomTable, string nomColonne, string valeurCherchee)
    {
        Dictionary<string, object?> ligneDesiree = new Dictionary<string, object?>();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText=  $"SELECT * FROM {nomTable} WHERE {nomColonne} = @valeurCherchee;";
        tableCmd.Parameters.AddWithValue("@valeurCherchee", valeurCherchee);
        databaseConnection.Open();
            using (SqliteDataReader databaseReader = tableCmd.ExecuteReader())
            {
                while (databaseReader.Read())
                {
                    var ligneDeLaTable = new Dictionary<string, object?>();

                    for (int i = 0; i < databaseReader.FieldCount; i++)
                    {
                        ligneDeLaTable[databaseReader.GetName(i)] = databaseReader.IsDBNull(i) ? null : databaseReader.GetValue(i);
                    }

                    ligneDesiree = ligneDeLaTable;
                }

            }
        
        databaseConnection.Close();
        return ligneDesiree;
    }
    public static Dictionary<string, object?> ObtainLineFromTable(string nomTable, string nomColonne, int valeurCherchee)
    {
        Dictionary<string, object?> ligneDesiree = new Dictionary<string, object?>();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = $"SELECT * FROM {nomTable} WHERE {nomColonne} = @valeurCherchee;";
        tableCmd.Parameters.AddWithValue("@valeurCherchee", valeurCherchee);
        databaseConnection.Open();
            using (SqliteDataReader databaseReader = tableCmd.ExecuteReader())
            {
                while (databaseReader.Read())
                {
                    var ligneDeLaTable = new Dictionary<string, object?>();

                    for (int i = 0; i < databaseReader.FieldCount; i++)
                    {
                        ligneDeLaTable[databaseReader.GetName(i)] = databaseReader.IsDBNull(i) ? null : databaseReader.GetValue(i);
                    }

                    ligneDesiree = ligneDeLaTable;
                }

            }
        
        databaseConnection.Close();
        return ligneDesiree;
    }
    public static int ObtainID(string nomTable, string nomColonne1, string nomColonne2, string ValeurFiltre1, string ValeurFiltre2)
    {
        databaseConnection.Open();
        Dictionary<string, object?> ligneDesiree = new Dictionary<string, object?>();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @$"SELECT * FROM {nomTable} WHERE {nomColonne1} = @ValeurFiltre1 AND {nomColonne2} = @ValeurFiltre2;";
        tableCmd.Parameters.AddWithValue("@ValeurFiltre1", ValeurFiltre1);
        tableCmd.Parameters.AddWithValue("@ValeurFiltre2", ValeurFiltre2);
            using (SqliteDataReader databaseReader = tableCmd.ExecuteReader())
            {
                while (databaseReader.Read())
                {
                    var ligneDeLaTable = new Dictionary<string, object?>();

                    for (int i = 0; i < databaseReader.FieldCount; i++)
                    {
                        ligneDeLaTable[databaseReader.GetName(i)] = databaseReader.IsDBNull(i) ? null : databaseReader.GetValue(i);
                    }

                    ligneDesiree = ligneDeLaTable;
                }
            }
        
        return Convert.ToInt32(ligneDesiree["ID"]);
    }
    //_________________________________________________________________________________________________________________
    // Fonctions pour mettre à jour tables :
    public static bool UpdateValueInTable(string table, string colonne, int idLigne, string newValue)
    {
        try
        {
            databaseConnection.Open();

            string sqliteQuery =
                $"UPDATE {table} SET {colonne} = $value WHERE ID = $id;";

                using (SqliteCommand databaseCommand = new SqliteCommand(sqliteQuery, databaseConnection))
                {
                    databaseCommand.Parameters.AddWithValue("$value", newValue);
                    databaseCommand.Parameters.AddWithValue("$id", idLigne);

                    int ligneModifiee = databaseCommand.ExecuteNonQuery();

                    return ligneModifiee > 0;
                };
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            // erreur 19 = Contrainte SQLite non respectée
            Console.WriteLine(
                $"Mise à jour refusée par une contrainte SQLite : {ex.Message}");

            return false;
        }
        finally
        {
            databaseConnection.Close();
        }
    }
    public static bool UpdateValueInTable(string table, string colonne, int idLigne, int newValue)
    {
        try
        {
            databaseConnection.Open();

            string sqliteQuery =
                $"UPDATE {table} SET {colonne} = $value WHERE ID = $id;";

            using (SqliteCommand databaseCommand = new SqliteCommand(sqliteQuery, databaseConnection))
            {
                databaseCommand.Parameters.AddWithValue("$value", newValue);
                databaseCommand.Parameters.AddWithValue("$id", idLigne);

                int ligneModifiee = databaseCommand.ExecuteNonQuery();

                return ligneModifiee > 0;
            }
            ;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            // erreur 19 = Contrainte SQLite non respectée
            Console.WriteLine(
                $"Mise à jour refusée par une contrainte SQLite : {ex.Message}");

            return false;
        }
        finally
        {
            databaseConnection.Close();
        }
    }

    public static void UpdatePlayer(string nom, string prenom, string nomColonne, string newValue)
    {
        int ID = ObtainID("Joueur", "Nom_Joueur", "Prenom_Joueur", nom, prenom);
        UpdateValueInTable("Joueur", nomColonne, ID, newValue);
    }
    public static void UpdatePlayer(string nom, string prenom, string nomColonne, int newValue)
    {
        int ID = ObtainID("Joueur", "Nom_Joueur", "Prenom_Joueur", nom, prenom);
        UpdateValueInTable("Joueur", nomColonne, ID, newValue);
    }
    public static void UpdateCoach(string nom, string prenom, string nomColonne, string newValue)
    {
        int ID = ObtainID("Coach", "Nom_Coach", "Prenom_Coach", nom, prenom);
        UpdateValueInTable("Coach", nomColonne, ID, newValue);
    }
    public static void UpdateCoach(string nom, string prenom, string nomColonne, int newValue)
    {
        int ID = ObtainID("Coach", "Nom_Coach", "Prenom_Coach", nom, prenom);
        UpdateValueInTable("Coach", nomColonne, ID, newValue);
    }



 

    
    //_________________________________________________________________________________________________________________
    // Fonctions pour supprimer données d'une table :
    public static void DeleteValueFromTable(string table, int idLigne)
    {
        databaseConnection.Open();
        string SQLiteQuery = $"DELETE FROM {table} WHERE id = {idLigne}";
        using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
        {
            databaseCommand.Parameters.AddWithValue("@id", idLigne);
            databaseCommand.ExecuteNonQuery();
        }
        databaseConnection.Close();
    }

    public static void DeletePlayer(string nom, string prenom)
    {
        int ID = ObtainID("Joueur", "Nom_Joueur", "Prenom_Joueur", nom, prenom);
        DeleteValueFromTable("Joueur", ID);
    }
    public static void DeleteCoach(string nom, string prenom)
    {
        int ID = ObtainID("Coach", "Nom_Coach", "Prenom_Coach", nom, prenom);
        DeleteValueFromTable("Coach", ID);
    }
}
