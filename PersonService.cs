public class PersonService
{
    private readonly List<Person> _persons = new()
    {
        new Person(1, "Bob"),
        new Person(2, "Charles"),
        new Person(3, "Agnes")
    };

    public async Task<Person?> GetByIdAsync(int id)
    {
        await Task.Delay(200);
        return _persons.FirstOrDefault(p => p.Id == id);
    }
}

