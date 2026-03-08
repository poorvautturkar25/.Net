//using System;

//namespace MyApplication
//{
//    class Car
//    {
//        string color = "red";

//        static void Main(string[] args)
//        {
//            Car myObj = new Car();
//            Console.WriteLine(myObj.color);
//        }
//    }
//}

// Multiple objects
//class Car
//{
//    string color = "red";
//    static void Main(string[] args)
//    {
//        Car myObj1 = new Car();
//        Car myObj2 = new Car();
//        Console.WriteLine(myObj1.color);
//        Console.WriteLine(myObj2.color);
//    }
//}

//Using Multiple Classes
//class Car
//{
//    public string color = "red";
//}
//class Program
//{
//    static void Main(String[] args)
//    {
//        Car myObj = new Car();
//        Console.WriteLine(myObj.color);
//    }
//}

//class Car
//{
//    string color = "red";
//    int maxSpeed = 200;

//    static void Main(string[] args)
//    {
//        Car myObj = new Car();
//        Console.WriteLine(myObj.color);
//        Console.WriteLine(myObj.maxSpeed);
//    }
//}

//class Car
//{
//    string model;
//    string color;
//    int year;

//    static void Main(string[] args)
//    {
//        Car Ford = new Car();
//        Ford.model = "Mustang";
//        Ford.color = "red";
//        Ford.year = 1969;

//        Car Opel = new Car();
//        Opel.model = "Astra";
//        Opel.color = "white";
//        Opel.year = 2005;

//        Console.WriteLine(Ford.model);
//        Console.WriteLine(Opel.model);
//    }
//}

//class Car
//{
//    string color;                 // field
//    int maxSpeed;                 // field
//    public void fullThrottle()    // method
//    {
//        Console.WriteLine("The car is going as fast as it can!");
//    }

//    static void Main(string[] args)
//    {
//        Car myObj = new Car();
//        myObj.fullThrottle();  // Call the method
//    }
//}

// Constructor with parameters
//class Car
//{
//    public string model;
//    public string color;
//    public int year;

//    // Create a class constructor with multiple parameters
//    public Car(string modelName, string modelColor, int modelYear)
//    {
//        model = modelName;
//        color = modelColor;
//        year = modelYear;
//    }
//    static void Main(string[] args)
//    {
//        Car Ford = new Car("Mustang", "Red", 1968);
//        Console.WriteLine(Ford.color + " " + Ford.year + " " + Ford.model);
//    }
//}

//Access Modifiers
//1.private
//class Car
//{
//    private string model = "Mustang";

//    static void Main(string[] args)
//    {
//        Car myObj = new Car();
//        Console.WriteLine(myObj.model);
//    }
//}

//2. public
//class Car
//{
//    public string model = "Mustang";
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Car myObj = new Car();
//        Console.WriteLine(myObj.model);
//    }
//}

// Properties and Encapsulation
//class Person
//{
//    private string name;

//    public string Name
//    {
//        get { return name; }
//        set { name = value; }
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        Person myObj = new Person();
//        myObj.Name = "Poorva";
//        Console.WriteLine(myObj.Name);
//    }
//}

// Using automatic properties
//class Person
//{
//    public string Name  // property
//    { get; set; }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Person myObj = new Person();
//        myObj.Name = "Liam";
//        Console.WriteLine(myObj.Name);
//    }
//}

// Inheritance
//class Vehicle  // base class (parent) 
//{
//    public string brand = "Ford";  // Vehicle field
//    public void honk()             // Vehicle method 
//    {
//        Console.WriteLine("Tuut, tuut!");
//    }
//}

//class Car : Vehicle  // derived class (child)
//{
//    public string modelName = "Mustang";  // Car field
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        // Create a myCar object
//        Car myCar = new Car();

//        // Call the honk() method (From the Vehicle class) on the myCar object
//        myCar.honk();

//        // Display the value of the brand field (from the Vehicle class) and the value of the modelName from the Car class
//        Console.WriteLine(myCar.brand + " " + myCar.modelName);
//    }
//}

// Polymorphism
//class Animal  // Base class (parent) 
//{
//    public virtual void animalSound()
//    {
//        Console.WriteLine("The animal makes a sound");
//    }
//}

//class Pig : Animal  // Derived class (child) 
//{
//    public override void animalSound()
//    {
//        Console.WriteLine("The pig says: wee wee");
//    }
//}

