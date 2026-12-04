Console.WriteLine("Variation du match");
Console.WriteLine("Vous êtes sur le point de lancer un match");
Thread.Sleep(2000);
Console.Clear();
int[] Joueur_id = [1, 2, 3, 4, 5, 6];
int[] att_j = [70, 70, 50, 80, 30, 78];
int[] pass_j = [70, 80, 90, 60, 78, 90];
int[] def_j = [70, 80, 97, 77, 70, 85];

int[] Adv_id = [1, 2, 3, 4, 5, 6];
int[] att_ad = [70, 70, 50, 80, 30, 78];
int[] pass_ad = [70, 80, 90, 60, 78, 90];
int[] def_ad = [70, 80, 97, 77, 70, 85];

(int id, int att, int def, int pass) TirerStatsJoueur()
{
    int index = Random.Shared.Next(0, Joueur_id.Length);
    return (Joueur_id[index], att_j[index], def_j[index], pass_j[index]);
}

(int id, int att, int def, int pass) TirerStatsAdversaire()
{
    int index = Random.Shared.Next(0, Adv_id.Length);
    return (Adv_id[index], att_ad[index], def_ad[index], pass_ad[index]);
}

while (true)
{
    Console.WriteLine("Comment voulez vous jouer ? (classique / rapide)");
    string? type = Console.ReadLine()?.Trim().ToLower();
    if (type == "classique")
    {
        Console.WriteLine("Ah c'est bien tu es vrai joueur");
        Thread.Sleep(2000);
        break;
    }
    else if (type == "rapide")
    {
        int triche = Random.Shared.Next(1, 101);
        if (triche <= 50)
        {
            Console.WriteLine("Vous avez gagné !! (en trichant)");
            Thread.Sleep(2000);
        } 
        else
        {
           Console.WriteLine("Vous avez perdu en trichant (La honte)");
           Thread.Sleep(2000);
        }
        return;
    }
    else
    {
        Console.WriteLine("Qu'est ce que tu raconte ?");
        Thread.Sleep(2000);
    }
}
Console.Clear();
while (true)
{
    Console.WriteLine("Êtes-vous prêts ? (oui / non)");
    string? reponse = Console.ReadLine()?.Trim().ToLower();

    if (reponse == "oui")
    {
        break;
    }
    else if (reponse == "non")
    {
        Console.WriteLine("Bah pourquoi tu lances le jeu alors ? Allez à la niche");
        return;
    }
    else
    {
        Console.WriteLine("Mais ce n'est pas une réponse ça");
    }
}

Console.Clear();
Console.WriteLine("Début dans :");
for (int i = 3; i >= 1; i--)
{
    Console.WriteLine($"{i}...");
    Thread.Sleep(2000);
}
Console.Clear();

// Stats Joueur (tirées à chaque action)
int idJoueur;
int att;
int def;
int pass;

// Stats IA (tirées à chaque action)
int idAdv;
int attad;
int defad;
int passad;

// Logique Score
int point = 0;
int pointad = 0;

// Gestion du service (true = Joueur sert, false = IA sert)
bool serviceJoueur = true;

