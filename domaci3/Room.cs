class Room : Entity
{
    public int Number;
    public int Floor;
    public string Category;
    public int Capacity;
    public double Price;

    public Room(int number, int floor, string category, int capacity, double price)
    {
        Number = number;
        Floor = floor;
        Category = category;
        Capacity = capacity;
        Price = price;
    }

    public bool IsFree(List<Reservation> reservations, DateTime checkIn, DateTime checkOut)
    {
        foreach (var reservation in reservations)
            if (reservation.Room == this && reservation.Status != "Otkazana" && checkIn < reservation.CheckOut && checkOut > reservation.CheckIn)
                return false;
        return true;
    }

    public void Print(List<Reservation> reservations)
    {
        int count = 0;
        foreach (var reservation in reservations)
            if (reservation.Room == this)
                count++;

        Console.WriteLine($"[{Id}] Soba {Number} | {Floor}. kat | {Category} | {Capacity} ljudi | {Price.ToString("0.00").Replace('.', ',')} eura/noć | broj rezervacija: {count}");
    }
}
