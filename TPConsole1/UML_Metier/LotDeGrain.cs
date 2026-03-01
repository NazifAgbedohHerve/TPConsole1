using System;
using System.Collections.Generic;
using System.Text;

namespace TPConsole1.UML_Metier
{
    public class LotDeGrain
    {
        public int IdLot { get; set; }
        public DateTime DateRecolte { get; set; }

        public int IdFermier { get; set; }

        public List<GrainDeBle> Grains { get; set; } = new List<GrainDeBle>();
    }
}
