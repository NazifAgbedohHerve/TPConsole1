using Accord.MachineLearning.VectorMachines.Learning;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using TPConsole1.IO;
using TPConsole1.Resultats;
using TPConsole1.UML_KNN;

namespace TPConsole1.UML_Metier
{
    public class Fermier : Personne
    {
        public static string jsonPath = "db/Fermier.json";

        public List<LotDeGrain> Lots { get; set; } = new List<LotDeGrain>();

        public int Matricule { get; set; }

        // Constructeur
        public Fermier()
        {
            Lots = new List<LotDeGrain>();
        }

        public void ChargerLots()
        {
            string chemin = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "db", $"lots_{Id}.json");

            if (File.Exists(chemin))
                Lots = GestionLotsJSON.Charger(chemin);
            else
                Lots = new List<LotDeGrain>();
        }


        public override void AfficherInfos()
        {
            Console.WriteLine("=== Informations Fermier ===");
            base.AfficherInfos();
            Console.WriteLine($"Matricule : {Matricule}");
        }

        // Menu Fermier

        public void MenuFermier()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"=== MENU FERMIER ===");
                Console.WriteLine($"Bienvenue {Prenom} {Nom}");
                Console.ResetColor();

                Console.WriteLine("\n1. Afficher mes informations");
                Console.WriteLine("2. Gérer mes lots");
                Console.WriteLine("3. Ajouter un grain à un lot");
                Console.WriteLine("4. Lancer une classification sur un grain");
                Console.WriteLine("5. Voir mes transactions");
                Console.WriteLine("6. Déconnexion");

                Console.Write("\nVotre choix : ");
                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        AfficherInfos();
                        Console.ReadKey();
                        break;

                    case "2":
                        MenuGestionLots();
                        break;

                    case "3":
                        AjouterGrainALot();
                        break;

                    case "4":
                        ClassifierUnGrain();
                        break;

                    case "5":
                        AfficherMesTransactions();
                        Console.ReadKey();
                        break;

                    case "6":
                        Console.WriteLine("Déconnexion...");
                        return;

                    default:
                        Console.WriteLine("Choix invalide.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Sous menus

        private void MenuGestionLots()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Gestion des Lots ===");

                Console.WriteLine("1. Ajouter un lot");
                Console.WriteLine("2. Supprimer un lot");
                Console.WriteLine("3. Voir mes lots");
                Console.WriteLine("4. Retour");

                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        AjouterLot();
                        break;

                    case "2":
                         SupprimerLot();
                        break;

                    case "3":
                         AfficherLots();
                        break;

                    case "4":
                        return;
                }
            }
        }
        // CRUD sur les lots 
        public void AjouterLot()
        {
            Console.Clear();
            Console.WriteLine("=== Ajouter un nouveau lot ===");

            int idLot = Lots.Count > 0 ? Lots.Max(l => l.IdLot) + 1 : 1;

            LotDeGrain nouveauLot = new LotDeGrain
            {
                IdLot = idLot,
                DateRecolte = DateTime.Now,
                IdFermier = this.Id
            };

            Lots.Add(nouveauLot);

            Console.WriteLine("Lot ajouté avec succès !");
            string chemin = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "db", $"lots_{Id}.json");
            GestionLotsJSON.Sauvegarder(Lots, chemin);
        }

        public void SupprimerLot()
        {
            if (Lots.Count == 0)
            {
                Console.WriteLine("Aucun lot à supprimer.");
                Console.ReadKey();
                return;
            }

            Console.Write("Id du lot à supprimer : ");
            int id = int.Parse(Console.ReadLine());

            var lot = Lots.FirstOrDefault(l => l.IdLot == id);

            if (lot == null)
            {
                Console.WriteLine("Lot introuvable.");
            }
            else
            {
                Lots.Remove(lot);
                Console.WriteLine("Lot supprimé avec succès.");
            }

            string chemin = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "db", $"lots_{Id}.json");
            GestionLotsJSON.Sauvegarder(Lots, chemin);

            Console.ReadKey();

            
        }

        public void AfficherLots()
        {
            Console.Clear();
            Console.WriteLine("=== Mes Lots ===");

            if (Lots.Count == 0)
            {
                Console.WriteLine("Aucun lot disponible.");
                Console.ReadKey();
                return;
            }

            foreach (var lot in Lots)
            {
                Console.WriteLine($"Lot {lot.IdLot} - Date : {lot.DateRecolte.ToShortDateString()} - Nombre de grains : {lot.Grains.Count}");
            }

            Console.ReadKey();
        }

        public void AjouterGrainALot()
        {
            if (Lots.Count == 0)
            {
                Console.WriteLine("Aucun lot disponible.");
                return;
            }

            Console.Clear();
            Console.WriteLine("=== Ajouter un grain à un lot ===");

            foreach (var lot in Lots)
            {
                Console.WriteLine($"Lot {lot.IdLot} - {lot.DateRecolte.ToShortDateString()}");
            }

            Console.Write("Choisir Id du lot : ");
            int idLot = int.Parse(Console.ReadLine());

            var lotSelectionne = Lots.FirstOrDefault(l => l.IdLot == idLot);

            if (lotSelectionne == null)
            {
                Console.WriteLine("Lot introuvable.");
                return;
            }

            Console.WriteLine("\nEntrer les caractéristiques du grain :");

            Console.Write("Aire : ");
            double aire = double.Parse(Console.ReadLine(), CultureInfo.InstalledUICulture );

            Console.Write("Périmètre : ");
            double perimetre = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Compacité : ");
            double compacite = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Longueur noyau : ");
            double longueurNoyau = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Largeur noyau : ");
            double largeurNoyau = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Coefficient asymétrie : ");
            double asym = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Longueur sillon : ");
            double longueurSillon = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            GrainDeBle nouveauGrain = new GrainDeBle(
                aire,
                perimetre,
                compacite,
                longueurNoyau,
                largeurNoyau,
                asym,
                longueurSillon,
                null // classe inconnue pour l’instant
            );

            lotSelectionne.Grains.Add(nouveauGrain);
            string chemin = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "db", $"lots_{Id}.json");
            GestionLotsJSON.Sauvegarder(Lots, chemin);

            Console.WriteLine("Grain ajouté avec succès !");

            
        }

        // Afficher mes transactions de vente 
        public void AfficherMesTransactions()
        {
            Console.Clear();
            Console.WriteLine("=== Mes Transactions ===");

            string cheminTransactions = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "db", "transactions.json");

            if (!File.Exists(cheminTransactions))
            {
                Console.WriteLine("Aucune transaction enregistrée.");
                Console.ReadKey();
                return;
            }

            string json = File.ReadAllText(cheminTransactions);
            List<Transaction> toutesTransactions = JsonSerializer.Deserialize<List<Transaction>>(json)
                ?? new List<Transaction>();

            var mesTransactions = toutesTransactions
                .Where(t => t.IdFermier == this.Id)
                .ToList();

            if (mesTransactions.Count == 0)
            {
                Console.WriteLine("Aucune transaction trouvée.");
            }
            else
            {
                foreach (var t in mesTransactions)
                {
                    Console.WriteLine("----------------------------");
                    Console.WriteLine($"Transaction #{t.IdTransaction}");
                    Console.WriteLine($"Date : {t.DateTransaction}");
                    Console.WriteLine($"Montant : {t.Montant} $");
                    Console.WriteLine($"Lot : {t.IdLot}");
                }
            }

            Console.ReadKey();
        }


        // Faire les tests de classification
        private void ClassifierUnGrain()
        {
            if (Lots.Count == 0)
            {
                Console.WriteLine("Aucun lot disponible.");
                Console.ReadKey();
                return;
            }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            var train = LecteurCSV.Charger(
                Path.Combine(baseDir, "seeds_dataset_training.csv")
            );

            int k = 3;
            IDistance distance = new DistanceEuclidienne();

            var knn = new KNNClassifieur(train, k, distance);

            Console.WriteLine("Choisir un lot :");

            foreach (var lot in Lots)
                Console.WriteLine($"Lot {lot.IdLot}");

            Console.Write("Id lot : ");
            int idLot = int.Parse(Console.ReadLine());

            var lotSelectionne = Lots.FirstOrDefault(l => l.IdLot == idLot);

            if (lotSelectionne == null || lotSelectionne.Grains.Count == 0)
            {
                Console.WriteLine("Lot invalide ou vide.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nChoisir un grain :");

            for (int i = 0; i < lotSelectionne.Grains.Count; i++)
                Console.WriteLine($"{i} - Grain");

            Console.Write("Index du grain : ");
            int index = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            var grain = lotSelectionne.Grains[index];

            var prediction = knn.Predire(grain);

            grain.Classe = prediction;

            Console.WriteLine($"\nCe grain est classifié comme : {prediction}");

            Console.ReadKey();
        }



    }
    }
