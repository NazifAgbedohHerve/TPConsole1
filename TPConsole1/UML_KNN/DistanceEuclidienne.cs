using System;
using System.Collections.Generic;
using System.Text;
using TPConsole1.UML_Metier;

namespace TPConsole1.UML_KNN
{
    public class DistanceEuclidienne : IDistance
    {
        public double Calculer(GrainDeBle a, GrainDeBle b)
        {
            double somme = 0;

            for (int i = 0; i < 7; i++)
            {
                double diff = a.GetValeur(i) - b.GetValeur(i);
                somme += diff * diff;
            }

            return Math.Sqrt(somme);
        }
    }

}
