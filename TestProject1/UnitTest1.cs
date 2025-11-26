namespace TestProject1;

public class Tests
{
    [Test]
    public void Test1()
    {
        var persons = new Persons([
            new Person("1", new Name("foo")),
            new Person("2", null),
            new Person("3", new Name("bar"))
        ]);

        var names = persons.Names;

        Assert.That(names.Select(name => name.Value), Is.EqualTo(["foo", "bar"]));
    }
}

public class Persons(IReadOnlyList<Person> persons)
{
    private readonly Dictionary<string, Person> _personsById = persons.ToDictionary(eachPerson => eachPerson.Id);

    public IEnumerable<Name> Names { get; } = persons.Select(person => person.Name).OfType<Name>().ToList();
}

public record Person(string Id, Name? Name);

public record Name(string Value);