class Employee : Person
{
    public string Gender {  get; set; }
    public string Position { get; set; }

    public Employee(string firstName, string lastName, int birthYear, string gender, string position)
        : base(firstName, lastName, birthYear)
    {
        Gender = gender;
        Position = position;
    }

    public void Print()
    {
        string title = Position;
        if (Position == "Sobarica/Sobar")
        {
            if (Gender == "Ženski")
                title = "Sobarica";
            else
                title = "Sobar";
        }

        Console.WriteLine($"  {title}: {FirstName} {LastName} ({BirthYear})");
    }
}