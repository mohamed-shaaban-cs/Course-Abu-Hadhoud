using System;
using System.Linq;
using System.Reflection;

namespace MyNameSpace
{

public class MyClass
{
    public int Property1 { get; set; }

    public void Method1()
    {
        Console.WriteLine("\tMethod1 is Executed");
    }

    public void Method2(int value1, string value2)
    {
        Console.WriteLine($"\tMethod2 is Executed with parameters: {value1}, {value2}");
    }
}

    class Program
    {
        static string GetParameterList(ParameterInfo[] parameters)
        {
            return string.Join(", ", parameters.Select(parameter => $"{parameter.ParameterType} {parameter.Name}"));
        }

        static void Main()
        {
            // Get the type information for MyClass
            Type myClassType = typeof(MyClass);
            

            // Get and display information about the type
            Console.WriteLine($"Type Name: {myClassType.Name}");
            Console.WriteLine($"Full Name: {myClassType.FullName}");

            // Get the properties of MyClass
            Console.WriteLine("\nProperties:");

            foreach (var property in myClassType.GetProperties())
            {
                Console.WriteLine($"{property.PropertyType.Name} {property.Name}");
            }

            // Get the methods of MyClass
            Console.WriteLine("\nMethods:\n");
            foreach (var method in myClassType.GetMethods())
            {
                Console.WriteLine($"\t{method.ReturnType.Name} {method.Name}({GetParameterList(method.GetParameters())})");
            }

            //Type inttype= typeof(int);
            //object intInscance = Activator.CreateInstance(inttype);

            //Create and Instance of MyClassType
            object myclassInstance = Activator.CreateInstance(myClassType);

            //set the value of property1 using Reflection.
            myClassType.GetProperty("Property1").SetValue(myclassInstance, 150);
            Console.WriteLine("\nSet Porperty1 to 150 using reflection:");

            //get the vlaue of property1 using reflection.
            Console.WriteLine("Get the vlaue of property1 using reflection:");
            int Property1Value = (int)myClassType.GetProperty("Property1").GetValue(myclassInstance);
            Console.WriteLine($"Peroperty1 Value : {Property1Value}");

            //now how to execute methods using reflection:
            Console.WriteLine("\nExecuting Methods using Reflection: \n");
            myClassType.GetMethod("Method1").Invoke(myclassInstance, null);

            object[] ParametersValue = { 100, "Mohamed" };
            myClassType.GetMethod("Method2").Invoke(myclassInstance,ParametersValue);

        }
    }

}
