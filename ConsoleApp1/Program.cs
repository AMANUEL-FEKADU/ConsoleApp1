//Console.WriteLine("Hello, World!");
//Console.WriteLine("what a day it is");
//Console.Beep();
//hi
/* what
 * is going on
 * end
 */

//variables and data types
//int x = 20;
//int y = 25;
//int z = x + y;
//bool avail = true;
//double height= 8.45;
//char symbol= 'A';
//string name = "ben";
//Console.WriteLine(z);
//Console.WriteLine("The Price is: "+z+"$");
//Console.WriteLine("the height is : " + height + "cm");
//Console.WriteLine("availability: "+avail);
//Console.WriteLine("symbole" + symbol);
//Console.WriteLine("name "+name);

//constant,type casting and type
//const double pi = 3.14;

//int a = 5;
//double b =Convert.ToDouble(a);

//Console.WriteLine(pi);
//Console.WriteLine(b);
//Console.WriteLine(b.GetType());
//Console.WriteLine(a.GetType());

//// user input
//Console.Write("Enter your name: ");
//string userInput = Console.ReadLine();
//Console.Write("Enter your age: ");
//int userAge =Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("Hello, " + userInput + "!");
//Console.WriteLine("You are " + userAge + " years old.");

////string methods

//string str = "Hello, World!";
//string phNum= "123-456-7890";
//Console.WriteLine(str.ToUpper());
//Console.WriteLine(str.ToLower());
//Console.WriteLine(str.Length);
//Console.WriteLine(str.Insert(0,"@"));

//string first = str[..5];
//string last = str[7..];
//Console.WriteLine(first);
//Console.WriteLine(last);
////or
//string newfrst=str.Substring(0, 5);
//string newlast = str.Substring(7);
//Console.WriteLine(newfrst);
//Console.WriteLine(newlast);

//Console.WriteLine(phNum.Replace("-", "/"));


//if statments

//Console.Write("Enter your age: ");
//int age = Convert.ToInt32(Console.ReadLine());
//if (age<18)
//{
//    Console.WriteLine("you are not old enough");
//}
//else if(age>=55){
//    Console.WriteLine("your are out of the age range");

//}
//else
//{
//    Console.WriteLine("you'r in");
//}


// switches


//logical operator
//Console.Write("Enter your age: ");
//int age = Convert.ToInt32(Console.ReadLine());
//if (age >=18 && age <55)
//{
//    Console.WriteLine("you are old enough");
//}
//else if (age < 18 || age >= 55)
//{
//    Console.WriteLine("your are out of the age range");

//}


// while loop


//string name = "";
//while (name=="")
//{
//    Console.WriteLine("write your name");
//    name = Console.ReadLine();
//}


//for loop

//for(int i = 0; i < 10; i++)
//{
//    Console.WriteLine(i);
//}

//nested loop

//Console.Write("how many rows: ");
//int rows = Convert.ToInt32(Console.ReadLine());
//Console.Write("how many coloumns: ");
//int col = Convert.ToInt32(Console.ReadLine());
//Console.Write("symbol to use: ");
//string smb =Console.ReadLine();

//for (int i =1; i <=rows;i++)
//{
//    for (int j=1;j<=col;j++)
//    {
//        Console.Write(smb);


//    }
//    Console.WriteLine();

//}

// arrays

//string[] cars = { "bmw", "mustang", "ford" };
//Console.WriteLine(cars[2]);


//foreach


//string[] cars = { "bmw", "mustang", "ford" };


//foreach(string car in cars)
//{
//    Console.WriteLine(car);
//}


// method
static void hapybd()
{
    Console.WriteLine("happy birth day to ya");
}

hapybd();