class Entity
{
    private static int lastId = 0;

    public int Id { get; set; }
    public DateTime CreatedAt;
    public DateTime UpdatedAt;

    protected Entity()
    {
        lastId++;
        Id = lastId;
        CreatedAt = DateTime.Now;
        UpdatedAt = CreatedAt;
    }

}
