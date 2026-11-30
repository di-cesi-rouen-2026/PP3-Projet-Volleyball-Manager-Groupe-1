using JeuxVolley;
using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;
using System.Windows.Input;
using System.Xml;


public class DatabaseClass
{
    public static SqliteConnection databaseConnection = new SqliteConnection("DataSource=DatabaseTEST.db");


    public static void CreateDatabase()
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        tableCmd.CommandText = @"CREATE TABLE IF NOT EXISTS PARTIE (
                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Nom_Equipe VARCHAR(100) NOT NULL UNIQUE)STRICT;
                                CREATE TABLE IF NOT EXISTS TOURNOI (
                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    division VARCHAR(50) NOT NULL,
                                    id_partie INTEGER NOT NULL,
                                    FOREIGN KEY (id_partie) REFERENCES PARTIE(id) ON DELETE CASCADE)STRICT;
                                CREATE TABLE IF NOT EXISTS EQUIPE (
                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Nom_Equipe VARCHAR(100) NOT NULL,
                                    ville_origine VARCHAR(100),
                                    est_rival BOOLEAN DEFAULT 0)STRICT;
                                CREATE TABLE IF NOT EXISTS JOUEUR (
                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Nom_Joueur VARCHAR(50) NOT NULL,
                                    Prenom_Joueur VARCHAR(50) NOT NULL,
                                    attaque INTEGER DEFAULT 50,
                                    defense INTEGER DEFAULT 50,
                                    passe INTEGER DEFAULT 50,
                                    energie INTEGER DEFAULT 100,
                                    blessure BOOLEAN DEFAULT 0,
                                    prix DECIMAL(10,2) DEFAULT 0.00,
                                    note DECIMAL(3,1) DEFAULT 0.0,
                                    id_equipe INTEGER NULL,
                                    FOREIGN KEY (id_equipe) REFERENCES EQUIPE(id) ON DELETE SET NULL,
                                    UNIQUE (nom,prenom))STRICT;
                                CREATE TABLE IF NOT EXISTS COACH (
                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Nom_Coach VARCHAR(50) NOT NULL,
                                    Prenom_Coach VARCHAR(50) NOT NULL,
                                    boost_attaque INTEGER DEFAULT 0,
                                    boost_defense INTEGER DEFAULT 0,
                                    boost_passe INTEGER DEFAULT 0,
                                    prix DECIMAL(10,2) DEFAULT 0.00,
                                    id_equipe INTEGER NULL,
                                    FOREIGN KEY (id_equipe) REFERENCES EQUIPE(id) ON DELETE SET NULL,
                                    UNIQUE (nom,prenom))STRICT;
                                CREATE TABLE IF NOT EXISTS MATCH (
                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    date_match DATE NOT NULL,
                                    score_equipe1 INTEGER DEFAULT 0,
                                    score_equipe2 INTEGER DEFAULT 0,
                                    vainqueur VARCHAR(100) NULL,
                                    perdant VARCHAR(100) NULL,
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

    public static void InsertStartingValuesIntoDatabase()
    {
        databaseConnection.Open();
        var tableCmd = databaseConnection.CreateCommand();
        string SQLiteQuery = @"
            -- Insertion de 4 Équipes[cite: 13]
            INSERT OR IGNORE INTO EQUIPE (Nom_Equipe, ville_origine, est_rival) VALUES
            ('FC Rouen', 'Rouen', 0),
            ('Le Havre AC', 'Le Havre', 1),
            ('US Quevilly', 'Petit-Quevilly', 0),
            ('Évreux FC', 'Évreux', 0);
            -- Insertion de 4 Coachs[cite: 13]
            INSERT OR IGNORE INTO COACH (Nom_Coach, Prenom_Coach, boost_attaque, boost_defense, boost_passe, prix, id_equipe) VALUES
            ('Dupont', 'Michel', 5, 2, 3, 15000.00, 1),
            ('Le Gall', 'Antoine', 3, 6, 2, 18000.00, 2),
            ('Benali', 'Youssef', 4, 4, 5, 20000.00, 3),
            ('Moreau', 'Jean-Paul', 2, 3, 4, 12000.00, 4);
            -- Insertion de 30 Joueurs[cite: 13]
            INSERT OR IGNORE INTO JOUEUR (Nom_Joueur, Prenom_Joueur, attaque, defense, passe, energie, blessure, prix, note, id_equipe) VALUES
            -- FC Rouen (7 joueurs)
            ('Martin', 'Lucas', 78, 45, 70, 95, 0, 45000.00, 7.5, 1),
            ('Bernard', 'Thomas', 50, 82, 60, 90, 0, 50000.00, 7.8, 1),
            ('Petit', 'Hugo', 85, 30, 65, 88, 0, 60000.00, 8.1, 1),
            ('Robert', 'Alexandre', 40, 79, 72, 92, 0, 42000.00, 7.2, 1),
            ('Richard', 'Maxime', 65, 68, 84, 96, 0, 55000.00, 8.0, 1),
            ('Durand', 'Enzo', 72, 55, 78, 89, 0, 48000.00, 7.4, 1),
            ('Dubois', 'Gabriel', 30, 85, 50, 91, 0, 52000.00, 7.6, 1),
            -- Le Havre AC (7 joueurs)
            ('Morel', 'Mathis', 88, 35, 75, 94, 0, 75000.00, 8.4, 2),
            ('Laurent', 'Clément', 45, 84, 68, 93, 0, 58000.00, 7.9, 2),
            ('Simon', 'Léo', 70, 70, 80, 90, 0, 62000.00, 8.0, 2),
            ('Michel', 'Julien', 82, 40, 62, 85, 0, 54000.00, 7.7, 2),
            ('Lefebvre', 'Nathan', 35, 80, 55, 95, 0, 46000.00, 7.3, 2),
            ('Leroy', 'Romain', 68, 62, 85, 88, 0, 61000.00, 8.2, 2),
            ('Roux', 'Antoine', 75, 50, 72, 92, 0, 50000.00, 7.5, 2),
            -- US Quevilly (6 joueurs)
            ('David', 'Florian', 74, 48, 69, 87, 0, 38000.00, 7.1, 3),
            ('Bertrand', 'Alexis', 42, 76, 64, 91, 0, 40000.00, 7.3, 3),
            ('Fournier', 'Valentin', 60, 65, 77, 89, 0, 41000.00, 7.2, 3),
            ('Girard', 'Arthur', 79, 32, 61, 84, 0, 43000.00, 7.4, 3),
            ('Bonnet', 'Louis', 38, 78, 58, 93, 0, 39000.00, 7.0, 3),
            ('Dupuis', 'Raphaël', 66, 60, 73, 90, 0, 42000.00, 7.3, 3),
            -- Évreux FC (6 joueurs)
            ('Fontaine', 'Sébastien', 71, 52, 67, 86, 0, 35000.00, 6.9, 4),
            ('Chevalier', 'Benjamin', 40, 75, 61, 88, 0, 37000.00, 7.1, 4),
            ('Robin', 'Nicolas', 63, 64, 75, 92, 0, 39000.00, 7.2, 4),
            ('Masson', 'Paul', 77, 30, 60, 83, 0, 41000.00, 7.3, 4),
            ('Sanchez', 'David', 35, 77, 52, 94, 0, 36000.00, 6.8, 4),
            ('Gérard', 'Mathieu', 68, 58, 70, 89, 0, 38000.00, 7.0, 4),
            -- Agents Libres (4 joueurs)[cite: 13]
            ('Mercier', 'Adrien', 81, 42, 79, 90, 0, 55000.00, 7.8, NULL),
            ('Blanc', 'Kevin', 48, 81, 63, 85, 0, 47000.00, 7.5, NULL),
            ('Guerin', 'Théo', 73, 50, 71, 88, 0, 44000.00, 7.3, NULL),
            ('Boyer', 'Kilian', 62, 66, 76, 91, 0, 40000.00, 7.1, NULL);";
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
        string SQLiteQuery = $"SELECT * FROM {nomTable} WHERE {nomColonne} = {valeurCherchee};";
        databaseConnection.Open();
        using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
        {
            using (SqliteDataReader databaseReader = databaseCommand.ExecuteReader())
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
        }
        databaseConnection.Close();
        return ligneDesiree;
    }
    public static Dictionary<string, object?> ObtainLineFromTable(string nomTable, string nomColonne, int valeurCherchee)
    {
        Dictionary<string, object?> ligneDesiree = new Dictionary<string, object?>();
        string SQLiteQuery = $"SELECT * FROM {nomTable} WHERE {nomColonne} = {valeurCherchee}";
        databaseConnection.Open();
        using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
        {
            using (SqliteDataReader databaseReader = databaseCommand.ExecuteReader())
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
        }
        databaseConnection.Close();
        return ligneDesiree;
    }
    public static int ObtainID(string nomTable, string nomColonne, string nomColonne2, string ValeurFiltre1, string ValeurFiltre2)
    {
        databaseConnection.Open();
        Dictionary<string, object?> ligneDesiree = new Dictionary<string, object?>();
        var tableCmd = databaseConnection.CreateCommand();
        string SQLiteQuery = @$"SELECT * FROM {nomTable} WHERE {nomColonne} = {ValeurFiltre1} AND {nomColonne2} = {ValeurFiltre2};";
        using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
        {
            using (SqliteDataReader databaseReader = databaseCommand.ExecuteReader())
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
        }
        return Convert.ToInt32(ligneDesiree["ID"]);
    }
    //_________________________________________________________________________________________________________________
    // Fonctions pour mettre à jour tables :
    public static void UpdateValueInTable(string table, string colonne, int idLigne, string newValue)
    {
        databaseConnection.Open();
        string SQLiteQuery = $"UPDATE {table} SET {colonne} = @{colonne} WHERE id = {idLigne}";
        using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
        {
            databaseCommand.Parameters.AddWithValue("@id", idLigne);
            databaseCommand.Parameters.AddWithValue($"@{colonne}", newValue);
            databaseCommand.ExecuteNonQuery();
        }
        databaseConnection.Close();
    }
    public static void UpdateValueInTable(string table, string colonne, int idLigne, int newValue)
    {
        databaseConnection.Open();
        string SQLiteQuery = $"UPDATE {table} SET {colonne} = @{colonne} WHERE id = {idLigne}";
        using (SqliteCommand databaseCommand = new SqliteCommand(SQLiteQuery, databaseConnection))
        {
            databaseCommand.Parameters.AddWithValue("@id", idLigne);
            databaseCommand.Parameters.AddWithValue($"@{colonne}", newValue);
            databaseCommand.ExecuteNonQuery();
        }
        databaseConnection.Close();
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
