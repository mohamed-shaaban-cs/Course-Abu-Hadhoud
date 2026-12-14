using System;
using System.Linq;
using System.Reflection;

class Program
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class DescriptionAttribute : Attribute
    {
        public string Description { get; }

        public DescriptionAttribute(string description)
        {
            Description = description;
        }
    }

    [Description("This is a class attribute")]
    class MyClass
    {
        [Description("This is My Method")]
        public void MyMethod()
        {
            // Method implementation
        }
    }


    static string GetParametersWithFormate(ParameterInfo[] ParametersInfo)
    {
        return string.Join(",", ParametersInfo.Select(p => $"{p.GetType().Name} {p.Name}"));
    }

    static void Main()
    {
        // Get the type of MyClass
        Type type = typeof(MyClass);

        // Get class-level attributes
        object[] classAttributes = type.GetCustomAttributes(typeof(DescriptionAttribute), false);
       
        
        foreach (DescriptionAttribute attribute in classAttributes)
        {
            Console.WriteLine($"Class Attribute: {attribute.Description}");
        }



        // Get method-level attributes
        MethodInfo methodInfo = type.GetMethod("MyMethod");
        object[] methodAttributes = methodInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
        Console.WriteLine($"\n{methodInfo.ReturnType.Name} {methodInfo.Name}({GetParametersWithFormate(methodInfo.GetParameters())})");
        foreach (DescriptionAttribute attribute in methodAttributes)
        {
            Console.WriteLine($"Description: {attribute.Description}");
        }

        Console.ReadKey();

    }
}