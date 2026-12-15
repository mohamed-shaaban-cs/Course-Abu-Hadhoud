using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace BinarySerializationExample
{
    [Serializable]
    public class Person
    {
        public string Name { get; set; }
        public  int Age { get; set; }
    }

    internal class Program
    {
        static void Main()
        {
            Person person = new Person { Name = "Mohamed", Age = 5 };

            BinaryFormatter formatter = new BinaryFormatter();

            //Binary Serialization
            using (FileStream stream = new FileStream("Person.bin", FileMode.Create))
            {
                formatter.Serialize(stream, person);         
            }

            //Binary Deserialization
            using(FileStream stream = new FileStream("Person.bin",FileMode.Open))
            {
                person = (Person) formatter.Deserialize(stream);

                Console.WriteLine(person.Name);
                Console.WriteLine(person.Age);
            }
        }
    }
}
