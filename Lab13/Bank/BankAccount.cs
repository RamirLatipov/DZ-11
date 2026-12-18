using System.Diagnostics;

namespace Lab13.Bank;

public class BankAccount
{
    private static int nextNumber = 1;
    private readonly List<BankTransaction> transactions = new List<BankTransaction>();

    public int Number { get; }
    public AccountType Type { get; }
    public string Holder { get; set; }
    public decimal Balance { get; private set; }
    public int TransactionCount => transactions.Count;

    public BankAccount(string holder, AccountType type)
    {
        Number = nextNumber++;
        Holder = holder;
        Type = type;
    }

    // Упражнение 13.2. Первая операция имеет индекс 0.
    public BankTransaction this[int index] => transactions[index];

    public bool Deposit(decimal amount)
    {
        if (amount <= 0)
            return false;

        Balance += amount;
        transactions.Add(new BankTransaction(amount));
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance)
            return false;

        Balance -= amount;
        transactions.Add(new BankTransaction(-amount));
        return true;
    }

    // Упражнение 14.1. Символ задаётся в проекте, который вызывает метод.
    [Conditional("DEBUG_ACCOUNT")]
    public void DumpToScreen()
    {
        Console.WriteLine($"Счёт №{Number}, тип счёта — {Type}");
        Console.WriteLine($"Держатель — {Holder}, баланс — {Balance} руб.");
    }
}
