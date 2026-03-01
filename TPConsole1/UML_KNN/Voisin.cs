using System;
using System.Collections.Generic;
using System.Text;
using TPConsole1.UML_Metier;

namespace TPConsole1.UML_KNN
{
    public class Voisin
    {
        public double Distance { get; set; }
        public GrainDeBle Point { get; set; }

        public Voisin(double distance, GrainDeBle point)
        {
            Distance = distance;
            Point = point;
        }
    }

}



