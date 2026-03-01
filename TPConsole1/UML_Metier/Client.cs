using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace TPConsole1.UML_Metier
{
    public class Client : Personne
    {
        public static string jsonPath = Path.Combine(
    AppDomain.CurrentDomain.BaseDirectory, "db", "Client.json"
);

        public override void AfficherInfos()
        {
            Console.WriteLine("=== Client ===");
            base.AfficherInfos();
        }

        //  Achat d'un lot par un client 
        /* public void AcheterLot(List<Fermier> fermiers)
        {
            Console.Clear();
            Console.WriteLine("=== Achat d'un lot ===");

            foreach (var fermier in fermiers)
            {
                foreach (var lot in fermier.Lots)
                {
                    Console.WriteLine($"Lot {lot.IdLot} | Fermier: {fermier.Nom} | Date: {lot.DateRecolte.ToShortDateString()} | Nb Grains: {lot.Grains.Count}");
                }
            }

            Console.Write("\nEntrer Id du lot à acheter : ");
            int idLot = int.Parse(Console.ReadLine());

            var fermierSelectionne = fermiers.FirstOrDefault(f => f.Lots.Any(l => l.IdLot == idLot));

            if (fermierSelectionne == null)
            {
                Console.WriteLine("Lot introuvable.");
                Console.ReadKey();
                return;
            }

            var lotAchete = fermierSelectionne.Lots.First(l => l.IdLot == idLot);

            Console.Write("Montant payé : ");
            double montant = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            string cheminTransactions = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "db", "transactions.json");

            List<Transaction> transactions = new List<Transaction>();

            if (File.Exists(cheminTransactions))
            {
                string json = File.ReadAllText(cheminTransactions);
                transactions = JsonSerializer.Deserialize<List<Transaction>>(json)
                              ?? new List<Transaction>();
            }

            int nouvelId = transactions.Count > 0 ? transactions.Max(t => t.IdTransaction) + 1 : 1;

            Transaction nouvelleTransaction = new Transaction
            {
                IdTransaction = nouvelId,
                DateTransaction = DateTime.Now,
                Montant = montant,
                IdClient = this.Id,
                IdFermier = fermierSelectionne.Id,
                IdLot = lotAchete.IdLot
            };

            transactions.Add(nouvelleTransaction);

            string nouveauJson = JsonSerializer.Serialize(transactions, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(cheminTransactions, nouveauJson);

            Console.WriteLine("Transaction effectuée avec succès !");
            fermierSelectionne.Lots.Remove(lotAchete);
            Console.ReadKey();
        }*/

        public void AcheterLot(List<Fermier> fermiers)
        {
            Console.Clear();
            Console.WriteLine("=== Achat d'un lot ===");

            // 🔹 Charger les lots des fermiers (sécurité)
            foreach (var f in fermiers)
                f.ChargerLots();

            var lotsDisponibles = fermiers
                .SelectMany(f => f.Lots, (f, lot) => new { Fermier = f, Lot = lot })
                .Where(x => x.Lot.Grains.Count > 0)
                .ToList();

            if (lotsDisponibles.Count == 0)
            {
                Console.WriteLine("Aucun lot disponible à l'achat.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nLots disponibles :");
            foreach (var item in lotsDisponibles)
            {
                Console.WriteLine(
                    $"Lot {item.Lot.IdLot} | Fermier: {item.Fermier.Nom} | " +
                    $"Date: {item.Lot.DateRecolte.ToShortDateString()} | " +
                    $"Nb Grains: {item.Lot.Grains.Count}");
            }

            Console.Write("\nEntrer l'Id du lot à acheter : ");
            if (!int.TryParse(Console.ReadLine(), out int idLot))
            {
                Console.WriteLine("Entrée invalide.");
                Console.ReadKey();
                return;
            }

            var selection = lotsDisponibles
                .FirstOrDefault(x => x.Lot.IdLot == idLot);

            if (selection == null)
            {
                Console.WriteLine("Lot introuvable.");
                Console.ReadKey();
                return;
            }

            Console.Write("Montant payé : ");
            if (!double.TryParse(Console.ReadLine(),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double montant))
            {
                Console.WriteLine("Montant invalide. Utiliser le point (.) pour les décimales.");
                Console.ReadKey();
                return;
            }

            // 🔹 Charger transactions existantes
            string cheminTransactions = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "db", "transactions.json");

            List<Transaction> transactions = new List<Transaction>();

            if (File.Exists(cheminTransactions))
            {
                string json = File.ReadAllText(cheminTransactions);
                transactions = JsonSerializer.Deserialize<List<Transaction>>(json)
                               ?? new List<Transaction>();
            }

            int nouvelId = transactions.Count > 0
                ? transactions.Max(t => t.IdTransaction) + 1
                : 1;

            Transaction nouvelleTransaction = new Transaction
            {
                IdTransaction = nouvelId,
                DateTransaction = DateTime.Now,
                Montant = montant,
                IdClient = this.Id,
                IdFermier = selection.Fermier.Id,
                IdLot = selection.Lot.IdLot
            };

            transactions.Add(nouvelleTransaction);

            // 🔹 Sauvegarder transactions
            string nouveauJson = JsonSerializer.Serialize(
                transactions,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(cheminTransactions, nouveauJson);

            // Supprimer le lot du fermier
            selection.Fermier.Lots.Remove(selection.Lot);

            // Sauvegarder les lots du fermier
            string cheminLots = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "db",
                $"lots_{selection.Fermier.Id}.json");

            GestionLotsJSON.Sauvegarder(selection.Fermier.Lots, cheminLots);

            Console.WriteLine("\nTransaction effectuée avec succès !");
            Console.ReadKey();
        }

        public void AfficherMesTransactions()
        {
            Console.Clear();
            Console.WriteLine("=== Mes Transactions ===");

            string cheminTransactions = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "db", "transactions.json");

            if (!File.Exists(cheminTransactions))
            {
                Console.WriteLine("Aucune transaction.");
                Console.ReadKey();
                return;
            }

            string json = File.ReadAllText(cheminTransactions);
            var transactions = JsonSerializer.Deserialize<List<Transaction>>(json)
                               ?? new List<Transaction>();

            var mesTransactions = transactions
                .Where(t => t.IdClient == this.Id)
                .ToList();

            if (mesTransactions.Count == 0)
            {
                Console.WriteLine("Aucune transaction trouvée.");
            }
            else
            {
                foreach (var t in mesTransactions)
                {
                    Console.WriteLine("----------------------");
                    Console.WriteLine($"Transaction #{t.IdTransaction}");
                    Console.WriteLine($"Date : {t.DateTransaction}");
                    Console.WriteLine($"Montant : {t.Montant}$");
                    Console.WriteLine($"Lot : {t.IdLot}");
                }
            }

            Console.ReadKey();
        }

        // Menu du client
        public void MenuClient(List<Fermier> fermiers)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== MENU CLIENT ===");
                Console.WriteLine($"Bienvenue {Prenom} {Nom}");
                Console.ResetColor();

                Console.WriteLine("\n1. Afficher mes informations");
                Console.WriteLine("2. Acheter un lot");
                Console.WriteLine("3. Voir mes transactions");
                Console.WriteLine("4. Déconnexion");

                Console.Write("\nVotre choix : ");
                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        AfficherInfos();
                        Console.ReadKey();
                        break;

                    case "2":
                        AcheterLot(fermiers);
                        break;

                    case "3":
                        AfficherMesTransactions();
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Choix invalide.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }

}
