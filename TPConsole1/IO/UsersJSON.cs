using System;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TPConsole1.IO
{
    public static class UsersJSON
    {
        public static void Sauvegarder<T>(List<T> donnees, string chemin)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(donnees, options);
            File.WriteAllText(chemin, json);
        }

        public static List<T> Charger<T>(string chemin)
        {
            if (!File.Exists(chemin)) return new List<T>();
            string json = File.ReadAllText(chemin).Trim();
            if (string.IsNullOrEmpty(json)) return new List<T>();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
        }
    }
}
