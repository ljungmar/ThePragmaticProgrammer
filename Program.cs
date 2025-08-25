var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<PersonService>();
var app = builder.Build();

var people = new List<Person>
{
    new Person(1, "Anna"),
    new Person(2, "Marcus"),
    new Person(3, "Freja")
};

var person = (5, "Q");
app.MapGet("/", () => "Hello World");
app.MapGet("/person", () => people);
app.MapGet("/hello/{name}", (string name) => $"Hej {name}");
app.MapGet("/person/{id}", async (int id) =>
{
    person = (4, "K");
    Console.WriteLine(person);
    return person;
});
Console.WriteLine(person);
app.MapGet("/persons/{id}", async (int id, PersonService service) =>
{
    var person = await service.GetByIdAsync(id);
    return person is not null
        ? Results.Ok(person)
        : Results.NotFound();
});
app.MapGet("/delayed", async () =>
{
    await Task.Delay(5000);

    return "Hej jag svarade efter 2 sekunder";
});


(string firstName, string lastName) SplitName(string fullName)
{
    var parts = fullName.Split(' ');
    return (parts[0], parts[1]);
}

var result = SplitName("Anna Andersson");
Console.WriteLine(result.firstName);
Console.WriteLine(result.lastName);



app.Run();

public record Person(int Id, string Name);
