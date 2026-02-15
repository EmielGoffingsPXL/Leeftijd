namespace Leeftijd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Het huidige jaartal is {DateTime.Today.Year}");
            Console.Write("Wat is jou geboorte jaar? ");
            string input = Console.ReadLine();
            int geboortejaar = int.Parse(input);
            Console.WriteLine($"Jij bent momenteel {DateTime.Today.Year - geboortejaar}");
        }
    }
}
