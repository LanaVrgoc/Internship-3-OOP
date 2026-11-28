class Guest : Person
{
    public string Email { get; set; }
    public string Password { get; set; }

    public Guest(string firstName, string lastName, int birthYear, string email, string password)
        : base(firstName, lastName, birthYear)
    {
        Email = email;
        Password = password;
    }
}
