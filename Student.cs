using System;

namespace ConsoleApp1;

public class Student

{   
    public string Name { get; set; }    
    public int Score { get; set; }      
    public double Percentage { get; set; } 

    public void Display() 
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Score: {Score}");
        Console.WriteLine($"Percentage: {Percentage}%");
        Console.WriteLine("----------------------------");
    }

   
}


