using System;
using System.Collections.Generic;
using System.Text;
using TPConsole1.UML_KNN;
using TPConsole1.UML_Metier;


namespace TPConsole1.UML_KNN {
    public class KDTree
    {
        public KDNode Racine { get; set; }

        private const int DIMENSIONS = 7;

        public KDTree(List<GrainDeBle> points)
        {
            var copie = new List<GrainDeBle>(points);
            Racine = Construire(copie, 0);
        }

        // Méthode utile pour le classifieur
        public List<Voisin> RechercherKVoisins(GrainDeBle cible, int k, IDistance distance)
        {
            var meilleurs = new List<Voisin>();

            RechercherKPlusProchesVoisins(Racine, cible, k, distance, meilleurs);

            return meilleurs;
        }


        private KDNode Construire(List<GrainDeBle> points, int profondeur)
        {
            if (points == null || points.Count == 0)
                return null;

            int axe = profondeur % DIMENSIONS;

            // Algo de tri personnalisé
            TriParAxe(points, axe);

            int median = points.Count / 2;

            var node = new KDNode(points[median], axe);

            node.Gauche = Construire(points.GetRange(0, median), profondeur + 1);
            node.Droite = Construire(points.GetRange(median + 1, points.Count - median - 1), profondeur + 1);

            return node;
        }

        // Algorithme de tri :

        private void TriParAxe(List<GrainDeBle> points, int axe)
        {
            for (int i = 1; i < points.Count; i++)
            {
                var cle = points[i];
                double valeurCle = ObtenirValeur(cle, axe);
                int j = i - 1;

                while (j >= 0 && ObtenirValeur(points[j], axe) > valeurCle)
                {
                    points[j + 1] = points[j];
                    j--;
                }

                points[j + 1] = cle;
            }
        }

        // Méthode pour accéder à la dimension correspondante
        private double ObtenirValeur(GrainDeBle g, int axe)
        {
            return axe switch
            {
                0 => g.Aire,
                1 => g.Perimetre,
                2 => g.Compacite,
                3 => g.LongueurNoyau,
                4 => g.LargeurNoyau,
                5 => g.CoefficientAsymetrie,
                6 => g.LongueurSillon,
                _ => 0
            };
        }


        // Recherche des k plus proches voisins
        public void RechercherKPlusProchesVoisins(KDNode node,
                                       GrainDeBle cible,
                                       int k,
                                       IDistance distance,
                                       List<Voisin> meilleurs)
        {
            if (node == null)
                return;

            double d = distance.Calculer(cible, node.Point);
            AjouterVoisin(meilleurs, new Voisin(d, node.Point), k);

            int axe = node.Axe;

            double diff = ObtenirValeur(cible, axe) - ObtenirValeur(node.Point, axe);

            KDNode premier = diff < 0 ? node.Gauche : node.Droite;
            KDNode second = diff < 0 ? node.Droite : node.Gauche;

            RechercherKPlusProchesVoisins(premier, cible, k, distance, meilleurs);

            if (meilleurs.Count < k || Math.Abs(diff) < DistanceMax(meilleurs))
            {
                RechercherKPlusProchesVoisins(second, cible, k, distance, meilleurs);
            }
        }

        // Ajouter Voisin: Trouver où insérer le nouveau voisin dans la liste triée; l’insérer à la bonne position.


        private void AjouterVoisin(List<Voisin> meilleurs, Voisin nouveau, int k)
        {
            int i = 0;

            while (i < meilleurs.Count && meilleurs[i].Distance < nouveau.Distance)
                i++;

            meilleurs.Insert(i, nouveau);

            if (meilleurs.Count > k)
                meilleurs.RemoveAt(k);
        }

        // Vérifier le besoin d'explorer l’autre branche.
        private double DistanceMax(List<Voisin> meilleurs)
        {
            if (meilleurs.Count == 0)
                return double.MaxValue;

            return meilleurs[meilleurs.Count - 1].Distance;
        }


    }

}

   
    



