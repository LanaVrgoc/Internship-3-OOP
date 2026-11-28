class Person : Entity
{
    public string FirstName;
    public string LastName;
    public int BirthYear;

    public Person(string firstName, string lastName, int birthYear)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }
}