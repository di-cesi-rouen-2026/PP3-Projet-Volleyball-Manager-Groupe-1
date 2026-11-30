using Microsoft.Data.Sqlite;



// Ce programme est uniquement dédié à tester les fonctions liées à la database.

namespace JeuxVolley
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            DateOnly date1 = new DateOnly(2000, 6, 1);

            DatabaseClass.CreateDatabase();

            DatabaseClass.DeleteValueFromTable("PARTIE", 2);
            DatabaseClass.UpdateValueInTable("PARTIE", "nom", 1, "Nom nouveau");
            List<Dictionary<string, object?>> donnéeDansPartie = DatabaseClass.ReadAllValueFromTable("Partie");
            List<Dictionary<string, object?>> donnéeDansJoueur = DatabaseClass.ReadAllValueFromTable("Joueur");

            foreach (Dictionary<string, object?> ligneDansTable in donnéeDansJoueur)
            {
                Console.WriteLine($"id d'objet dans la table Joueur : {ligneDansTable["id"]}");
            }
            Console.WriteLine("\n");

            Dictionary<string, object?> test = DatabaseClass.ObtainLineFromTable("equipe","ID", "2");
            foreach (var kvp in test)
            {
                Console.WriteLine(kvp.Key + " " + kvp.Value);
            }

        }
    }
}