namespace Packt.Shared;

public class ImmutablePerson
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
}

public record ImmutableVehicle
{
    public int Wheels { get; set; }
    public string? Color { get; set; }
    public string? Brand { get; set; }
}

// Simpler syntax to define a record that auto-generates the properties,
// constructor, and deconstruct method.
public record ImmutableAnimal(string Name, string Species);