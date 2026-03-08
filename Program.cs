using System;

class Program
{
    static void Main()
    {
        // Create an Employee object
        Employee employee = new Employee();

        // Assign values to the properties
        employee.firstName = "Sample";
        employee.lastName = "Student";

        // Call the SayName method
        employee.SayName();

        Console.ReadKey();
    }
}