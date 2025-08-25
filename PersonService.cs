public class PersonService
{
    private readonly List<Person> _persons = new()
    {
        new Person(1, "Anna"),
        new Person(2, "Marcus"),
        new Person(3, "Freja")
    };

    public async Task<Person?> GetByIdAsync(int id)
    {
        await Task.Delay(200);
        return _persons.FirstOrDefault(p => p.Id == id);
    }
}

