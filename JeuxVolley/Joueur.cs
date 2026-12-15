namespace JeuxVolley
{
    /// <summary>
    /// Représente un joueur issu de la table JOUEUR de la base SQLite.
    /// </summary>
    public class Joueur
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public int Sexe { get; set; }
        public string Portrait { get; set; } = string.Empty;
        public int Attaque { get; set; }
        public int Defense { get; set; }
        public int Passe { get; set; }
        public int Energie { get; set; }
        public bool Blessure { get; set; }
        public double? Prix { get; set; }
        public double? Note { get; set; }
        public int? IdEquipe { get; set; }

        public string NomComplet => $"{Prenom} {Nom}".Trim();

        public double MoyenneStats => (Attaque + Defense + Passe) / 3.0;

        public override string ToString()
            => $"{NomComplet} (ATT: {Attaque}, DEF: {Defense}, PAS: {Passe}, ENE: {Energie})";
    }
}
