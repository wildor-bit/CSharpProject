using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter first number:");
        string num1 = Console.ReadLine();

        Console.WriteLine("Enter second number:");
        string num2 = Console.ReadLine();

        try
        {
            int a = Convert.ToInt32(num1);
            int b = Convert.ToInt32(num2);

            int answer = a / b;
            Console.WriteLine("Result: " + answer);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter only whole numbers.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("You cannot divide by zero.");
        }
        catch (Exception)
        {
            Console.WriteLine("Something went wrong.");
        }

        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();
    }
}
