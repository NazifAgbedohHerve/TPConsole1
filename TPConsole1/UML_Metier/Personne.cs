using System;
using System.Collections.Generic;
using System.Text;

namespace TPConsole1.UML_Metier
{
	public abstract class Personne
	{
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string MotDePasse { get; set; }


        public virtual void AfficherInfos()
        {
            Console.WriteLine($"ID : {Id}");
            Console.WriteLine($"Nom : {Nom}");
            Console.WriteLine($"Prénom : {Prenom}");
            Console.WriteLine($"Email : {Email}");
        }


    }
}
