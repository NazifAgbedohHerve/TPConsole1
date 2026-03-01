using System;
using System.Collections.Generic;
using System.Text;
using TPConsole1.UML_Metier;

namespace TPConsole1.UML_KNN
{
    public class KDNode
    {
        public GrainDeBle Point { get; set; }

        public int Axe { get; set; }

        public KDNode Gauche { get; set; }

        public KDNode Droite { get; set; }

        public KDNode(GrainDeBle point, int axe)
        {
            Point = point;
            Axe = axe;
        }
    }
}

