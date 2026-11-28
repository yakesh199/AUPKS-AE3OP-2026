using BankApp.Classes;

try
{
    var b = new BankAccount("Savings", 300);

    b.Deposit(200);
    b.Withdraw(100);

    Console.WriteLine(b.Name);
    Console.WriteLine(b.Balance);
    Console.WriteLine(b.HasPositiveBalance);
}
catch (ArgumentException a)
{
    Console.WriteLine($"error: {a.Message}");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"error: {e.Message}");
}

namespace BankApp.Classes
{
    public class BankAccount
    {
        private string name = string.Empty;

        public string Name
        {
            get => name;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
                else
                    throw new ArgumentException("Name cannot be empty", nameof(value));
            }
        }

        private decimal balance;

        public decimal Balance
        {
            get => balance;

            set
            {
                if (value >= 0)
                    balance = value;
                else
                    throw new ArgumentOutOfRangeException(nameof(value), "Balance cannot be negative");
            }
        }

        public bool HasPositiveBalance => balance > 0;

        public string Number { get; set; } = string.Empty;

        public BankAccount(string name, decimal balance)
        {
            Name = name;
            Balance = balance;
        }

        public BankAccount() : this("personal", 100)
        {
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be positive");

            Balance = balance + amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be positive");

            if (amount > balance)
                throw new InvalidOperationException("Insufficient funds");

            Balance = balance - amount;
        }
    }
}
