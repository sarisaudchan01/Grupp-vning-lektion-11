namespace Gruppövning_lektion_11
{
    using System;
    using System.Collections.Generic;
    class Program
    {
        static List<string> inventory = new List<string>();
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till Fabrikshanteringssystemet!");

            while (true)
            {
                Console.WriteLine("\nVälj en åtgärd:");
                Console.WriteLine("1. Lägg till produkt");
                Console.WriteLine("2. Visa inventarie");
                Console.WriteLine("3. Avsluta");

                string val = Console.ReadLine();
                switch (val)
                {
                    case "1":
                        LäggTillProdukt();
                        break;
                    case "2":
                        VisaInventarie();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Ogiltigt val. Försök igen.");
                        break;
                }
            }
        }
        static void LäggTillProdukt()
        {
        // TODO: Implementera metod för att lägga till produkt
        Redo:
            Console.Write("Lägg till produkt: ");
            string? produktinlägg = Console.ReadLine();
            if (string.IsNullOrEmpty(produktinlägg))
            {
                goto Redo; 
            }

            inventory.Add(produktinlägg);
        }
        static void VisaInventarie()
        {
            // TODO: Implementera metod för att visa inventarie

            if (inventory.Count == 0)
            {
                Console.WriteLine("Inventarien är tom.");
                return;
            }

            Console.WriteLine("Inventarie:");
            foreach (var produkt in inventory)
            {
                Console.WriteLine("- " + produkt);
            }
            
        }
    }
}
