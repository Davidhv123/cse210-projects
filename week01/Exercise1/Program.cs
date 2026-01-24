using System;

class Program
{
    static void Main(string[] args)
    {
        // excersice 1
        Console.Write("What is your first name? ");
        string firstName = Console.ReadLine().Trim();

        Console.Write("What is your last name? ");
        string lastName = Console.ReadLine().Trim();

        Console.WriteLine($"Your name is {lastName}, {firstName} {lastName}.");
        
    }
}