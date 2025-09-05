namespace MP_KT8_2025;

public class BankAccount
{
    private decimal _balance;

    public decimal Balance
    {
        get => _balance;
        private set
        {
            BalanceChanged(_balance, value);
            _balance = value;
        }
    }

    public event Action<decimal, decimal>? OnBalanceChanged;

    private void BalanceChanged(decimal oldBalance, decimal newBalance)
    {
        OnBalanceChanged?.Invoke(oldBalance, newBalance);
    }

    public void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        Balance -= amount;
    }
}
