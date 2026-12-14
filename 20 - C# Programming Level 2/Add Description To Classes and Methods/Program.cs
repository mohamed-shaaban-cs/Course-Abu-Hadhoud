using System;

/// <summary>
/// This class represents a simple calculator.
/// </summary>
public class Calculator
{
    /// <summary>
    /// Adds two numbers and returns the result.
    /// </summary>
    /// <param name="a">The first number to be added.</param>
    /// <param name="b">The second number to be added.</param>
    /// <returns>The sum of the two numbers.</returns>
    public int Add(int a, int b) => a + b;


    /// <summary>
    /// Subtracts the second number from the first number and returns the result.
    /// </summary>
    /// <param name="a">The number from which to subtract.</param>
    /// <param name="b">The number to subtract.</param>
    /// <returns>The result of subtracting the second number from the first number.</returns>
    public int Subtract(int a, int b) => a - b;
    /// <summary>
    /// Divides the first number by the second number and returns the result.
    /// </summary>
    /// <param name="a">The dividend (the number to be divided).</param>
    /// <param name="b">The divisor (the number by which to divide).</param>
    /// <returns>The quotient of dividing the first number by the second number.</returns>
    /// <exception cref="System.DivideByZeroException">Thrown when <paramref name="b"/> is zero.</exception>
    public int Divide(int a, int b) => a / b;
}

class Program
{
    static void Main()
    {
        // Create an instance of the Calculator class
        Calculator myCalculator = new Calculator();

        // Example usage of the Add method
        int sum = myCalculator.Add(5, 3);


        Console.WriteLine("Sum: " + sum);

        // Example usage of the Subtract method
        int difference = myCalculator.Subtract(8, 3);
        Console.WriteLine("Difference: " + difference);

        // Example usage of the Subtract method
        int Quotient = myCalculator.Divide(12, 3);
        Console.WriteLine("Quotient: " + Quotient);

        Console.ReadKey();

    }
}
