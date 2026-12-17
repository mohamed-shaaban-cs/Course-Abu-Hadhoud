using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Web;
using Microsoft.Win32;

class Program
{
    class User
    {
        string UserName { get; }
        string Password { get; }

        public User(string userName, string password)
        {
            UserName = userName;
            Password = password;
        }
    }
    static void Main()
    {
        //string KeyPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\MySoftware";
        string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\MySoftware";
        string ValueName = "MyValue";
        string Value = "Mohamed Data";

        string ValueName2 = "CurrentUser";
        User user = new User("Mohamed", "1234");

        try
        {
            Registry.SetValue(KeyPath, ValueName, Value);

            Console.WriteLine($"Value {ValueName} Successfully Writen in the Registry.");
        }
        catch(Exception ex)
        {
            Console.WriteLine($"error an occurred : {ex.ToString()}");
        }
    }
}