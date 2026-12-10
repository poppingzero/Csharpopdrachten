using System;
using System.Collections.Generic;

namespace csharp_opdracht18
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Klant> klanten = Klant.Initialiseer();

            foreach (Klant k in klanten)
            {
                Console.WriteLine(k.Id + "\t" + k.Naam + "\t" + k.Telefoonnummer);
            }
        }
    }
}