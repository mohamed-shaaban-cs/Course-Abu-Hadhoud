using System;

class Program
{

    // Define a Func delegate for squaring a number
     delegate int square1(int x);

    static square1 Square1 = SquareMethod;
    static Func<int, int> square = SquareMethod;

    // Define a method that squares a number
    static int SquareMethod(int x)
    {
        return x * x;
    }

    static void Main()
    {
        // Use the square Func to square the number 5
        int result = square(5);
        int result1 = Square1(6);

        // Print the result
        Console.WriteLine("The square of 5 is: " + result);
        Console.WriteLine("The square of 6 is: " + result1);
        Console.ReadKey();

    }
}
