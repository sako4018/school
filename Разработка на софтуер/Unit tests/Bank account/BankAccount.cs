public class BankAccount
{
    public decimal Balance{ get; private set; }

    public bool IsEmpty
    {
        get { return Balance == 0; }
    }
    public BankAccount()
    {
        Balance = 0;
    }
    public BankAccount(decimal balance)
    {
        if (balance < 0)
        {
            throw new ArgumentOutOfRangeException("balance", "Balance can not be negative");
        }
        Balance = balance;
    }
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException("amount", "Deposit must be more than 0");
        }
        Balance += amount;
    }
    public void WithDraw(decimal amount)
    {
        if(amount <= 0)
        {
            throw new ArgumentOutOfRangeException("amount", "Withdraw must be more than 0");
        }
        if(amount > Balance)
        {
            throw new InvalidOperationException("Not enough money");
        }
        Balance -= amount;
    }

}