using System;

class Program
{

    // Define a Func delegate for squaring a number

    delegate  bool predicate<in T>(T x);

    static predicate<int> dlIsOdd = IsOdd;

        
    static Predicate <int> IsEvenPredicate =  /* paramertarz */ (x) => /* Return value Or Logic of the method */ (x % 2 == 0);

    // Define a method that squares a number
    static bool IsEven(int x)
    {
        return (x % 2 == 0);
    }
    static bool IsOdd(int x)
    {
        return (x % 2 != 0);
    }

    static void Main()
    {
        // Use the IsEven Func to square the number 5
        bool result = IsEvenPredicate(5);

        // Print the result
        Console.WriteLine("Is Number 5  Even ?  " + result);
        // Use the IsOdd Func to check if the number 5 is odd
        bool result2 = dlIsOdd(5);

        // Print the result
        Console.WriteLine("Is Number 5  Odd ?  " + result2);
        Console.ReadKey();

    }
}
