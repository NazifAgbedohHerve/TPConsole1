using System;
using System.Collections.Generic;
using System.Text;
using TPConsole1.UML_Metier;


namespace TPConsole1.UML_KNN
{
    public interface IDistance
    {
        double Calculer(GrainDeBle a, GrainDeBle b);
    }

}
