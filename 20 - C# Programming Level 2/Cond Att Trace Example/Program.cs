 #define bobo
#define hamo

using System;
using System.Diagnostics;

public class TraceExample
{
    [Conditional("bobo")]
    public static void LogTrace(string message)
    {
        Console.WriteLine($"[TRACE] {message}");
    }

    [Conditional("hamo")]
    public static void LogTrace2(string message)
    {
        Console.WriteLine($"[TRACE2] {message}");
    }

    public static void Main()
    {
        LogTrace("This trace message will only be included if koko symbol is defined.");
        LogTrace2("This trace2 message will only be included if Abass symbol is defined.");

        Console.WriteLine("Rest of the program.");

        Console.ReadLine();
    }
}
