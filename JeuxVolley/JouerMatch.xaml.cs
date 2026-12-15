using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace JeuxVolley
{
    public partial class JouerMatch : Page
    {
        // Tableaux de stats
        private readonly int[] Joueur_id = [1, 2, 3, 4, 5, 6];
        private readonly int[] att_j = [70, 70, 50, 80, 30, 78];
        private readonly int[] pass_j = [70, 80, 90, 60, 78, 90];
        private readonly int[] def_j = [70, 80, 97, 77, 70, 85];

        private readonly int[] Adv_id = [1, 2, 3, 4, 5, 6];
        private readonly int[] att_ad = [70, 70, 50, 80, 30, 78];
        private readonly int[] pass_ad = [70, 80, 90, 60, 78, 90];
        private readonly int[] def_ad = [70, 80, 97, 77, 70, 85];

        public JouerMatch()
        {
            InitializeComponent();
            InitialiserMenu();
        }

        private void InitialiserMenu()
        {
            TxtLog.Clear();
            TxtScore.Text = "Joueur 0 - 0 IA";
            Log("Variation du match");
            Log("Vous êtes sur le point de lancer un match.");
            Log("\nComment voulez-vous jouer ?");

            BtnClassique.Visibility = Visibility.Visible;
            BtnRapide.Visibility = Visibility.Visible;
            BtnOui.Visibility = Visibility.Collapsed;
            BtnNon.Visibility = Visibility.Collapsed;
            BtnRejouer.Visibility = Visibility.Collapsed;
        }

        // Remplace Console.WriteLine avec défilement automatique
        private void Log(string message)
        {
            TxtLog.AppendText(message + Environment.NewLine);
            TxtLog.ScrollToEnd();
        }

        private (int id, int att, int def, int pass) TirerStatsJoueur()
        {
            int index = Random.Shared.Next(0, Joueur_id.Length);
            return (Joueur_id[index], att_j[index], def_j[index], pass_j[index]);
        }

        private (int id, int att, int def, int pass) TirerStatsAdversaire()
        {
            int index = Random.Shared.Next(0, Adv_id.Length);
            return (Adv_id[index], att_ad[index], def_ad[index], pass_ad[index]);
        }

        // --- ÉVÉNEMENTS DES BOUTONS ---

        private async void BtnClassique_Click(object sender, RoutedEventArgs e)
        {
            BtnClassique.Visibility = Visibility.Collapsed;
            BtnRapide.Visibility = Visibility.Collapsed;

            Log("Ah c'est bien tu es un vrai joueur.");
            await Task.Delay(1500);

            TxtLog.Clear();
            Log("Êtes-vous prêts ?");
            BtnOui.Visibility = Visibility.Visible;
            BtnNon.Visibility = Visibility.Visible;
        }

        private async void BtnRapide_Click(object sender, RoutedEventArgs e)
        {
            BtnClassique.Visibility = Visibility.Collapsed;
            BtnRapide.Visibility = Visibility.Collapsed;

            int triche = Random.Shared.Next(1, 101);
            if (triche <= 50)
            {
                Log("Vous avez gagné !! (en trichant)");
            }
            else
            {
                Log("Vous avez perdu en trichant (La honte)");
            }

            await Task.Delay(1500);
            BtnRejouer.Visibility = Visibility.Visible;
        }

        private async void BtnOui_Click(object sender, RoutedEventArgs e)
        {
            BtnOui.Visibility = Visibility.Collapsed;
            BtnNon.Visibility = Visibility.Collapsed;

            await LancerMatchAsync();
        }

        private void BtnNon_Click(object sender, RoutedEventArgs e)
        {
            BtnOui.Visibility = Visibility.Collapsed;
            BtnNon.Visibility = Visibility.Collapsed;

            Log("Bah pourquoi tu lances le jeu alors ? Allez à la niche.");
            BtnRejouer.Visibility = Visibility.Visible;
        }

        private void BtnRejouer_Click(object sender, RoutedEventArgs e)
        {
            InitialiserMenu();
        }

        // --- BOUCLE PRINCIPALE DU MATCH ---

        private async Task LancerMatchAsync()
        {
            TxtLog.Clear();
            Log("Début dans :");
            for (int i = 3; i >= 1; i--)
            {
                Log($"{i}...");
                await Task.Delay(1000);
            }
            TxtLog.Clear();

            int idJoueur, att, def, pass;
            int idAdv, attad, defad, passad;

            int point = 0;
            int pointad = 0;
            bool serviceJoueur = true;

            while (point < 21 && pointad < 21)
            {
                bool echangeEnCours = false;
                bool tourAdversaire = false;

                if (serviceJoueur)
                {
                    (idJoueur, att, def, pass) = TirerStatsJoueur();
                    Log($"--- SERVICE JOUEUR (Joueur {idJoueur} - ATT: {att}) ---");
                    int tossatt = Random.Shared.Next(1, 101);

                    if (tossatt > att)
                    {
                        Log($"Service de Merde du Joueur {idJoueur} ! Faute directe.");
                        pointad++;
                        serviceJoueur = false;
                    }
                    else
                    {
                        Log($"Service Réussi par le Joueur {idJoueur} !");
                        echangeEnCours = true;
                        tourAdversaire = true;
                    }
                }
                else
                {
                    (idAdv, attad, defad, passad) = TirerStatsAdversaire();
                    Log($"--- SERVICE ADVERSAIRE (Adversaire {idAdv} - ATT: {attad}) ---");
                    int tossatt = Random.Shared.Next(1, 101);

                    if (tossatt > attad)
                    {
                        Log($"L'Adversaire {idAdv} rate son service ! Faute directe.");
                        point++;
                        serviceJoueur = true;
                    }
                    else
                    {
                        Log($"L'Adversaire {idAdv} réussit son service !");
                        echangeEnCours = true;
                        tourAdversaire = false;
                    }
                }

                await Task.Delay(1000);

                // Échange de balle
                while (echangeEnCours)
                {
                    if (tourAdversaire)
                    {
                        // 1. Réception Adversaire
                        (idAdv, attad, defad, passad) = TirerStatsAdversaire();
                        if (Random.Shared.Next(1, 101) > defad)
                        {
                            Log($"L'Adversaire {idAdv} (DEF: {defad}) a raté son contrôle !");
                            point++;
                            serviceJoueur = true;
                            await Task.Delay(1000);
                            break;
                        }

                        Log($"L'Adversaire {idAdv} (DEF: {defad}) réussit son contrôle.");
                        await Task.Delay(800);

                        // 2. Passes Adversaire
                        bool passesReussies = true;
                        for (int i = 1; i <= 3; i++)
                        {
                            (idAdv, attad, defad, passad) = TirerStatsAdversaire();
                            if (Random.Shared.Next(1, 101) <= passad)
                            {
                                Log($"Adversaire : passe {i} réussie par l'Adversaire {idAdv} (PASS: {passad})");
                                await Task.Delay(600);
                            }
                            else
                            {
                                Log($"Adversaire : Passe {i} foirée par l'Adversaire {idAdv} (PASS: {passad}) !");
                                passesReussies = false;
                                point++;
                                serviceJoueur = true;
                                await Task.Delay(1000);
                                break;
                            }
                        }
                        if (!passesReussies) break;

                        // 3. Frappe Adversaire
                        (idAdv, attad, defad, passad) = TirerStatsAdversaire();
                        if (Random.Shared.Next(1, 101) > attad)
                        {
                            Log($"L'Adversaire {idAdv} (ATT: {attad}) a raté sa frappe ! (Hors-limites)");
                            point++;
                            serviceJoueur = true;
                            await Task.Delay(1000);
                            break;
                        }

                        Log($"L'Adversaire {idAdv} (ATT: {attad}) tente une frappe et réussit !");
                        await Task.Delay(1000);
                        tourAdversaire = false;
                    }
                    else
                    {
                        // 1. Réception Joueur
                        (idJoueur, att, def, pass) = TirerStatsJoueur();
                        if (Random.Shared.Next(1, 101) > def)
                        {
                            Log($"Le Joueur {idJoueur} (DEF: {def}) a raté la réception !");
                            pointad++;
                            serviceJoueur = false;
                            await Task.Delay(1000);
                            break;
                        }

                        Log($"Réception réussie par le Joueur {idJoueur} (DEF: {def}) !");
                        await Task.Delay(800);

                        // 2. Passes Joueur
                        bool passesReussies = true;
                        for (int i = 1; i <= 3; i++)
                        {
                            (idJoueur, att, def, pass) = TirerStatsJoueur();
                            if (Random.Shared.Next(1, 101) <= pass)
                            {
                                Log($"Votre équipe : passe {i} réussie par le Joueur {idJoueur} (PASS: {pass})");
                                await Task.Delay(600);
                            }
                            else
                            {
                                Log($"Votre équipe : Passe {i} foirée par le Joueur {idJoueur} (PASS: {pass}) !");
                                passesReussies = false;
                                pointad++;
                                serviceJoueur = false;
                                await Task.Delay(1000);
                                break;
                            }
                        }
                        if (!passesReussies) break;

                        // 3. Frappe Joueur
                        (idJoueur, att, def, pass) = TirerStatsJoueur();
                        if (Random.Shared.Next(1, 101) > att)
                        {
                            Log($"Le Joueur {idJoueur} (ATT: {att}) a raté sa frappe ! (Hors-limites)");
                            pointad++;
                            serviceJoueur = false;
                            await Task.Delay(1000);
                            break;
                        }

                        Log($"Attaque réussie par le Joueur {idJoueur} (ATT: {att}) !");
                        await Task.Delay(1000);
                        tourAdversaire = true;
                    }
                }

                // Mise à jour du score en haut + log
                TxtScore.Text = $"Joueur {point} - {pointad} IA";
                Log($"\n--- SCORE : Joueur {point} - {pointad} IA ---\n");
                await Task.Delay(1500);
                TxtLog.Clear();
            }

            // Fin du match
            if (point >= 21)
            {
                Log($"Vous avez giflé votre adversaire {point} à {pointad} !");
            }
            else
            {
                Log($"Vous êtes catastrophique, vous avez perdu {point} à {pointad}.");
            }

            BtnRejouer.Visibility = Visibility.Visible;
        }
    }
}