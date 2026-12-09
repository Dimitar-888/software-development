using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        
        Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
        Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
        Caravan caravan3 = new Caravan(3, "Adventure", 2, 6, true);

        List<Caravan> caravans = new List<Caravan>();
        caravans.Add(caravan1);
        caravans.Add(caravan2);
        caravans.Add(caravan3);

       
        Console.WriteLine("=== Всички каравани ===");
        for (int i = 0; i < caravans.Count; i++)
        {
            caravans[i].PrintInfo();
        }

       
        Console.Write("\nВъведи Id на каравана: ");
        bool isIdNumber = int.TryParse(Console.ReadLine(), out int id);

        if (isIdNumber == false)
        {
            Console.WriteLine("Невалиден формат");
        }
        else if (id <= 0)
        {
            Console.WriteLine("Id трябва да е положително");
        }
        else
        {
            Caravan? found = FindById(caravans, id);

            if (found == null)
            {
                Console.WriteLine("Няма каравана с такова Id");
            }
            else
            {
                Console.WriteLine("Намерена каравана:");
                found.PrintInfo();

               
                Console.Write("\nВъведи брой гости: ");
                bool isGuestsNumber = int.TryParse(Console.ReadLine(), out int guests);

                if (isGuestsNumber == false)
                {
                    Console.WriteLine("Невалиден формат");
                }
                else if (guests <= 0)
                {
                    Console.WriteLine("Броят гости трябва да е положителен");
                }
                else
                {
                    bool canFit = found.CanAccommodate(guests);

                    if (canFit == true)
                    {
                        Console.WriteLine("Караваната е подходяща.");

                        bool reserved = found.Reserve();
                        Console.WriteLine($"Резултат от Reserve(): {reserved}");

                        if (reserved == true)
                        {
                            Console.WriteLine("Караваната беше резервирана успешно!");
                        }
                        else
                        {
                            Console.WriteLine("Караваната вече е резервирана.");
                        }

                        found.PrintInfo();
                    }
                    else
                    {
                        Console.WriteLine("Караваната НЕ е подходяща за този брой гости.");
                    }
                }
            }
        }

      
        Console.WriteLine("\n=== Свободни каравани ===");
        List<Caravan> availableCaravans = GetAvailableCaravans(caravans);

        if (availableCaravans.Count == 0)
        {
            Console.WriteLine("Няма свободни каравани.");
        }
        else
        {
            for (int i = 0; i < availableCaravans.Count; i++)
            {
                availableCaravans[i].PrintInfo();
            }
        }

       
        Console.WriteLine("\n=== Тест на ChangeGuestsRange ===");
        bool rangeChanged = caravan1.ChangeGuestsRange(3, 6);
        Console.WriteLine($"Промяна на диапазона на caravan1 (3-6): {rangeChanged}");
        caravan1.PrintInfo();

      
        Console.Write("\nТърси каравана по част от модела: ");
        string searchInput = Console.ReadLine() ?? "";
        List<Caravan> searchResults = SearchByModel(caravans, searchInput);

        if (searchResults.Count == 0)
        {
            Console.WriteLine("Няма намерени каравани");
        }
        else
        {
            for (int i = 0; i < searchResults.Count; i++)
            {
                searchResults[i].PrintInfo();
            }
        }
    }


    static Caravan? FindById(List<Caravan> caravans, int id)
    {
        for (int i = 0; i < caravans.Count; i++)
        {
            if (caravans[i].Id == id)
            {
                return caravans[i];
            }
        }

        return null;
    }

  
    static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
    {
        List<Caravan> available = new List<Caravan>();

        for (int i = 0; i < caravans.Count; i++)
        {
            if (caravans[i].IsAvailable == true)
            {
                available.Add(caravans[i]);
            }
        }

        return available;
    }

    
    static List<Caravan> SearchByModel(List<Caravan> caravans, string searchedText)
    {
        List<Caravan> result = new List<Caravan>();

        if (string.IsNullOrWhiteSpace(searchedText))
        {
            return result;
        }

        string lowerSearch = searchedText.ToLower();

        for (int i = 0; i < caravans.Count; i++)
        {
            if (caravans[i].Model.ToLower().Contains(lowerSearch))
            {
                result.Add(caravans[i]);
            }
        }

        return result;
    }
}