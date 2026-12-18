namespace Lab13.Buildings;

// Домашнее задание 14.1
[AttributeUsage(AttributeTargets.Class)]
public class BuildingInfoAttribute : Attribute
{
    public string Developer { get; }
    public string Organization { get; }

    public BuildingInfoAttribute(string developer, string organization)
    {
        Developer = developer;
        Organization = organization;
    }
}
