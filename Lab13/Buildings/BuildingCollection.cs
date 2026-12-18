namespace Lab13.Buildings;

public class BuildingCollection
{
    private readonly Building[] buildings = new Building[10];
    private int count;

    public void Add(Building building)
    {
        if (count == buildings.Length)
            throw new InvalidOperationException("В массиве уже 10 зданий.");

        buildings[count] = building;
        count++;
    }

    // Номер здания может отличаться от его индекса в массиве.
    public Building this[int number]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (buildings[i].Number == number)
                    return buildings[i];
            }

            throw new KeyNotFoundException($"Здание №{number} не найдено.");
        }
    }
}
