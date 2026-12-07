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
//static void hapybd()
//{
//    Console.WriteLine("happy birth day to ya");
//}

//hapybd();

//string name = "ben";
//static void bdof(string bdboy)
//{
//    Console.WriteLine($"happy birth day to {bdboy}");
//}
//bdof(name);


//return

//using ConsoleApp1;

//static int multply(int num,int num2)
//{


//    return num * num2;
//}

//Console.Write("first num: ");
//int n1 = Convert.ToInt32(Console.ReadLine());

//Console.Write("second num: ");
//int n2 = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine(multply(n1,n2));

//classes

//class messages {

//    void hello()
//    {
//        Console.WriteLine("hello!!!");
//    }

//    void by()
//    {
//        Console.WriteLine("good by!!!");
//    }

//}


//using ConsoleApp1;

//Message msg = new();
//msg.hello();
//msg.by();


//objects
//Human h1 = new();
//h1.age = 22;
//h1.name = "tom";

//h1.hi();
//h1.year();

//class Human
//{
//    public string name;
//    public int age;

//    public void hi()
//    {
//        Console.WriteLine("hi "+name);
//    }
//    public void year()
//    {
//        Console.WriteLine($"you are {age} years old");
//    }
//}

// constructor

//Human h1 = new Human("gary",29);


//h1.hi();
//h1.year();

//class Human
//{
//    public string name;
//    public int age;

//    public Human(string name,int age)
//    {
//        this.name = name;
//        this.age = age;
//    }

//    public void hi()
//    {
//        Console.WriteLine("hi " + name);
//    }
//    public void year()
//    {
//        Console.WriteLine($"you are {age} years old");
//    }
//}


// list

//using System.Collections.Generic;

//List<string> food = new List<string>();

//food.Add("Pizza");
//food.Add("hamburger");
//food.Add("pineapple");

////Console.WriteLine(food[0]);

//food.Remove("pineapple");
//food.Insert(0,"apple");
//food.Sort();

//string[] FdArray = food.ToArray();
//foreach (string item in food)
//{
//    Console.WriteLine(item);
//}

//Console.WriteLine(food.Contains("banana"));




// list of objects

//using System.Collections.Generic;

//List<player> players = new List<player>();
//players.Add(new player("Abebe"));
//players.Add(new player("kbede"));

//foreach(player player in players)
//{
//    Console.WriteLine(player);
//}


//class player
//{
//    public string name;

//    public player(string name)
//    {
//        this.name = name;
//    }
//    public override string ToString()
//    {
//        return name;
//    }
//}


// getter and setter

//Car car = new Car(100);

//Console.WriteLine(car.Speed);


//class Car
//{
//    private int speed;
//    public Car(int speed)
//    {
//        Speed = speed;
//    }

//    public int Speed
//    {
//        get { return speed; }
//        set
//        {
//            if (value > 500)
//            {
//                speed = 500;
//            }
//            else
//            {
//                speed = value;
//            }
//        }
//    }
//}


using ConsoleApp1;
using System.Collections.Generic;

List<Product> products = new List<Product>();

products.Add(new Product(1, "apple", 345.50m));
products.Add(new Product(2, "pineapple", 155));

foreach (Product prd in products)
{
    Console.WriteLine(prd);
}

foreach (Product prd in products)
{
    if (prd.id == 2)
    {
        prd.Price = 247.60m;
    }
}

foreach (Product prd in products)
{
    Console.WriteLine(prd);
}

