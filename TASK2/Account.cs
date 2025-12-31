using System;

namespace TASK2;

public class Account
{

    private double _balance;
    private string owner;

    public double Balance
    {
        get
        {
            return _balance;
        }
        set
        {
            _balance = value;
        }
    }
    public string Owner
    {
        get
        {
            return owner;
        }
        set
        {
            owner = value;
        }
    }

    public void ToUp(double amount)
    {
        _balance += amount;
    }
    public void Withdraw(double amount)
    {
        _balance -= amount;
    }
    public void PrintBalance()
    {
        System.Console.WriteLine($"{owner} account balance : {_balance}");
    }


}
