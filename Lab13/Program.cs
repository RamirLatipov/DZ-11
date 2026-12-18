using Lab13.Bank;
using Lab13.Buildings;

namespace Lab13;

class Program
{
    static void Main()
    {
        Console.WriteLine("Глава 13. Ввод не требуется.");

        Console.WriteLine("\nУпражнение 13.1. Свойства банковского счёта.");
        BankAccount account = new BankAccount("Иван", AccountType.Current);
        Console.WriteLine($"Счёт №{account.Number}, тип — {account.Type}, держатель — {account.Holder}");
        account.Holder = "Иван Петров";
        Console.WriteLine($"Уточнили имя держателя — {account.Holder}");

        Console.WriteLine("\nУпражнение 13.2. Просмотр операций по индексу.");
        account.Deposit(1000);
        account.Withdraw(250);
        for (int i = 0; i < account.TransactionCount; i++)
        {
            BankTransaction operation = account[i];
            Console.WriteLine($"Операция [{i}] от {operation.Date:G} на сумму {operation.Amount} руб.");
        }
        Console.WriteLine($"Остаток — {account.Balance} руб.");

        Console.WriteLine("\nДомашнее задание 13.1. Свойства здания.");
        Building house = new Building(30, 10, 80, 4);
        Console.WriteLine($"Здание №{house.Number}, высота — {house.Height} м, этажей — {house.Floors}");
        Console.WriteLine($"Квартир — {house.Apartments}, подъездов — {house.Entrances}");
        house.Height = 32;
        Console.WriteLine($"После уточнения высоты до {house.Height} м высота этажа — {house.FloorHeight} м.");
        Console.WriteLine($"Квартир на этаже — {house.ApartmentsPerFloor}, в подъезде — {house.ApartmentsPerEntrance}");

        Console.WriteLine("\nДомашнее задание 13.2. Поиск здания по номеру.");
        BuildingCollection houses = new BuildingCollection();
        Building secondHouse = new Building(15, 5, 40, 2);
        houses.Add(house);
        houses.Add(secondHouse);
        Building found = houses[secondHouse.Number];
        Console.WriteLine($"Нашли здание №{found.Number}, этажей — {found.Floors}, квартир — {found.Apartments}");
    }
}
