class Reservation : Entity
{
    public Guest Guest;
    public Room Room;
    public DateTime CheckIn;
    public DateTime CheckOut;
    public int Nights { get; set; }
    public double TotalPrice { get; set; }
    public string Status { get; set; }

    public Reservation(Guest guest, Room room, DateTime checkIn, DateTime checkOut)
    {
        Guest = guest;
        Room = room;
        CheckIn = checkIn;
        CheckOut = checkOut;
        Nights = (checkOut - checkIn).Days;
        TotalPrice = Nights * room.Price;
        Status = "Potvrđena";
    }

    public bool CanCancel()
    {
        return Status == "Potvrđena" && (CheckIn - DateTime.Now).TotalHours > 48;
    }

    public void Cancel()
    {
        Status = "Otkazana";
        UpdatedAt = DateTime.Now;
    }

    public void Print(bool showGuest = false)
    {
        string guestName = "";
        if (showGuest)
        {
            guestName = $"{Guest.FirstName} {Guest.LastName} | ";
        }

        Console.WriteLine($"[{Id}] {guestName}Soba {Room.Number} ({Room.Category}) | {CheckIn.ToString("yyyy-MM-dd")} -> {CheckOut.ToString("yyyy-MM-dd")} | {Nights} noci | {TotalPrice.ToString("0.00").Replace('.', ',')} eura | {Status}");
    }

    public void ChangeDates(DateTime checkIn, DateTime checkOut)
    {
        CheckIn = checkIn;
        CheckOut = checkOut;
        Nights = (checkOut - checkIn).Days;
        TotalPrice = Nights * Room.Price;
        UpdatedAt = DateTime.Now;
    }

    public bool CanDelete()
    {
        return Status != "Završena" && (CheckIn - DateTime.Now).TotalHours > 48;
    }
}
