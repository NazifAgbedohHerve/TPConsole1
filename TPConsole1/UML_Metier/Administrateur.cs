using System;
using System.Collections.Generic;
using System.Text;
using TPConsole1.IO;
using TPConsole1.Resultats;
using TPConsole1.UML_KNN;

namespace TPConsole1.UML_Metier
{
    public class Administrateur : Personne
    {

        public static string jsonPath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "db", "admin.json");
        public List<Fermier> Fermiers { get; set; } = new List<Fermier>();

        public KNNClassifieur ModeleKNN { get; set; }

        public void InitialiserKNN(List<GrainDeBle> donnees)
        {
            ModeleKNN = new KNNClassifieur(donnees, 3, new DistanceEuclidienne());
        }

       // Afficher les infos 
        public override void AfficherInfos()
        {
            Console.WriteLine("=== Informations Administrateur ===");
            base.AfficherInfos();
        }
        

        // CRUD sur les fermiers 
        public void AjouterFermier()
        {
            var fermiers = UsersJSON.Charger<Fermier>(Fermier.jsonPath);

            Fermier nouveau = new Fermier();

            nouveau.Id = fermiers.Count > 0 ? fermiers.Max(f => f.Id) + 1 : 1;

            Console.Write("Nom : ");
            nouveau.Nom = Console.ReadLine();

            Console.Write("Prénom : ");
            nouveau.Prenom = Console.ReadLine();

            Console.Write("Email : ");
            nouveau.Email = Console.ReadLine();

            Console.Write("Mot de passe : ");
            nouveau.MotDePasse = Console.ReadLine();

            Console.Write("Matricule : ");
            nouveau.Matricule = int.Parse(Console.ReadLine());

            fermiers.Add(nouveau);
            UsersJSON.Sauvegarder(fermiers, Fermier.jsonPath);

            Console.WriteLine("Fermier ajouté avec succès !");
            Console.ReadKey();
        }

        public void ModifierFermier()
        {
            var fermiers = UsersJSON.Charger<Fermier>(Fermier.jsonPath);

            Console.Write("ID du fermier à modifier : ");
            int id = int.Parse(Console.ReadLine());

            var fermier = fermiers.FirstOrDefault(f => f.Id == id);

            if (fermier != null)
            {
                Console.Write("Nouveau Nom : ");
                fermier.Nom = Console.ReadLine();

                Console.Write("Nouveau Prénom : ");
                fermier.Prenom = Console.ReadLine();

                Console.Write("Nouvel Email : ");
                fermier.Email = Console.ReadLine();

                Console.Write("Nouveau Mot de passe : ");
                fermier.MotDePasse = Console.ReadLine();

                Console.Write("Nouveau Matricule : ");
                fermier.Matricule = int.Parse(Console.ReadLine());

                UsersJSON.Sauvegarder(fermiers, Fermier.jsonPath);

                Console.WriteLine("Fermier modifié avec succès !");
            }
            else
            {
                Console.WriteLine("Fermier introuvable.");
            }

            Console.ReadKey();
        }

        public void SupprimerFermier()
        {
            var fermiers = UsersJSON.Charger<Fermier>(Fermier.jsonPath);

            Console.Write("ID du fermier à supprimer : ");
            int id = int.Parse(Console.ReadLine());

            var fermier = fermiers.FirstOrDefault(f => f.Id == id);

            if (fermier != null)
            {
                fermiers.Remove(fermier);
                UsersJSON.Sauvegarder(fermiers, Fermier.jsonPath);
                Console.WriteLine("Fermier supprimé avec succès !");
            }
            else
            {
                Console.WriteLine("Fermier introuvable.");
            }

            Console.ReadKey();
        }

        public void AfficherTousLesFermiers()
        {
            var fermiers = UsersJSON.Charger<Fermier>(Fermier.jsonPath);

            if (fermiers.Count == 0)
            {
                Console.WriteLine("Aucun fermier enregistré.");
            }
            else
            {
                foreach (var f in fermiers)
                {
                    Console.WriteLine("---------------------------");
                    f.AfficherInfos();
                    Console.WriteLine($"Matricule : {f.Matricule}");
                }
            }

            Console.ReadKey();
        }

