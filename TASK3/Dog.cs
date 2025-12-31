using System;

namespace TASK3;

public class Dog
{

public string Name{get; set;}=string.Empty;
public string Breed{get; set;}=string.Empty;
public int Age{get; set;}

public void Play()
    {
        System.Console.WriteLine($"{Name} is playing.");
    }
    public void Eat()
    {
        System.Console.WriteLine($"{Name} is eating.");
    }
    public void Doginfo()
    {
        System.Console.WriteLine($"{Name} is {Breed} dog , it's age is {Age} years old.");
    }

}
