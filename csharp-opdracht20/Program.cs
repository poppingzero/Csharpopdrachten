using System.Linq;
using System;
using System.Collections.Generic;

namespace csharp_opdracht20;

class Program
{
    static void Main(string[] args)
    {
        List<double> invoer = new List<double>();

        while (true)
        {
            Console.WriteLine("wat zijn je cijfers tot nu toe?(typ stop om te stoppen)");
            string tekst = Console.ReadLine();

            if (tekst.ToLower() == "stop")
            {
                break;
            }

            if (double.TryParse(tekst, out double cijfer))
            {
                if (cijfer > 10 || cijfer < 0)
                {
                    Console.WriteLine("je cijfer is buiten bereik, probeer opnieuw.");
                }
                else
                {
                    invoer.Add(cijfer);
                }
            }
            else
            {
                Console.WriteLine("Dat is geen geldig cijfer, probeer opnieuw.");
            }
        }

        Console.WriteLine("Je hebt " + invoer.Count() + " cijfers ingevoerd.");
        Console.WriteLine("Gemiddelde: " + invoer.Average());
        Console.WriteLine("hoogste cijfer:" + invoer.Max());
        Console.WriteLine("laagste cijfer:" + invoer.Min());
        int voldoendes = invoer.Where(i => i >= 5.5).Count();
        Console.WriteLine("je hebt " + voldoendes + " voldoendes");
        foreach (var d in invoer.OrderByDescending(d => d) )
        {
            Console.WriteLine($"{d}");
        }
        
    }
}