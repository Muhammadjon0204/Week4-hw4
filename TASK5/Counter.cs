using System;

namespace TASK5;

public class Counter
{

    public int value;
    public Counter(){}
    public Counter(int value)
    {
        this.value=value;
    }
    public void Decrement()
    {
        if (value >= 1)
        {
            value-=1;
        }
    }
    public void Reset()
    {
        value=0;
    }
    public void Print()
    {
        System.Console.WriteLine($"Value : {value}");
    }
}
