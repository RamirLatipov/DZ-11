using System.Reflection;
using Lab13.Bank;
using Lab13.Buildings;

namespace Lab14;

class Program
{
    static void Main()
    {
        Console.WriteLine("Глава 14. Ввод не требуется.");

        Console.WriteLine("\nУпражнение 14.1. Условный вызов DumpToScreen.");
        Console.WriteLine("В Debug данные счёта выводятся, в Release вызов пропускается.");
        BankAccount account = new BankAccount("Иван Петров", AccountType.Savings);
        account.Deposit(1500);
        account.DumpToScreen();

        Console.WriteLine("\nУпражнение 14.2. Сведения о разработчике класса Rational.");
        Rational fraction = new Rational(2, 4);
        Console.WriteLine($"После сокращения 2/4 получаем {fraction}.");

        // Считываем все атрибуты разработчиков, указанные над классом.
        foreach (DeveloperInfoAttribute info in typeof(Rational).GetCustomAttributes<DeveloperInfoAttribute>())
        {
            Console.WriteLine($"Разработчик — {info.Name}");
            if (info.Date != null)
                Console.WriteLine($"Дата разработки — {info.Date}");
        }

        Console.WriteLine("\nДомашнее задание 14.1. Сведения о классе Building.");
        BuildingInfoAttribute? buildingInfo = typeof(Building).GetCustomAttribute<BuildingInfoAttribute>();
        if (buildingInfo != null)
        {
            Console.WriteLine($"Разработчик — {buildingInfo.Developer}");
            Console.WriteLine($"Организация — {buildingInfo.Organization}");
        }
    }
}
