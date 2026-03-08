// Delegates
/*1.what is delegates? and why to use ?
--> It is a typesafe reference to a method , it means it can store address of a method and call it later.
    It ia a variable that points to a function.
    Used for events handling programs in company.
    why used : Suppose you have to call one function again and again in different files which reduce its speed that time we use
               delegates , and it does not change code.
    it is meditor between function and method

    There are two types :
    1.Single cast 2. Multicast
*/


using System;
internal class Program
{
    public void function1()
    {
        Console.WriteLine("hello");
    }

    public void function2()
    {
        Console.WriteLine("hiii"); 
    }

    public void function3()
    {
        Console.WriteLine("Dear");
    }

    public delegate void myDelegate();
    public static void Main()
    {
        Program p1 = new Program();
        myDelegate d1 = new myDelegate(p1.function1);
        d1 -= p1.function2;
        d1 += p1.function3;
        {
            d1();
        }

        
    }
}


