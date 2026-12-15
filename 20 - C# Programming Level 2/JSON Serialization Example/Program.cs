using System;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.IO;
//you should add refrence to the project for System.Runtime.Serialization library
using System.Runtime.Serialization.Json;

[Serializable]
public class MyClass
{
    // Will be serialized
    public int SerializedField;


    // Will not be serialized
    [NonSerialized]
    public int NonSerializedField;
}


[Serializable]
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

     [Conditional("DEBUG")]
    static public void DeserializationPerson(DataContractJsonSerializer serializer)
    {
        // Deserialize the object back
        using (FileStream stream = new FileStream("person.json", FileMode.Open))
        {
            Person deserializedPerson = (Person)serializer.ReadObject(stream);
            Console.WriteLine($"Name: {deserializedPerson.Name}, Age: {deserializedPerson.Age}");


        }
    }

}

[Serializable]
public class user
{
    public string username { get; set; }


    [NonSerialized]
    public string password;

  
}

class Program
{
    

    static void Main()
    {
        // Create an instance of the Person class
        Person person = new Person { Name = "Mohammed Abu-Hadhoud", Age = 30 };
        user user = new user { username = "Mohamed", password = "1234" };

        // JSON serializer
        DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(Person));

        DataContractJsonSerializer serializer2 = new DataContractJsonSerializer(typeof(user));


        // serialize the object 
        using (MemoryStream stream = new MemoryStream())
        {
            serializer.WriteObject(stream, person);
            string jsonString = System.Text.Encoding.UTF8.GetString(stream.ToArray());


            // Save the JSON string to a file (optional)
            File.WriteAllText("person.json", jsonString);
        }

        // Deserialize the object back
        Person.DeserializationPerson(serializer);

        // serialize the object 
        using (MemoryStream stream = new MemoryStream())
        {
            serializer2.WriteObject(stream, user);
            string jesonstring = System.Text.Encoding.UTF8.GetString(stream.ToArray());

            // save the Json string  to a File (optional)
            File.WriteAllText("user.json",jesonstring);
        }

        // Deserialize the object back
        using (FileStream file = new FileStream("user.json", FileMode.Open))
        {
            user deserializeduser = (user)serializer2.ReadObject(file);
            Console.WriteLine($"Username : {deserializeduser.username}, Password : {deserializeduser.password}");
        }
    }
}
