using System.Collections.Generic;
using System.Linq;
using TPConsole1.UML_Metier;

namespace TPConsole1.UML_KNN
{
    public class KNNClassifieur : IClassifieur
    {
        public int K { get; set; }
        public IDistance Distance { get; set; }
        public KDTree Tree { get; set; }

        public KNNClassifieur(List<GrainDeBle> donnees, int k, IDistance distance)
        {
            K = k;
            Distance = distance;
            Tree = new KDTree(donnees);
        }

        public TypeBle Predire(GrainDeBle grain)
        {
            var voisins = Tree.RechercherKVoisins(grain, K, Distance);

            return VoteMajoritaire(voisins);
        }

        private TypeBle VoteMajoritaire(List<Voisin> voisins)
        {
            var compteur = new Dictionary<TypeBle, int>();

            foreach (var voisin in voisins)
            {
                if (!voisin.Point.Classe.HasValue)
                    continue; // sécurité (ne devrait jamais arriver)

                var classe = voisin.Point.Classe.Value;

                if (!compteur.ContainsKey(classe))
                    compteur[classe] = 0;

                compteur[classe]++;
            }

            return compteur
                .OrderByDescending(x => x.Value)
                .First()
                .Key;
        }
    }
}
