using System;

namespace TASK4;

public class Product
{

public string Name{get; set;}=string.Empty;
public double Price{get; set;}
public int Quantity{get; set;}

public void PrintInfo()
    {
        System.Console.WriteLine($"{Name} : price - {Price} , quantity - {Quantity} pcs");
    }

}
