using System;
using System.Configuration;
using System.Runtime.Remoting.Channels;


public class Program
    {
        static void Main(string[] args)
        {

        string connectionString = ConfigurationManager.AppSettings["ConnectionString"];
        string MyName = App_Config_Example.Properties.Settings.Default.MyName;
        string YourName = ConfigurationManager.AppSettings["YourName"];
        ;
        string ConnectionString2 = ConfigurationManager.ConnectionStrings["ConnectionString2"].ConnectionString;
        string logLevel = ConfigurationManager.AppSettings["LogLevel"];
        string koko = ConfigurationManager.AppSettings["koko"];
        
        string MyDbConnection = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;

        Console.WriteLine("\nConnectionString = " + connectionString);
        Console.WriteLine("\nConnectionString = " + ConnectionString2);
        Console.WriteLine("\nlogLevel = " + logLevel);
        Console.WriteLine("\nkoko = " + koko);
        Console.WriteLine("\nMyName = " + MyName);
        Console.WriteLine("\nMyName = " + YourName);
        Console.WriteLine($"\n{MyName} will be hit {YourName}");

        Console.WriteLine("\nMyDbConnection = " + MyDbConnection);
    
        Console.ReadKey();

    }
    }

