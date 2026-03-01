using Accord.Math;
using System.Diagnostics;
using TPConsole1.IO;
using TPConsole1.Resultats;
using TPConsole1.UML_KNN;
using TPConsole1.UML_Metier;


internal class Program
{
    private static void Main(string[] args)
    {

        // Menu principal
        DisplayWelcomeMessage();
    }

    // Le Menu d'acceuil
    static void DisplayWelcomeMessage()
    {
        while (true) { 

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=======================================================");
        Console.WriteLine("==   Bienvenue dans l'application de classification   ==");
        Console.WriteLine("==              des grains de blé (KNN)               ==");
        Console.WriteLine("=======================================================");
        Console.ResetColor();
        Console.WriteLine("\nVeuillez vous connecter pour commencer.\n");
        Console.WriteLine("Choisir le type d'utilisateur: ");
        Console.WriteLine("\t1- Administrateur");
        Console.WriteLine("\t2- Fermier");
        Console.WriteLine("\t3- Client");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Option: ");
        Console.ResetColor();

        string choix = Console.ReadLine();
        Console.WriteLine();

        switch (choix)
        {
            case "1":
                ConnexionUtilisateur(Administrateur.jsonPath, "Administrateur");
                break;
            case "2":
                ConnexionUtilisateur(Fermier.jsonPath, "Fermier");
                break;
            case "3":
                ConnexionUtilisateur(Client.jsonPath, "Client");
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Choix invalide. Réessayez.");
                DisplayWelcomeMessage();
                break;
        }

        }
    }

    // Redirection vers le menu correspondant 
    static void RedirigerVersMenu(object user, string role)
    {
        switch (role)
        {
            case "Administrateur":
                ((Administrateur)user).MenuAdministrateur();
                break;
            case "Fermier":
                var fermier = (Fermier)user;
                fermier.ChargerLots();
                fermier.MenuFermier();
                break;
            case "Client":
                var fermiers = UsersJSON.Charger<Fermier>(Fermier.jsonPath);
                foreach (var f in fermiers)
                    f.ChargerLots();
                ((Client)user).MenuClient(fermiers);
                break;
                break;
        }
    }

    // Authentification 
    static T AuthentifierUtilisateur<T>(string jsonPath, string nom, string mdp) where T : Personne
    {
        var utilisateurs = UsersJSON.Charger<T>(jsonPath);
        Console.WriteLine($"Nb utilisateurs chargés : {utilisateurs.Count}");
        foreach (var u in utilisateurs)
            Console.WriteLine($"  Nom: '{u.Nom}' | MDP: '{u.MotDePasse}'");
        Console.WriteLine($"  Recherche: nom='{nom}' mdp='{mdp}'");

        return utilisateurs.FirstOrDefault(u =>
            u.Nom == nom && u.MotDePasse == mdp);
    }

    static void ConnexionUtilisateur(string jsonPath, string role)
    {
        
        if (!File.Exists(jsonPath))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Erreur : Fichier {role} introuvable.");
            Console.WriteLine($"Chemin cherché : {jsonPath}");
            Console.ResetColor();
            Thread.Sleep(2000);
            return;
        }

        int tentatives = 2;
        while (tentatives > 0)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"=== Connexion {role} ===");
            Console.ResetColor();

            Console.Write("Nom d'utilisateur : ");
            string nom = Console.ReadLine()?.Trim();
            Console.Write("Mot de passe : ");
            string mdp = Console.ReadLine()?.Trim();

            object user = role switch
            {
                "Administrateur" => AuthentifierUtilisateur<Administrateur>(jsonPath, nom, mdp),
                "Fermier" => AuthentifierUtilisateur<Fermier>(jsonPath, nom, mdp),
                "Client" => AuthentifierUtilisateur<Client>(jsonPath, nom, mdp),
                _ => null
            };

            if (user != null)
            {
                RedirigerVersMenu(user, role);
                return;
            }

            tentatives--;
            if (tentatives > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nIdentifiants incorrects. Il vous reste 1 tentative.");
                Console.ResetColor();
                Console.ReadKey();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nÉchec de la connexion. Retour au menu principal...");
                Console.ResetColor();
                Thread.Sleep(2000);
            }
        }
    }
}