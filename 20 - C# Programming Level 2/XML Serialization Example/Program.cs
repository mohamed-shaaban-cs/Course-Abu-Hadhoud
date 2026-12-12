using System;
using System.IO;
using System.Xml.Serialization;


[Serializable]
public class clsPerson
{
    public string Name { get; set; }
    public int Age { get; set; }
    public clsPerson() 
    {
    }
    public clsPerson(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

public class clsUser
{
    public string Username { get; set; }
    public string Password { get; set; }
}

class Program
{
    static void Main()
    {
        // Create an instance of the Person class
        clsPerson person = new clsPerson( "Mohammed Abu-Hadhoud" ,46) ;
        clsUser User = new clsUser { Username = "Mohamed", Password = "1234" };


        // Create an instance of the XmlSerializer class for the Person class
        XmlSerializer serializer = new XmlSerializer(typeof(clsPerson));

        // XML serialization
        using (TextWriter writer = new StreamWriter("person.xml"))
        {
            serializer.Serialize(writer, person);
        }

        // Create an instance of the XmlSerializer class for the User class
        XmlSerializer serializer1 = new XmlSerializer(typeof(clsUser));

        //XML serialization
        using(TextWriter writer = new StreamWriter("user.xml"))
        {
            serializer1.Serialize(writer, User);
        }


        using (TextReader reader = new StreamReader("user.xml"))
        {
            clsUser deserializedUser = (clsUser)serializer1.Deserialize(reader);
            Console.WriteLine($"UserName : {deserializedUser.Username} , Password Is : {deserializedUser.Password}");
        }

        
        // Deserialize the object back
        using (TextReader reader = new StreamReader("person.xml"))
        {
            clsPerson deserializedPerson = (clsPerson)serializer.Deserialize(reader);
            Console.WriteLine($"Name: {deserializedPerson.Name}, Age: {deserializedPerson.Age}");
        
            Console.ReadKey();

        
        }
    }
}

