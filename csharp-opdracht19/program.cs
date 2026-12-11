using System.Linq;
using System;
using System.Collections.Generic;

namespace csharp_opdracht19
{
    class Program
    {
        static void Main(string[] args)
        {
            
            List<Klant> klanten = Klant.Initialiseer();

            var nummer = klanten.Where(k => k.Telefoonnummer.StartsWith("0612345"));
            
            var gesorteerd = nummer.OrderBy(k => k.Naam);
            
            int cijfer = klanten.Count();

            Klant eerste = klanten.First();   

            foreach (Klant k in gesorteerd)
            {
                Console.WriteLine(k.Id + "\t" + k.Naam + "\t" + k.Telefoonnummer);
            }

            {
                Console.WriteLine($"er zijn {cijfer} klanten");
            }
            {
                Console.WriteLine($"eerste klant:{eerste.Naam}");
            }
        }
    }
}