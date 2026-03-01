using System.IO;
using System.Text.Json;
using TPConsole1.Resultats;

namespace TPConsole1.IO
{
    public static class ExporteurJSON
    {
        public static void Sauvegarder(ResultatGlobal resultat, string chemin)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(resultat, options);
            File.WriteAllText(chemin, json);
        }
    }
}
