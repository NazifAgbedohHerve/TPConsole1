using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TPConsole1.UML_Metier;

namespace TPConsole1.IO
{
    public static class LecteurCSV
    {
        public static List<GrainDeBle> Charger(string cheminFichier)
        {
            var grains = new List<GrainDeBle>();

            if (!File.Exists(cheminFichier))
                throw new FileNotFoundException("Fichier introuvable.", cheminFichier);

            var lignes = File.ReadAllLines(cheminFichier);

            foreach (var ligne in lignes.Skip(1))
            {
                try
                {
                    var parties = ligne.Split(';');
                    if (parties.Length != 8)
                        throw new FormatException("Nombre de colonnes invalide.");

                    // parties[0] = nom de la variété en texte
                    string nomVariete = parties[0].Trim();
                    if (!Enum.TryParse<TypeBle>(nomVariete, ignoreCase: true, out TypeBle classe))
                        throw new FormatException($"Variété inconnue : {nomVariete}");

                    double aire = double.Parse(parties[1], CultureInfo.InvariantCulture);
                    double perimetre = double.Parse(parties[2], CultureInfo.InvariantCulture);
                    double compacite = double.Parse(parties[3], CultureInfo.InvariantCulture);
                    double longNoyau = double.Parse(parties[4], CultureInfo.InvariantCulture);
                    double largNoyau = double.Parse(parties[5], CultureInfo.InvariantCulture);
                    double coeffAsym = double.Parse(parties[6], CultureInfo.InvariantCulture);
                    double longSillon = double.Parse(parties[7], CultureInfo.InvariantCulture);

                    grains.Add(new GrainDeBle(aire, perimetre, compacite,
                        longNoyau, largNoyau, coeffAsym, longSillon, classe));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ligne ignorée : {ligne}");
                    Console.WriteLine($"Erreur : {ex.Message}");
                }
            }

            return grains;
        }
    }
}

