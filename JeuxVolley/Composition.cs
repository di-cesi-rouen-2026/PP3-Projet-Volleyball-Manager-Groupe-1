using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;

namespace JeuxVolley
{
    /// <summary>
    /// Gère la composition d'une équipe (6 titulaires et jusqu'à 2 remplaçants)
    /// en extrayant uniquement les données depuis la base SQLite existante.
    /// </summary>
    public class Composition
    {
        public const int IdEquipeJoueur = 1;
        public const int NombreMaxTitulaires = 6;
        public const int NombreMaxRemplacants = 2;

        public int IdEquipe => IdEquipeJoueur;

        /// <summary>
        /// Liste des 6 joueurs titulaires sélectionnés pour le match.
        /// </summary>
        public List<Joueur> Titulaires { get; private set; } = new();

        /// <summary>
        /// Liste des joueurs remplaçants sélectionnés (maximum 2).
        /// </summary>
        public List<Joueur> Remplacants { get; private set; } = new();

        /// <summary>
        /// Tous les joueurs appartenant à l'équipe extraits depuis SQLite.
        /// </summary>
        public List<Joueur> EffectifEquipe { get; private set; } = new();

        /// <summary>
        /// Indique si les 6 titulaires obligatoires sont sélectionnés.
        /// </summary>
        public bool EstComplete => Titulaires.Count == NombreMaxTitulaires;

        /// <summary>
        /// Indique si les 6 titulaires et les 2 remplaçants sont sélectionnés.
        /// </summary>
        public bool EstTotalementComplete =>
            Titulaires.Count == NombreMaxTitulaires && Remplacants.Count == NombreMaxRemplacants;

        public Composition()
        {
        }

        /// <summary>
        /// Interroge la base SQLite (lecture seule) pour récupérer tous les joueurs de l'équipe (id_equipe = 1).
        /// </summary>
        public List<Joueur> ChargerJoueursEquipe()
        {
            var joueurs = new List<Joueur>();

            using var connection = new SqliteConnection(DatabaseClass.databaseConnection.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT ID, Nom_Joueur, Prenom_Joueur, Sexe, Portrait,
                       Attaque, Defense, Passe, Energie, Blessure, Prix, Note, id_equipe
                FROM JOUEUR
                WHERE id_equipe = 1
                ORDER BY ID;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                joueurs.Add(MapJoueur(reader));
            }

            EffectifEquipe = joueurs;
            return new List<Joueur>(EffectifEquipe);
        }

        /// <summary>
        /// Retourne les joueurs de l'équipe qui ne sont ni titulaires ni remplaçants.
        /// </summary>
        public List<Joueur> GetJoueursDisponibles(bool exclureBlesses = true)
        {
            if (EffectifEquipe.Count == 0)
                ChargerJoueursEquipe();

            var idsSelectionnes = new HashSet<int>(
                Titulaires.Select(j => j.Id).Concat(Remplacants.Select(j => j.Id)));

            return EffectifEquipe
                .Where(j => !idsSelectionnes.Contains(j.Id) && (!exclureBlesses || !j.Blessure))
                .ToList();
        }

        /// <summary>
        /// Retourne la composition complète dans une seule liste (titulaires puis remplaçants).
        /// </summary>
        public List<Joueur> GetCompositionComplete()
        {
            var liste = new List<Joueur>(Titulaires.Count + Remplacants.Count);
            liste.AddRange(Titulaires);
            liste.AddRange(Remplacants);
            return liste;
        }

        public bool AjouterTitulaire(Joueur joueur) => AjouterTitulaire(joueur, out _);

        public bool AjouterTitulaire(Joueur joueur, out string messageErreur)
            => AjouterDansListe(joueur, Titulaires, Remplacants, NombreMaxTitulaires, "titulaires", out messageErreur);

        public bool AjouterTitulaire(int idJoueur, out string messageErreur)
        {
            var joueur = TrouverJoueurDansEffectif(idJoueur);
            if (joueur == null)
            {
                messageErreur = $"Aucun joueur avec l'ID {idJoueur} n'appartient à l'équipe {IdEquipe}.";
                return false;
            }
            return AjouterTitulaire(joueur, out messageErreur);
        }

        public bool RetirerTitulaire(Joueur joueur) => joueur != null && RetirerTitulaire(joueur.Id);

        public bool RetirerTitulaire(int idJoueur) => RetirerDeListe(Titulaires, idJoueur);

        public bool AjouterRemplacant(Joueur joueur) => AjouterRemplacant(joueur, out _);