//class Dog : Animal  // Derived class (child) 
//{
//    public override void animalSound()
//    {
//        Console.WriteLine("The dog says: bow wow");
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Animal myAnimal = new Animal();  // Create a Animal object
//        Animal myPig = new Pig();  // Create a Pig object
//        Animal myDog = new Dog();  // Create a Dog object

//        myAnimal.animalSound();
//        myPig.animalSound();
//        myDog.animalSound();
//    }
//}

// Abstraction
//abstract class Animal
//{
//    // Abstract method (does not have a body)
//    public abstract void animalSound();
//    //Regular Method
//    public void sleep()
//    {
//        Console.WriteLine("Zzz");
//    }
//}
//// Derived class (inherit from Animal)
//class Pig : Animal
//{
//    public override void animalSound()
//    {
//        // The body of animalSound() is provided here
//        Console.WriteLine("The pig says: wee wee");
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        Pig myPig = new Pig(); // Create a Pig object
//        myPig.animalSound();  // Call the abstract method
//        myPig.sleep();  // Call the regular method
//    }
//}

// Interface
//interface IAnimal
//{
//    void animalSound(); // interface method (does not have a body)
//}

//// Pig "implements" the IAnimal interface
//class Pig : IAnimal
//{
//    public void animalSound()
//    {
//        // The body of animalSound() is provided here
//        Console.WriteLine("ThePig Says : wee wee");
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        Pig myPig = new Pig();  // Create a Pig object
//        myPig.animalSound();
//    }
//}

// Multiple Interfaces
//interface IFirstInterface
//{
//    void myMethod(); // interface method
//}

//interface ISecondInterface
//{
//    void myOtherMethod(); // interface method
//}

//// Implement multiple interfaces
//class DemoClass : IFirstInterface, ISecondInterface
//{
//    public void myMethod()
//    {
//        Console.WriteLine("Some text..");
//    }
//    public void myOtherMethod()
//    {
//        Console.WriteLine("Some other text...");
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        DemoClass myObj = new DemoClass();
//        myObj.myMethod();
//        myObj.myOtherMethod();
//    }
//}

// Enum
//class Program
//{
//    enum Level
//    {
//        Low,
//        Medium,
//        High
//    }
//    static void Main(string[] args)
//    {
//        Level myVar = Level.Medium;
//        Console.WriteLine(myVar);
//    }
//}

// Enum Values
//class Program
//{
//    enum Months
//    {
//        January,    // 0
//        February,   // 1
//        March,      // 2
//        April,      // 3
//        May,        // 4
//        June,       // 5
//        July        // 6
//    }
//    static void Main(string[] args)
//    {
//        int myNum = (int)Months.April;
//        Console.WriteLine(myNum);
//    }
//}

// Enum in a Switch Statement
//class Program
//{
//    enum Level
//    {
//        Low,
//        Medium,
//        High
//    }
//    static void Main(string[] args)
//    {
//        Level myVar = Level.Medium;
//        switch (myVar)
//        {
//            case Level.Low:
//                Console.WriteLine("Low level");
//                break;
//            case Level.Medium:
//                Console.WriteLine("Medium level");
//                break;
//            case Level.High:
//                Console.WriteLine("High level");
//                break;
//        }
//    }
//}

// Files
//using System.IO;  // include the System.IO namespace

//string writeText = "Hello World!";  // Create a text string
//File.WriteAllText("filename.txt", writeText);  // Create a file and write the content of writeText to it

//string readText = File.ReadAllText("filename.txt");  // Read the contents of the file
//Console.WriteLine(readText);  // Output the content

// Exceptions - Try..Catch
//try
//{
//    int[] myNumbers = { 1, 2, 3 };
//    Console.WriteLine(myNumbers[10]);
//}
//catch (Exception e)
//{
//    Console.WriteLine(e.Message); // Console.WriteLine("Something went wrong.");
//}

// Finally
//try
//{
//    int[] myNumbers = { 1, 2, 3 };
//    Console.WriteLine(myNumbers[10]);
//}
//catch (Exception e)
//{
//    Console.WriteLine("Something went wrong.");
//}
//finally
//{
//    Console.WriteLine("The 'try catch' is finished.");
//}

// The throw keyword
class Program
{
    static void checkAge(int age)
    {
        if (age < 18)
        {
            throw new ArithmeticException("Access denied - You must be at least 18 years old.");
        }
        else
        {
            Console.WriteLine("Access granted - You are old enough!");
        }
    }

    static void Main(string[] args)
    {
        checkAge(20);
    }
}