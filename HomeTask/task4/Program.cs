using System;

class BankAccount
{
    private int accountId;
    private decimal balance;
    private bool isFrozen;

    public string OwnerName;

    public BankAccount(int accountId, decimal balance, string ownerName)
    {
        this.accountId = accountId;
        this.balance = balance;
        OwnerName = ownerName;
        isFrozen = false;
    }

    public void Deposit(decimal amount)
    {
        if (isFrozen)
        {
            Console.WriteLine("Счет заморожен. Пополнение невозможно.");
            return;
        }

        balance = balance + amount;
        Console.WriteLine($"Пополнение на {amount}. Баланс: {balance}");
    }

    public void Withdraw(decimal amount)
    {
        if (isFrozen)
        {
            Console.WriteLine("Счет заморожен. Снятие невозможно.");
            return;
        }

        if (amount > balance)
        {
            Console.WriteLine("Недостаточно средств.");
            return;
        }

        balance = balance - amount;
        Console.WriteLine($"Снятие {amount}. Баланс: {balance}");
    }

    public void FreezeAccount()
    {
        isFrozen = true;
        Console.WriteLine("Счет заморожен.");
    }

    public void UnfreezeAccount()
    {
        isFrozen = false;
        Console.WriteLine("Счет разморожен.");
    }
}