        public bool AjouterRemplacant(Joueur joueur, out string messageErreur)
            => AjouterDansListe(joueur, Remplacants, Titulaires, NombreMaxRemplacants, "remplaçants", out messageErreur);

        public bool AjouterRemplacant(int idJoueur, out string messageErreur)
        {
            var joueur = TrouverJoueurDansEffectif(idJoueur);
            if (joueur == null)
            {
                messageErreur = $"Aucun joueur avec l'ID {idJoueur} n'appartient à l'équipe {IdEquipe}.";
                return false;
            }
            return AjouterRemplacant(joueur, out messageErreur);
        }

        public bool RetirerRemplacant(Joueur joueur) => joueur != null && RetirerRemplacant(joueur.Id);

        public bool RetirerRemplacant(int idJoueur) => RetirerDeListe(Remplacants, idJoueur);

        /// <summary>
        /// Remplace entièrement la composition courante par les listes fournies, après validation.
        /// </summary>
        public bool DefinirComposition(
            IEnumerable<int> idsTitulaires,
            IEnumerable<int>? idsRemplacants,
            out string messageErreur)
        {
            if (EffectifEquipe.Count == 0)
                ChargerJoueursEquipe();

            var listeTitulaires = idsTitulaires?.ToList() ?? new List<int>();
            var listeRemplacants = idsRemplacants?.ToList() ?? new List<int>();

            var anciensTitulaires = new List<Joueur>(Titulaires);
            var anciensRemplacants = new List<Joueur>(Remplacants);
            ViderComposition();

            foreach (int id in listeTitulaires)
            {
                if (!AjouterTitulaire(id, out messageErreur))
                {
                    Titulaires = anciensTitulaires;
                    Remplacants = anciensRemplacants;
                    return false;
                }
            }

            foreach (int id in listeRemplacants)
            {
                if (!AjouterRemplacant(id, out messageErreur))
                {
                    Titulaires = anciensTitulaires;
                    Remplacants = anciensRemplacants;
                    return false;
                }
            }

            messageErreur = string.Empty;
            return true;
        }

        /// <summary>
        /// Échange un titulaire avec un remplaçant déjà présents dans la composition.
        /// </summary>
        public bool EchangerTitulaireEtRemplacant(int idTitulaire, int idRemplacant, out string messageErreur)
        {
            int idxTitulaire = Titulaires.FindIndex(j => j.Id == idTitulaire);
            if (idxTitulaire < 0)
            {
                messageErreur = "Le joueur spécifié n'est pas dans les titulaires.";
                return false;
            }

            int idxRemplacant = Remplacants.FindIndex(j => j.Id == idRemplacant);
            if (idxRemplacant < 0)
            {
                messageErreur = "Le joueur spécifié n'est pas dans les remplaçants.";
                return false;
            }

            (Titulaires[idxTitulaire], Remplacants[idxRemplacant]) = (Remplacants[idxRemplacant], Titulaires[idxTitulaire]);
            messageErreur = string.Empty;
            return true;
        }

        public void ViderComposition()
        {
            Titulaires.Clear();
            Remplacants.Clear();
        }

        public bool ValiderComposition() => ValiderComposition(out _);

        /// <summary>
        /// Vérifie que la composition enregistrée dans les listes contient 6 titulaires distincts
        /// et au maximum 2 remplaçants distincts.
        /// </summary>
        public bool ValiderComposition(out string messageErreur, bool exigerDeuxRemplacants = false)
        {
            if (Titulaires.Count != NombreMaxTitulaires)
            {
                messageErreur = $"Il faut sélectionner exactement {NombreMaxTitulaires} titulaires (actuellement {Titulaires.Count}).";
                return false;
            }

            if (Remplacants.Count > NombreMaxRemplacants)
            {
                messageErreur = $"Il ne peut pas y avoir plus de {NombreMaxRemplacants} remplaçants.";
                return false;
            }

            if (exigerDeuxRemplacants && Remplacants.Count != NombreMaxRemplacants)
            {
                messageErreur = $"Il faut sélectionner exactement {NombreMaxRemplacants} remplaçants (actuellement {Remplacants.Count}).";
                return false;
            }

            var idsTitulaires = Titulaires.Select(j => j.Id).ToList();
            var idsRemplacants = Remplacants.Select(j => j.Id).ToList();

            if (idsTitulaires.Distinct().Count() != NombreMaxTitulaires ||
                idsRemplacants.Distinct().Count() != idsRemplacants.Count ||
                idsTitulaires.Intersect(idsRemplacants).Any())
            {
                messageErreur = "Tous les joueurs sélectionnés doivent être différents.";
                return false;
            }

            messageErreur = string.Empty;
            return true;
        }

