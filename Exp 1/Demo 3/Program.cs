//// Type Casting

//// Impplicit Casting -- Automatically casting
//int myInt = 9;
//double myDouble = myInt;
//Console.WriteLine(myInt);
//Console.WriteLine(myDouble);

//// Explicit Casting -- Manual Casting 
//double myDouble2 = 9.67;
//int myInt2 = (int) myDouble2;
//Console.WriteLine(myDouble2);
//Console.WriteLine(myInt2);

//int myInt3 = 15;
//double myDouble3 = 5.25;
//bool myBool3 =true;

//Console.WriteLine(Convert.ToString(myInt3));    // convert int to string
//Console.WriteLine(Convert.ToDouble(myInt3));    // convert int to double
//Console.WriteLine(Convert.ToInt32(myDouble3));  // convert double to int
//Console.WriteLine(Convert.ToString(myBool3));   // convert bool to string

//// Get User Input
//Console.WriteLine("Enter username:");
//string userName = Console.ReadLine();
//Console.WriteLine("User Name is : " + userName);

//Console.WriteLine("Enter Your Age :");
//int age = Convert.ToInt32(Console.ReadLine()); // The Console.ReadLine() method returns a string. Therefore, you cannot get information from another data type, such as int.
//Console.WriteLine("Your age is : " + age);

// ---- Operators ----
int p = 25;
int q = 2;

int sum = p + q;
int subtract = p - q;
int mul = p * q;    
float div = p / q;
float mod = p % q;
int increment = p++;
int decrement = q--;


Console.WriteLine("Sum is : " + sum);
Console.WriteLine("Subtraction :" + subtract);
Console.WriteLine("Multiplication :" + mul);
Console.WriteLine("Division :" + div);
Console.WriteLine("Modulus : " + mod);
Console.WriteLine("Increment : " + increment);
Console.WriteLine("Decrement : " + decrement);

//// Comparison Operators
//Console.WriteLine(p > q);
//Console.WriteLine(p < q);
//Console.WriteLine(p == q);
//Console.WriteLine(p != q);
//Console.WriteLine(p >= q);
//Console.WriteLine(p <= q);

//// Logical Operators
//Console.WriteLine(p > 3 && q < 10);
//Console.WriteLine(p > 3 || q < 4);
//Console.WriteLine(!(p > 3 && q < 10));

//// Math 
//Console.WriteLine(Math.Max(45, 12));
//Console.WriteLine(Math.Min(45,12));
//Console.WriteLine(Math.Sqrt(64));
//Console.WriteLine(Math.Abs(-4.7));
//Console.WriteLine(Math.Round(9.99));

//// String
//string greeting1 = "Nice to meet you!";
//Console.WriteLine(greeting1);
//Console.WriteLine(greeting1.ToUpper());
//Console.WriteLine(greeting1.ToLower());

//string txt = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
//Console.WriteLine("The length of the txt string is: " + txt.Length);

//string greeting2 = "Hello";
//string greeting = string.Concat(greeting1, greeting2);
//Console.WriteLine(greeting);

//// String Interpolation
//string fname = "Poorva";
//string lname = "Utturkar";
//string name = $"My name is : {fname} {lname}";
//Console.WriteLine(name);

//// Access Strings
//Console.WriteLine(name[1]);
//int charpos = name.IndexOf("U");
//string lastName = name.Substring(charpos);
//Console.WriteLine(lastName);
