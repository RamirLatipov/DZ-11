namespace Lab13.Bank;

public class BankTransaction
{
    public DateTime Date { get; }
    public decimal Amount { get; }

    public BankTransaction(decimal amount)
    {
        Date = DateTime.Now;
        Amount = amount;
    }
}