        // CRUD sur les clients
        public void AjouterClient()
        {
            var clients = UsersJSON.Charger<Client>(Client.jsonPath);

            Client nouveau = new Client();
            nouveau.Id = clients.Count > 0 ? clients.Max(c => c.Id) + 1 : 1;

            Console.Write("Nom : ");
            nouveau.Nom = Console.ReadLine();

            Console.Write("Prénom : ");
            nouveau.Prenom = Console.ReadLine();

            Console.Write("Email : ");
            nouveau.Email = Console.ReadLine();

            Console.Write("Mot de passe : ");
            nouveau.MotDePasse = Console.ReadLine();

            clients.Add(nouveau);
            UsersJSON.Sauvegarder(clients, Client.jsonPath);

            Console.WriteLine("Client ajouté avec succès !");
            Console.ReadKey();
        }

        public void ModifierClient()
        {
            var clients = UsersJSON.Charger<Client>(Client.jsonPath);

            Console.Write("ID du client à modifier : ");
            int id = int.Parse(Console.ReadLine());

            var client = clients.FirstOrDefault(c => c.Id == id);

            if (client != null)
            {
                Console.Write("Nouveau Nom : ");
                client.Nom = Console.ReadLine();

                Console.Write("Nouveau Prénom : ");
                client.Prenom = Console.ReadLine();

                Console.Write("Nouvel Email : ");
                client.Email = Console.ReadLine();

                Console.Write("Nouveau Mot de passe : ");
                client.MotDePasse = Console.ReadLine();

                UsersJSON.Sauvegarder(clients, Client.jsonPath);
                Console.WriteLine("Client modifié avec succès !");
            }
            else
            {
                Console.WriteLine("Client introuvable.");
            }

            Console.ReadKey();
        }

        public void SupprimerClient()
        {
            var clients = UsersJSON.Charger<Client>(Client.jsonPath);

            Console.Write("ID du client à supprimer : ");
            int id = int.Parse(Console.ReadLine());

            var client = clients.FirstOrDefault(c => c.Id == id);

            if (client != null)
            {
                clients.Remove(client);
                UsersJSON.Sauvegarder(clients, Client.jsonPath);
                Console.WriteLine("Client supprimé avec succès !");
            }
            else
            {
                Console.WriteLine("Client introuvable.");
            }

            Console.ReadKey();
        }

        public void AfficherTousLesClients()
        {
            var clients = UsersJSON.Charger<Client>(Client.jsonPath);

            if (clients.Count == 0)
            {
                Console.WriteLine("Aucun client enregistré.");
            }
            else
            {
                foreach (var c in clients)
                {
                    Console.WriteLine("---------------------------");
                    c.AfficherInfos();
                }
            }

            Console.ReadKey();
        }

        // Menu Admin et les sous menus

        public void MenuAdministrateur()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Bienvenue, {Prenom} (Administrateur)");
                Console.ResetColor();

                Console.WriteLine("1. Afficher mes informations");
                Console.WriteLine("2. Gérer les fermiers");
                Console.WriteLine("3. Gérer les clients");
                Console.WriteLine("4. Gérer le KNN");
                Console.WriteLine("5. Déconnexion");
                Console.Write("Choix : ");

                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        Console.Clear();
                        AfficherInfos();   
                        Console.ReadKey();
                        break;

                    case "2":
                        MenuGestionFermiers();
                        break;

                    case "3":
                        MenuGestionClients();
                        break;

                    case "4": MenuGestionKNN();
                        break;

                    case "5":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Déconnexion...");
                        Console.ResetColor();
                        return;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Choix invalide.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void MenuGestionFermiers()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Gestion des Fermiers ===");

                Console.WriteLine("1. Ajouter un fermier");
                Console.WriteLine("2. Modifier un fermier");
                Console.WriteLine("3. Supprimer un fermier");
                Console.WriteLine("4. Afficher tous les fermiers");
                Console.WriteLine("5. Retour");
                Console.Write("Choix : ");

                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        AjouterFermier();
                        break;

                    case "2":
                        ModifierFermier();
                        break;

                    case "3":
                        SupprimerFermier();
                        break;

                    case "4":
                        AfficherTousLesFermiers();
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Choix invalide.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void MenuGestionClients()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Gestion des Clients ===");
                Console.WriteLine("1. Ajouter un client");
                Console.WriteLine("2. Modifier un client");
                Console.WriteLine("3. Supprimer un client");
                Console.WriteLine("4. Afficher tous les clients");
                Console.WriteLine("5. Retour");
                Console.Write("Choix : ");

                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1": AjouterClient(); break;
                    case "2": ModifierClient(); break;
                    case "3": SupprimerClient(); break;
                    case "4": AfficherTousLesClients(); break;
                    case "5": return;
                    default:
                        Console.WriteLine("Choix invalide.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void MenuGestionKNN()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Gestion du KNN ===");