// Phase de match (jusqu'à 21 points)
while (point < 21 && pointad < 21)
{
    bool echangeEnCours = false;
    bool tourAdversaire = false;

    if (serviceJoueur)
    {
        (idJoueur, att, def, pass) = TirerStatsJoueur();
        Console.WriteLine($"--- SERVICE JOUEUR (Joueur {idJoueur} - ATT: {att}) ---");
        int tossatt = Random.Shared.Next(1, 101);

        if (tossatt > att)
        {
            Console.WriteLine($"Service de Merde du Joueur {idJoueur} ! Faute directe.");
            pointad++;
            serviceJoueur = false; // L'adversaire récupère le service
            Thread.Sleep(1000);
            Console.Clear();
        }
        else
        {
            Console.WriteLine($"Service Réussi par le Joueur {idJoueur} !");
            echangeEnCours = true;
            tourAdversaire = true; // L'adversaire doit réceptionner
            Thread.Sleep(1000);
            Console.Clear();
        }
    }
    else
    {
        (idAdv, attad, defad, passad) = TirerStatsAdversaire();
        Console.WriteLine($"--- SERVICE ADVERSAIRE (Adversaire {idAdv} - ATT: {attad}) ---");
        int tossatt = Random.Shared.Next(1, 101);

        if (tossatt > attad)
        {
            Console.WriteLine($"L'Adversaire {idAdv} rate son service ! Faute directe.");
            point++;
            serviceJoueur = true; // Le joueur récupère le service
        }
        else
        {
            Console.WriteLine($"L'Adversaire {idAdv} réussit son service !");
            echangeEnCours = true;
            tourAdversaire = false; // Le joueur doit réceptionner
        }
    }

    Thread.Sleep(1000);
    Console.Clear();

    // Échange de balle
    while (echangeEnCours)
    {
        if (tourAdversaire)
        {
            // 1. Réception / Contrôle Adversaire
            (idAdv, attad, defad, passad) = TirerStatsAdversaire();
            int tossdef = Random.Shared.Next(1, 101);
            if (tossdef > defad)
            {
                Console.WriteLine($"L'Adversaire {idAdv} (DEF: {defad}) a raté son contrôle !");
                point++;
                serviceJoueur = true;
                Thread.Sleep(1000);
                Console.Clear();   
                break;
            }

            Console.WriteLine($"L'Adversaire {idAdv} (DEF: {defad}) réussit son contrôle.");
            Thread.Sleep(1000);
            Console.Clear();   

            // 2. Passes Adversaire
            bool passesReussies = true;
            for (int i = 1; i <= 3; i++)
            {
                (idAdv, attad, defad, passad) = TirerStatsAdversaire();
                int tosspass = Random.Shared.Next(1, 101);
                if (tosspass <= passad)
                {
                    Console.WriteLine($"Adversaire : passe {i} réussie par l'Adversaire {idAdv} (PASS: {passad})");
                    Thread.Sleep(1000);
                }
                else
                {
                    Console.WriteLine($"Adversaire : Passe {i} foirée par l'Adversaire {idAdv} (PASS: {passad}) !");
                    passesReussies = false;
                    point++;
                    serviceJoueur = true;
                    Thread.Sleep(1000);
                    Console.Clear();   
                    break;
                }
            }
            Console.Clear();   
            if (!passesReussies)
            {
                break;
            }

            // 3. Frappe Adversaire
            (idAdv, attad, defad, passad) = TirerStatsAdversaire();
            int tossatt = Random.Shared.Next(1, 101);
            if (tossatt > attad)
            {
                Console.WriteLine($"L'Adversaire {idAdv} (ATT: {attad}) a raté sa frappe ! (Hors-limites)");
                point++;
                serviceJoueur = true;
                Thread.Sleep(1000);
                Console.Clear();   
                break;
            }

            Console.WriteLine($"L'Adversaire {idAdv} (ATT: {attad}) tente une frappe et réussit !");
            Thread.Sleep(1000);
            Console.Clear();   

            // La balle passe au joueur
            tourAdversaire = false;
        }
        else
        {
            // 1. Réception Joueur
            (idJoueur, att, def, pass) = TirerStatsJoueur();
            int tossdef = Random.Shared.Next(1, 101);
            if (tossdef > def)
            {
                Console.WriteLine($"Le Joueur {idJoueur} (DEF: {def}) a raté la réception !");
                pointad++;
                serviceJoueur = false;
                Thread.Sleep(1000);
                Console.Clear();   
                break;
            }

            Console.WriteLine($"Réception réussie par le Joueur {idJoueur} (DEF: {def}) !");
            Thread.Sleep(1000);
            Console.Clear();   

            // 2. Passes Joueur
            bool passesReussies = true;
            for (int i = 1; i <= 3; i++)
            {
                (idJoueur, att, def, pass) = TirerStatsJoueur();
                int tosspass = Random.Shared.Next(1, 101);
                if (tosspass <= pass)
                {
                    Console.WriteLine($"Votre équipe : passe {i} réussie par le Joueur {idJoueur} (PASS: {pass})");
                    Thread.Sleep(1000);
                }
                else
                {
                    Console.WriteLine($"Votre équipe : Passe {i} foirée par le Joueur {idJoueur} (PASS: {pass}) !");
                    passesReussies = false;
                    pointad++;
                    serviceJoueur = false;
                    Thread.Sleep(1000);
                    Console.Clear();   
                    break;
                }
            }
            Console.Clear();   
            if (!passesReussies)
            {
                break;
            }

            // 3. Frappe Joueur
            (idJoueur, att, def, pass) = TirerStatsJoueur();
            int tossatt = Random.Shared.Next(1, 101);
            if (tossatt > att)
            {
                Console.WriteLine($"Le Joueur {idJoueur} (ATT: {att}) a raté sa frappe ! (Hors-limites)");
                pointad++;
                serviceJoueur = false;
                Thread.Sleep(1000);
                Console.Clear();   
                break;
            }

            Console.WriteLine($"Attaque réussie par le Joueur {idJoueur} (ATT: {att}) !");
            Thread.Sleep(1000);
            Console.Clear();   

            // La balle à l'adversaire
            tourAdversaire = true;
        }
    }

    // Affichage  du score 
    Thread.Sleep(1000);
    Console.WriteLine($"\n--- SCORE : Joueur {point} - {pointad} IA ---\n");
    Thread.Sleep(2000);
    Console.Clear();
}

// Fin du match
if (point >= 21)
{
    Console.WriteLine($"Vous avez giflé votre adversaire {point} à {pointad} !");
}
else
{
    Console.WriteLine($"Vous êtes catastrophique, vous avez perdu {point} à {pointad}.");
}

