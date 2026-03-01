using Accord.Statistics;
using System;
using System.Collections.Generic;
using System.Text;

namespace TPConsole1.UML_Metier
{
    public class GrainDeBle
    {
        public double Aire { get; set; }
        public double Perimetre { get; set; }
        public double Compacite { get; set; }
        public double LongueurNoyau { get; set; }
        public double LargeurNoyau { get; set; }
        public double CoefficientAsymetrie { get; set; }
        public double LongueurSillon { get; set; }

        public TypeBle? Classe { get; set; }

        public GrainDeBle() { }

        public GrainDeBle(double aire, double perimetre, double compacite,
                double longueurNoyau, double largeurNoyau,
                double coeffAsym, double longueurSillon,
                TypeBle? classe)
        {
            Aire = aire;
            Perimetre = perimetre;
            Compacite = compacite;
            LongueurNoyau = longueurNoyau;
            LargeurNoyau = largeurNoyau;
            CoefficientAsymetrie = coeffAsym;
            LongueurSillon = longueurSillon;
            Classe = classe;
        }

        public double GetValeur(int axe)
        {
            switch (axe)
            {
                case 0: return Aire;
                case 1: return Perimetre;
                case 2: return Compacite;
                case 3: return LongueurNoyau;
                case 4: return LargeurNoyau;
                case 5: return CoefficientAsymetrie;
                case 6: return LongueurSillon;
                default: throw new ArgumentException("Axe invalide");
            }
        }

    }
}

