using System;

class Caravan
{
    public int Id { get; set; }
    public string Model { get; set; }
    public int MinGuests { get; set; }
    public int MaxGuests { get; set; }
    public bool IsAvailable { get; set; }

    public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvailable)
    {
        Id = id;
        Model = model;
        MinGuests = minGuests;
        MaxGuests = maxGuests;
        IsAvailable = isAvailable;
    }

    
    public void PrintInfo()
    {
        Console.WriteLine($"Id: {Id} | Модел: {Model} | Гости: {MinGuests}-{MaxGuests} | Свободна: {IsAvailable}");
    }

    
    public bool CanAccommodate(int guests)
    {
        if (guests >= MinGuests && guests <= MaxGuests)
        {
            return true;
        }

        return false;
    }

    
    public bool Reserve()
    {
        if (IsAvailable == true)
        {
            IsAvailable = false;
            return true;
        }

        return false;
    }

    
    public void Release()
    {
        IsAvailable = true;
    }

   
    public static bool IsValidGuestsRange(int min, int max)
    {
        if (min > 0 && max >= min)
        {
            return true;
        }

        return false;
    }

    
    public bool ChangeGuestsRange(int newMin, int newMax)
    {
        if (IsValidGuestsRange(newMin, newMax) == true)
        {
            MinGuests = newMin;
            MaxGuests = newMax;
            return true;
        }

        return false;
    }
}