                Console.WriteLine("1. Lancer la classification");
                Console.WriteLine("2. Retour");
                Console.Write("Choix : ");

                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        EvaluerModeleKNN();
                        break;
                   
                    case "2":
                        return;

                    default:
                        Console.WriteLine("Choix invalide.");
                        Console.ReadKey();
                        break;
                }
            }
        }


        //  Evaluation du model KNN
        private void EvaluerModeleKNN()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                // Demande dynamique de K
                Console.Write("Entrez la valeur de K : ");
                int k;

                while (!int.TryParse(Console.ReadLine(), out k) || k <= 0)
                {
                    Console.Write("Valeur invalide. Entrez un entier positif : ");
                }

                IDistance distance = new DistanceEuclidienne();

                // Charger Train
                var train = LecteurCSV.Charger(
                    Path.Combine(baseDir, "seeds_dataset_training.csv")
                );

                var knn = new KNNClassifieur(train, k, distance);

                // Charger Test
                var test = LecteurCSV.Charger(
                    Path.Combine(baseDir, "seeds_dataset_test.csv")
                );

                // Création de l'objet résultat
                var resultat = new ResultatGlobal
                {
                    Execution = new InfosExecution
                    {
                        DateExecution = DateTime.Now,
                        K = k,
                        DistanceUtilisee = distance.GetType().Name
                    },
                    Dataset = new InfosDBset
                    {
                        TrainingSize = train.Count,
                        TestSize = test.Count
                    },
                    Evaluation = new InfosEvaluation()
                };


                int[,] matrice = new int[3, 3];

                foreach (var grain in test)
                {
                    if (!grain.Classe.HasValue)
                        continue;

                    var prediction = knn.Predire(grain);

                    int reel = (int)grain.Classe.Value - 1;
                    int predit = (int)prediction - 1;

                    matrice[reel, predit]++;
                }

                //  Calcul de l`accuracy
                int correct = 0;

                for (int i = 0; i < 3; i++)
                    correct += matrice[i, i];

                double accuracy = (double)correct / test.Count * 100;

                //  Conversion vers int[][] 
                int[][] matriceJagged = new int[3][];

                for (int i = 0; i < 3; i++)
                {
                    matriceJagged[i] = new int[3];
                    for (int j = 0; j < 3; j++)
                    {
                        matriceJagged[i][j] = matrice[i, j];
                    }
                }

                resultat.Evaluation.Accuracy = accuracy;
                resultat.Evaluation.ConfusionMatrix = matriceJagged;

                //  Affichage des résultats
                Console.WriteLine("\n===== RESULTATS =====");
                Console.WriteLine($"Date : {resultat.Execution.DateExecution}");
                Console.WriteLine($"K : {resultat.Execution.K}");
                Console.WriteLine($"Distance : {resultat.Execution.DistanceUtilisee}");
                Console.WriteLine($"Train : {resultat.Dataset.TrainingSize}");
                Console.WriteLine($"Test : {resultat.Dataset.TestSize}");
                Console.WriteLine($"Accuracy : {resultat.Evaluation.Accuracy:F2} %");

                Console.WriteLine("\nMatrice de confusion :");
                Console.WriteLine("\tKama\tRosa\tCanadian");

                string[] noms = { "Kama", "Rosa", "Canadian" };

                for (int i = 0; i < 3; i++)
                {
                    Console.Write(noms[i] + "\t");

                    for (int j = 0; j < 3; j++)
                        Console.Write(matrice[i, j] + "\t");

                    Console.WriteLine();
                }
                Console.WriteLine("\nPrécision par classe :");

                for (int i = 0; i < 3; i++)
                {
                    int vraisPositifs = matrice[i, i];

                    int totalReels = 0;
                    for (int j = 0; j < 3; j++)
                        totalReels += matrice[i, j];

                    double precision = totalReels > 0
                        ? (double)vraisPositifs / totalReels * 100
                        : 0;

                    Console.WriteLine($"{noms[i]} : {precision:F2} %");
                }


                //  Exportation JSON
                string cheminJson = Path.Combine(
                    baseDir,
                    "resultat_classification.json"
                );

                ExporteurJSON.Sauvegarder(resultat, cheminJson);

                Console.WriteLine("\nRésultat exporté en JSON !");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }

            Console.WriteLine("\nAppuyez sur une touche...");
            Console.ReadKey();
        }
    }

}
