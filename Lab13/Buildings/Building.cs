namespace Lab13.Buildings;

[BuildingInfo("Рамир", "Учебная группа")]
public class Building
{
    private static int nextNumber = 1;

    public int Number { get; } = nextNumber++;

    public double Height
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }

    public int Floors
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }

    public int Apartments
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }

    public int Entrances
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }

    public double FloorHeight => Height / Floors;
    public double ApartmentsPerEntrance => (double)Apartments / Entrances;
    public double ApartmentsPerFloor => (double)Apartments / Floors;

    public Building(double height, int floors, int apartments, int entrances)
    {
        Height = height;
        Floors = floors;
        Apartments = apartments;
        Entrances = entrances;
    }
}
