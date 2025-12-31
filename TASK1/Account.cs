using System;

namespace TASK1;

public class Account
{

private double balance;

public Account(){}

public Account(double balance)
    {
        this.balance=balance;
    }
 
public void ToUp(double amount)
    {
        balance+=amount;
    }
    public void Withdraw(double amount)
    {
        if (balance >= amount)
        {
            balance-=amount;
        }
        else
        {
            System.Console.WriteLine("You have not enough money in your balance");
        }
    }
    public void Balance()
    {
        System.Console.WriteLine($"Your balance : {balance}");
    }

}
