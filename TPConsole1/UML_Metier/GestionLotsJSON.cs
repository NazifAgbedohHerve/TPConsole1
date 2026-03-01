using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace TPConsole1.UML_Metier
{
    public static class GestionLotsJSON
    {
        public static void Sauvegarder(List<LotDeGrain> lots, string chemin)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(lots, options);
            File.WriteAllText(chemin, json);
        }

        public static List<LotDeGrain> Charger(string chemin)
        {
            if (!File.Exists(chemin))
                return new List<LotDeGrain>();

            string json = File.ReadAllText(chemin);
            return JsonSerializer.Deserialize<List<LotDeGrain>>(json);
        }
    }
}
