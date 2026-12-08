namespace csharp_opdracht16;

class Rekenmachine
{
    public static float Optellen(float eerste, float tweede) => eerste + tweede;
    public static float Aftrekken(float eerste, float tweede) => eerste - tweede;
    public static float Vermenigvuldigen(float eerste, float tweede) => eerste * tweede;
    public static float Delen(float eerste, float tweede) => eerste / tweede;
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Vul het eerste getal in: ");
        float eerste = float.Parse(Console.ReadLine());

        Console.WriteLine("Vul het tweede getal in: ");
        float tweede = float.Parse(Console.ReadLine());

        Console.WriteLine("wil je 1 = optellen & aftrekken, 2 = optellen & vermenigvuldigen, 3 = optellen & delen;");

        if (!int.TryParse(Console.ReadLine()?.Trim(), out int keuze))
        {
            Console.WriteLine("Ongeldige keuze");
            return;
        }

        switch (keuze)
        {
            case 1:
                Console.WriteLine(Rekenmachine.Optellen(eerste, tweede));
                Console.WriteLine(Rekenmachine.Aftrekken(eerste, tweede));
                break;
            case 2:
                Console.WriteLine(Rekenmachine.Optellen(eerste, tweede));
                Console.WriteLine(Rekenmachine.Vermenigvuldigen(eerste, tweede));
                break;
            case 3:
                if (tweede == 0)
                    Console.WriteLine("kan niet delen met 0");
                else
                {
                    Console.WriteLine(Rekenmachine.Optellen(eerste, tweede));
                    Console.WriteLine(Rekenmachine.Delen(eerste, tweede));
                }
                break;
            default:
                Console.WriteLine("Ongeldige keuze");
                break;
        }
    }
}