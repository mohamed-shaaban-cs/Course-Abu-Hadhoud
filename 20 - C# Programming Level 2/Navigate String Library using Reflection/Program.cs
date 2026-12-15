using System;
using System.Linq;
using System.Reflection;
using System.Xml.Schema;

class Program
{
    static void Main()
    {
        // Get the assembly containing the System.String type
        Assembly mscorlib = typeof(string).Assembly;

        // Get the System.String type
        Type stringType = mscorlib.GetType("System.String");
        
        //Type stringType = typeof(string);  

        if(stringType != null)
        {
            Console.WriteLine($"Methods Of the {stringType.FullName} Class:\n");

            //Get Pulbic Methods of The System.String class
            var stringPublicMethods = stringType.GetMethods(BindingFlags.Public | BindingFlags.Instance).OrderBy(method => method.Name);
            foreach(var Method in stringPublicMethods)
            {
                Console.WriteLine($"\t{Method.ReturnType} {Method.Name} ({GetParametersList(Method.GetParameters())}) ");
                
            }
        }

         string GetParametersList(ParameterInfo[] parms)
        {
            return string.Join(",", parms.Select(parm => $"{parm.ParameterType} {parm.Name}"));
        }
    }
}
