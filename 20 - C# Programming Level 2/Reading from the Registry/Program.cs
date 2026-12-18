using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Web;
using Microsoft.Win32;

class Program
{
    class User
    {
        public string UserName { get; }
        public string Password { get; }

        public User(string userName, string password)
        {
            UserName = userName;
            Password = password;
        }
    }
    static void Main()
    {
        string KeyPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\MySoftware";
        //string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\MySoftware";

        string ValueName = "MyValue";

        string ValueName2 = "CurrentUser";

        try
        {
            //Registry.SetValue(KeyPath, ValueName2, new User("Hamo", "1234")); //Wrong way to Write Object in Registry

            //User user = Registry.GetValue(KeyPath, ValueName2, null) as User;

            //if (user != null) //it is Allways = null   
            //    Console.WriteLine($"The Value Of {ValueName2} is  username : {user.UserName} And Password {user.Password}");


            Registry.SetValue(KeyPath, ValueName, "Mohamed's Data");

            string Value = Registry.GetValue(KeyPath, ValueName, null) as string;

            if (Value != null)
                Console.WriteLine($"The Value Of {ValueName} is {Value}");

        }
        catch (Exception ex)
        {
            Console.WriteLine($"error an occurred : {ex.ToString()}");
        }
    }
}