        /// <summary>
        /// Calcule le niveau moyen de l'équipe à partir des titulaires et des bonus du coach lus en base.
        /// </summary>
        public double CalculerScoreEquipe()
        {
            if (Titulaires.Count == 0)
                return 0;

            var (boostAtt, boostDef, boostPas) = LireBoostsCoach();
            double moyenneJoueurs = Titulaires.Average(j => j.MoyenneStats);
            double bonusCoach = (boostAtt + boostDef + boostPas) / 3.0;
            return Math.Round(moyenneJoueurs + bonusCoach, 1);
        }

        private (int Attaque, int Defense, int Passe) LireBoostsCoach()
        {
            using var connection = new SqliteConnection(DatabaseClass.databaseConnection.ConnectionString);
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT boost_attaque, boost_defense, boost_passe
                FROM COACH
                WHERE id_equipe = 1
                LIMIT 1;";

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (
                    reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                    reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                    reader.IsDBNull(2) ? 0 : reader.GetInt32(2)
                );
            }

            return (0, 0, 0);
        }

        private Joueur? TrouverJoueurDansEffectif(int idJoueur)
        {
            if (EffectifEquipe.Count == 0)
                ChargerJoueursEquipe();

            return EffectifEquipe.FirstOrDefault(j => j.Id == idJoueur);
        }

        private bool AjouterDansListe(
            Joueur? joueur,
            List<Joueur> listeCible,
            List<Joueur> autreListe,
            int capaciteMax,
            string nomListe,
            out string messageErreur)
        {
            if (joueur == null)
            {
                messageErreur = "Le joueur ne peut pas être nul.";
                return false;
            }

            if (EffectifEquipe.Count == 0)
                ChargerJoueursEquipe();

            if (!EffectifEquipe.Any(j => j.Id == joueur.Id))
            {
                messageErreur = $"Le joueur {joueur.NomComplet} n'appartient pas à l'équipe {IdEquipe}.";
                return false;
            }

            if (joueur.Blessure)
            {
                messageErreur = $"Le joueur {joueur.NomComplet} est blessé et ne peut pas être sélectionné.";
                return false;
            }

            if (listeCible.Any(j => j.Id == joueur.Id))
            {
                messageErreur = $"Le joueur {joueur.NomComplet} est déjà dans les {nomListe}.";
                return false;
            }

            if (autreListe.Any(j => j.Id == joueur.Id))
            {
                messageErreur = $"Le joueur {joueur.NomComplet} est déjà sélectionné dans l'autre liste.";
                return false;
            }

            if (listeCible.Count >= capaciteMax)
            {
                messageErreur = $"La liste des {nomListe} est déjà complète ({capaciteMax} joueurs maximum).";
                return false;
            }

            listeCible.Add(joueur);
            messageErreur = string.Empty;
            return true;
        }

        private static bool RetirerDeListe(List<Joueur> liste, int idJoueur)
        {
            int index = liste.FindIndex(j => j.Id == idJoueur);
            if (index < 0)
                return false;

            liste.RemoveAt(index);
            return true;
        }

        private static Joueur MapJoueur(SqliteDataReader reader)
        {
            int prixOrd = reader.GetOrdinal("Prix");
            int noteOrd = reader.GetOrdinal("Note");
            int equipeOrd = reader.GetOrdinal("id_equipe");

            return new Joueur
            {
                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                Nom = reader.GetString(reader.GetOrdinal("Nom_Joueur")),
                Prenom = reader.GetString(reader.GetOrdinal("Prenom_Joueur")),
                Sexe = reader.GetInt32(reader.GetOrdinal("Sexe")),
                Portrait = reader.GetString(reader.GetOrdinal("Portrait")),
                Attaque = reader.GetInt32(reader.GetOrdinal("Attaque")),
                Defense = reader.GetInt32(reader.GetOrdinal("Defense")),
                Passe = reader.GetInt32(reader.GetOrdinal("Passe")),
                Energie = reader.GetInt32(reader.GetOrdinal("Energie")),
                Blessure = reader.GetInt32(reader.GetOrdinal("Blessure")) != 0,
                Prix = reader.IsDBNull(prixOrd) ? null : reader.GetDouble(prixOrd),
                Note = reader.IsDBNull(noteOrd) ? null : reader.GetDouble(noteOrd),
                IdEquipe = reader.IsDBNull(equipeOrd) ? null : reader.GetInt32(equipeOrd)
            };
        }
    }
}
