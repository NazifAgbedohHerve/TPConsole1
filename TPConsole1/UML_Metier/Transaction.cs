using System;
using System.Collections.Generic;
using System.Text;

namespace TPConsole1.UML_Metier
{
    public class Transaction
    {
        public int IdTransaction { get; set; }
        public DateTime DateTransaction { get; set; }
        public double Montant { get; set; }

        public int IdClient { get; set; }
        public int IdFermier { get; set; }
        public int IdLot { get; set; }
    }
}
