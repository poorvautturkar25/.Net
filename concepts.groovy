Solid Principle:
-- object oriented design principle
-- to write maintainable, clean, reusable code.

S -- Single responsibility principle
O -- Open or close principle
L -- Liskov substitution principle
I -- Interface segregation principle
D -- Dependency Inversion principle

SRP - single responsibility principle:
-- one class should do only one job.(If a class has more than one responsibility than it's harder to maintain)
Ex. Class Student{
      Public Void SaveStudent(){
         // Student data save in DB
   }
   Public Void PrintReport(){
        //Print report 
   }
          
}
this is bad example because one class should do only one job means it is handling 2 functions at a time.

Class Student{
   public string Name{get;set}
}

Class SaveStudent(){
         // Student data save in DB
   }
Class PrintReport(){
        //Print report 
   }
          
}


O -- Open or close principle:
-- Class should be open for extension but closed for modifications.
-- you can add new features without changing existing features.

Interface  IdDiscount{
   getDiscount()
}

Class StudentDiscount : IdDiscount{
   Public getDiscount() => 10
}

Class teacherDiscount : IdDiscount{
   Public getDiscount() => 20
}
// to add new discount , create new class ,no modifications needed.

L --L -- Liskov substitution principle
-- child class should replace parent class without breaking the code
-- if B is a child of A , we should be able to use B everywhere a is used
Ex. Class Bird{
   Public Virtual Void Fly(){

   }
}

Class Ostrich : Bird{  // It is a bird but can not fly , its break behaviour
   Public override Void Fly(){

   }
} // this is wrong example 
eg . a bike should never used everywhere instead of car.
Interface IBird{} 
     interface IflyingBird{
      Void Fly();
     }
     class Sparrow : IflyingBird{
         Public Void Fly()
         {

         }
     }
     Class Ostrich : IBird
     {
      
     }

// 
I --------Interface Segregation Principle (ISP)
-- A class should not be forced to implement interfaces it does not use.
-- Instead of one big interface, create smaller, specific interfaces.
-- Clients should depend only on the methods they actually need.
// Bad example 
Interface IWorker{
   Void Work();
   Void Eat();
}

Class Robot : IWorker{
   Public Void Work(){
      // Robot working
   }

   Public Void Eat(){
      // Robot cannot eat
   }
}
/* Problem:
Robot is forced to implement Eat() even though it does not need it.*/

//Good Example
Interface IWorkable{
   Void Work();
}

Interface IEatable{
   Void Eat();
}

Class Human : IWorkable, IEatable{
   Public Void Work(){
      // Human working
   }

   Public Void Eat(){
      // Human eating
   }
}
/* Benefits:
No unnecessary methods
Cleaner code
Easier maintenance */
D ------- Dependency Inversion Principle
--High-level modules should not depend on low-level modules.
-- Both should depend on abstractions (interfaces).
-- Abstractions should not depend on details; details should depend on abstractions.
Ex . // Bad Example
Class MySQLDatabase{
   Public Void Save(){
      // Save data in MySQL
   }
}

Class StudentService{
   MySQLDatabase db = new MySQLDatabase();

   Public Void SaveStudent(){
      db.Save();
   }
}
/*Problem:
StudentService is tightly coupled to MySQLDatabase
If database changes → code must be modified*/

// Good Example
Interface IDatabase{
   Void Save();
}

Class MySQLDatabase : IDatabase{
   Public Void Save(){
      // Save data in MySQL
   }
}

Class MongoDatabase : IDatabase{
   Public Void Save(){
      // Save data in MongoDB
   }
}

Class StudentService{
   IDatabase db;

   Public StudentService(IDatabase database){
      db = database;
   }

   Public Void SaveStudent(){
      db.Save();
   }
}
/* Benefits:
Easy to switch databases
More testable
Follows Dependency Injection
*/