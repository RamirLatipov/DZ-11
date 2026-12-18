namespace Lab14;

// Один класс может иметь несколько атрибутов DeveloperInfo.
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class DeveloperInfoAttribute : Attribute
{
    public string Name { get; }
    public string? Date { get; }

    public DeveloperInfoAttribute(string name, string? date = null)
    {
        Name = name;
        Date = date;
    }
}
