using Beat_Legend.Modeles;
using Beat_Legend.Core.Modeles;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Beat_Legend.Services
{
    public static class ServiceVitrine
    {
        public const int NbSlots = 6;

        // une vitrine par compte, sur cet appareil
        private static string Cle => $"vitrine_{Profil.Actuel?.Id}";   // ← avant : .Nom

        public static string?[] Charger()
        {
            var json = Preferences.Default.Get(Cle, "");
            var ids = string.IsNullOrEmpty(json)
                ? null
                : JsonSerializer.Deserialize<string?[]>(json);

            var resultat = new string?[NbSlots];
            if (ids != null)
                Array.Copy(ids, resultat, Math.Min(ids.Length, NbSlots));
            return resultat;
        }

        public static void Enregistrer(IEnumerable<Vitrine> slots)
        {
            var ids = slots.OrderBy(s => s.Index).Select(s => s.Carte?.Id).ToArray();
            Preferences.Default.Set(Cle, JsonSerializer.Serialize(ids));
        }
    }
}
