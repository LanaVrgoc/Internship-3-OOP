class Shift : Entity
{
    public string Name { get; set; }
    public DateTime Date;
    public List<Employee> Members;

    public Shift(string name, DateTime date, List<Employee> members)
    {
        Name = name;
        Date = date;
        Members = members;
    }

    public void Print()
    {
        Console.WriteLine($"Smjena: {Name} {Date.ToString("yyyy-MM-dd")}");
        foreach (var employee in Members)
        {
            employee.Print();
        }
    }
}