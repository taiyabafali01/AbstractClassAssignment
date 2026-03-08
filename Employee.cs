using System;

// Employee class inherits from Person
public class Employee : Person
{
    // Implement the abstract method from Person
    public override void SayName()
    {
        Console.WriteLine("Name: " + firstName + " " + lastName);
    }
}