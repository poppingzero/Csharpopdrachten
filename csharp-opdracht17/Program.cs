namespace csharp_opdracht17;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hallo, geef mij een nummer voor de lengte van jou array");
        
        try
        {
            int user_choice = int.Parse(Console.ReadLine());
            Console.Clear();
            
            int[] user_array = new int[user_choice];
            
            for (int i = 0; i < user_choice; i++)
            {
                user_array[i] = i + 1;
                Console.WriteLine(user_array[i]);
            }
            
        }
        catch (FormatException)
        {
            Console.WriteLine("dat is niet een nummer, voer een nummer in.");
            
        }
        catch (OverflowException)
        {
            Console.WriteLine("dit is een nummer buiten de lengte bereik.");
        }
    }
}