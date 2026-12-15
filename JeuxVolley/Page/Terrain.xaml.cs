using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace JeuxVolley
{
    public partial class Terrain : Page
    {
        public string ModeJeu { get; private set; } = "Classique";
        public bool EstEnPause { get; private set; }

        private readonly Dictionary<string, JoueurInfo> _joueurs = new()
        {
            ["joueur1"] = new("Lucas Martin", 82, 78, 75, 80, "Aucune"),
            ["joueur2"] = new("Hugo Bernard", 76, 84, 72, 79, "Aucune"),
            ["joueur3"] = new("Nathan Dubois", 79, 75, 85, 77, "Fatigue légère"),
            ["joueur4"] = new("Enzo Thomas", 86, 74, 70, 81, "Aucune"),
            ["joueur5"] = new("Maxime Robert", 81, 80, 76, 78, "Aucune"),
            ["joueur6"] = new("Léo Richard", 77, 79, 82, 75, "Aucune"),
            ["joueur7"] = new("Théo Petit", 84, 76, 74, 80, "Aucune"),
            ["joueur8"] = new("Louis Durand", 78, 82, 77, 76, "Aucune"),
            ["joueur9"] = new("Arthur Leroy", 80, 77, 83, 79, "Aucune"),
            ["joueur10"] = new("Noah Moreau", 85, 73, 72, 82, "Aucune"),
            ["joueur11"] = new("Gabriel Simon", 79, 81, 75, 77, "Aucune"),
            ["joueur12"] = new("Jules Laurent", 75, 78, 80, 74, "Aucune")
        };

        public Terrain()
        {
            InitializeComponent();
        }

        private void ModeClassique_Click(object sender, RoutedEventArgs e)
        {
            DemarrerPartie("Classique");
        }

        private void ModeTricher_Click(object sender, RoutedEventArgs e)
        {
            DemarrerPartie("Tricher");
        }

        private void DemarrerPartie(string mode)
        {
            ModeJeu = mode;
            EstEnPause = false;
            PopupChoixMode.Visibility = Visibility.Collapsed;
            PopupPause.Visibility = Visibility.Collapsed;
        }

        private void BtnPause_Click(object sender, RoutedEventArgs e)
        {
            if (PopupChoixMode.Visibility == Visibility.Visible)
                return;

            EstEnPause = true;
            CarteInfosJoueur.Visibility = Visibility.Collapsed;
            PopupPause.Visibility = Visibility.Visible;
        }

        private void BtnReprendre_Click(object sender, RoutedEventArgs e)
        {
            EstEnPause = false;
            PopupPause.Visibility = Visibility.Collapsed;
        }

        private void Joueur_MouseEnter(object sender, MouseEventArgs e)
        {
            if (EstEnPause || PopupChoixMode.Visibility == Visibility.Visible)
                return;

            if (sender is not Image img || !_joueurs.TryGetValue(img.Name, out var joueur))
                return;

            var sb = new StringBuilder();
            sb.AppendLine($"NOTE : {joueur.Note}");
            sb.AppendLine($"NOM PRENOM : {joueur.NomPrenom}");
            sb.AppendLine($"ATTAQUE : {joueur.Attaque}");
            sb.AppendLine($"DEFENSE : {joueur.Defense}");
            sb.AppendLine($"PASSE : {joueur.Passe}");
            sb.AppendLine($"ENERGIE : {joueur.Energie}%");
            sb.Append($"BLESSURE : {joueur.Blessure}");

            TxtInfosJoueur.Text = sb.ToString();

            Point pos = img.TranslatePoint(new Point(0, 0), this);
            double x = pos.X < 500 ? pos.X + img.Width + 10 : pos.X - 210;
            double y = pos.Y;

            CarteInfosJoueur.Margin = new Thickness(x, y, 0, 0);
            CarteInfosJoueur.Visibility = Visibility.Visible;
        }

        private void Joueur_MouseLeave(object sender, MouseEventArgs e)
        {
            CarteInfosJoueur.Visibility = Visibility.Collapsed;
        }

        private sealed class JoueurInfo
        {
            public string NomPrenom { get; }
            public int Attaque { get; }
            public int Defense { get; }
            public int Passe { get; }
            public int Energie { get; }
            public string Blessure { get; }
            public int Note => (Attaque + Defense + Passe) / 3;

            public JoueurInfo(string nomPrenom, int attaque, int defense, int passe, int energie, string blessure)
            {
                NomPrenom = nomPrenom;
                Attaque = attaque;
                Defense = defense;
                Passe = passe;
                Energie = energie;
                Blessure = blessure;
            }
        }
    }
}