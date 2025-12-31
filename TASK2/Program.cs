
using TASK2;

Account Heiki=new Account();
Heiki.Balance=1000;
Heiki.Owner="Heiki";

Account Personal=new Account();
Personal.Balance=0;
Personal.Owner="Personal";

System.Console.Write("Enter how much withdraw from first account to personal account : ");
double n=Convert.ToDouble(Console.ReadLine());
System.Console.WriteLine();

Heiki.Withdraw(n);
Personal.ToUp(n);

Heiki.PrintBalance();
Personal.PrintBalance();