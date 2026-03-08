using System;

// Abstract class called Person
public abstract class Person
{
    // Property for first name
    public string firstName { get; set; } = "";

    // Property for last name
    public string lastName { get; set; } = "";

    // Abstract method to be implemented in the child class
    public abstract void SayName();
}