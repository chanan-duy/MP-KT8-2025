namespace MP_KT8_2025;

public class BankAccount
{
    public decimal Balance { get; private set; }

    public event Action<decimal>? OnBalanceChanged;

    private void BalanceChanged(decimal obj)
    {
        OnBalanceChanged?.Invoke(obj);
    }

    public void Deposit(decimal amount)
    {
        Balance += amount;
        BalanceChanged(Balance);
    }

    public void Withdraw(decimal amout)
    {
        Balance -= amout;
        BalanceChanged(Balance);
    }
}
