using System.Linq;
using System;
using System.Collections.Generic;

namespace csharp_opdracht19
{
    class Klant
    {
        private int id;
        private string naam;
        private string telefoonnummer;

        public Klant(int id, string naam, string telefoonnummer)
        {
            this.id = id;
            this.naam = naam;
            this.telefoonnummer = telefoonnummer;
        }

        public int Id
        {
            get { return id; }
        }

        public string Naam
        {
            get { return naam; }
        }

        public string Telefoonnummer
        {
            get { return telefoonnummer; }
        }
         
        public static List<Klant> Initialiseer()
        {
            List<Klant> klanten = new List<Klant>();
            klanten.Add(new Klant(1, "Marijke", "0612345678"));
            klanten.Add(new Klant(2, "Jan", "0612345677"));
            klanten.Add(new Klant(3, "Tim", "0612345666"));
            klanten.Add(new Klant(4, "Matt", "0612345555"));
            klanten.Add(new Klant(5, "Jeff", "0612344444"));
            return klanten;
        }
    }
}