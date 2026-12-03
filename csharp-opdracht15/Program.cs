namespace csharp_opdracht15;

class Rekenmachine
{
    public static int Optellen(int eerste, int tweede)
    {
        return eerste + tweede;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Vul het eerste getal in: ");
        int eerste = int.Parse(Console.ReadLine());

        Console.Write("Vul het tweede getal in: ");
        int tweede = int.Parse(Console.ReadLine());

        int uitkomst = Rekenmachine.Optellen(eerste, tweede);
        Console.WriteLine("De som is: " + uitkomst);
    }
}