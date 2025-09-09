
// //     partial class Program
// // {
// //      static void Main(string[] args)
// //     {
// //         Rectangle rect= new Rectangle();
        
// //         Rectangle GetArea= new Rectangle(rect.GetArea);
        
// //         Rectangle GetPerimeter = new Rectangle(rect.GetPerimeter);
        

// //         GetArea += rect.GetPerimeter;
// //         GetArea(23.3,23.4);

// //         Rectangles rectangles = new Rectangles();

// //         Rectangles rectangles1 = rectangles.GetArea;
// //         rectangles1 += rectangles.GetPerimeter;
// //         Console.WriteLine(rectangles1());

// // //         int a=10;
// // //         int b = 23;
// // //         Console.WriteLine("Hello, World!");
// // //         Mufu Ch = new Mufu(details);
// // //         Ch.Invoke("ola", 65);
// // //         details(Ch);

// // //         Calculator cal = new Calculator();
// // //         calculatorCal cal1 = new calculatorCal (Calculator.Addition);
// // //         calculatorCal cal2 = new calculatorCal (cal.Division);
// // //         calculatorCal cal3 = new calculatorCal (Calculator.Subtraction);
// // //         calculatorCal cal4 = new calculatorCal (cal.Multiplication);
// // //         cal.CallBackAddition(cal1);
// // //         cal.CallBackDivision(cal2);
// // //         cal.CallBackSubtraction(cal3);
// // //         cal.CallBackMultiplication(cal4);


// // //         Console.WriteLine($"The sum of A and B is " + cal1 (a,b));
// // //         Console.WriteLine($"The Division of A and B is " + cal2 (a,b));
// // //         Console.WriteLine($"The subtraction of A and B is " + cal3 (a,b));
// // //         Console.WriteLine($"The Multiplication of A and B is " + cal4 (a,b));

// // //         Greet greet = new Greet();
// // //         GreetMe ga= new GreetMe (greet.Greetings);
// // //         ga.Invoke("ola");

// // //         greet.Greeting(ga);

// //     }
       
// // //     static void details(string name, int age)
// // //     {
// // //         Console.WriteLine($"Welcome {name}, your age is {age}");
// // //     }
// // //      static void details(Mufu mufu)
// // //     {
// // //         Console.WriteLine("Enter your Name");
// // //         string name = Console.ReadLine();
// // //         Console.WriteLine("Enter your Age");
// // //         int age = int.Parse(Console.ReadLine());
// // //         mufu (name,age);
// // //     }
    
// // //     public delegate void Mufu(string name, int age);

// // // public class Greet
// // // {
// // //    public void Greetings(string name)
// // //    {
// // //     Console.WriteLine($"Hello {name}");
// // //    }
// // //   public void Greeting(GreetMe greetMe)
// // //     {
// // //         Console.WriteLine("Enter your Name");
// // //         string name = Console.ReadLine();
// // //         greetMe (name);
// // //     }
// // // }

// // // public class Calculator
// // // {
       
// // //     public  int Multiplication(int a,int b)
// // //     {
// // //         return a*b;
// // //     }
// // //      public int CallBackMultiplication(calculatorCal calculatorCal)
// // //     {
// // //         Console.WriteLine("Enter value for Number 1");
// // //         int a = int.Parse(Console.ReadLine());
// // //         Console.WriteLine("Enter Value for number 2");
// // //         int b = int.Parse(Console.ReadLine());
// // //         Console.WriteLine($"{a}*{b} = {a*b}");
// // //         return a*b;
// // //     }
// // //     public  int Division(int a,int b)
// // //     {
// // //         return (a/b);
// // //     }
// // //      public int CallBackDivision(calculatorCal calculatorCal)
// // //     {
// // //         Console.WriteLine("Enter value for Number 1");
// // //         int a = int.Parse(Console.ReadLine());
// // //         Console.WriteLine("Enter Value for number 2");
// // //         int b = int.Parse(Console.ReadLine());
// // //         Console.WriteLine($"{a}/{b} = {a/b}");
// // //         return a/b;
// // //     }
// // //     public static int Addition(int a,int b)
// // //     {
// // //         return a+b;
// // //     }
// // //      public int CallBackAddition(calculatorCal calculatorCal)
// // //     {
// // //         Console.WriteLine("Enter value for Number 1");
// // //         int a = int.Parse(Console.ReadLine());
// // //         Console.WriteLine("Enter Value for number 2");
// // //         int b = int.Parse(Console.ReadLine());
// // //         Console.WriteLine($"{a}+{b} = {a+b}");
// // //         return a+b;
// // //     }
// // //     public static int Subtraction(int a,int b)
// // //     {
// // //         return a-b;
// // //     }
// // //      public int CallBackSubtraction(calculatorCal calculatorCal)
// // //     {
// // //         Console.WriteLine("Enter value for Number 1");
// // //         int a = int.Parse(Console.ReadLine());
// // //         Console.WriteLine("Enter Value for number 2");
// // //         int b = int.Parse(Console.ReadLine());
// // //         Console.WriteLine($"{a}-{b} = {a-b}");
// // //         return a-b;
// // //     }
// // // }
// // //     public delegate int calculatorCal(int a,int b);
// // //     public delegate void GreetMe(string name);

// // public class Rectangle
// // {
// //     public void GetArea(double width,double height)
// //     {
// //         Console.WriteLine($"Area is {width*height}");
// //     }
// //     public void GetPerimeter(double width,double height)
// //     {
// //         Console.WriteLine($"perimeter is {2 * (width*height)}");
// //     }
// // }
// // public class Rectangles
// // {
// //     public double GetPerimeter()
// //     {
// //         return 1;
// //     }
// //     public double GetArea()
// //     {
// //         return 2;
// //     }
// // }
// //     public delegate void rectArea ();
// //     public delegate void rectAreaReturnType (double width,double height);
// // }


//    Scheduler scheduler = new Scheduler();

//         // Start a background thread to check schedules every minute
//         new Thread(() =>
//         {
//             while (true)
//             {
//                 scheduler.SendAlarmReminderToTheUser();
//                 Thread.Sleep(60000); // check every 1 minute
//             }
//         }).Start();

//         // Main thread takes user input
//         while (true)
//         {
//             Console.WriteLine("\n📅 Add a New Schedule:");
//             Console.Write("Enter date & time (format: yyyy-MM-dd HH:mm): ");
//             string inputDateTime = Console.ReadLine();

//             Console.Write("Enter purpose of the schedule: ");
//             string purpose = Console.ReadLine();

//             if (DateTime.TryParseExact(inputDateTime, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime scheduleTime))
//             {
//                 scheduler.SetSchedule(scheduleTime, purpose);
//             }
//             else
//             {
//                 Console.WriteLine("❌ Invalid date format. Please try again.");
//             }
//         }
//program class



// // ChatGPT 4o mini

// // Log in

// // Create free account
// // You said:
// // give me an explanation about Delegate in programing language with examples
// // ChatGPT said:
// // ChatGPT
// // In programming, a delegate is a type that represents references to methods with a specific parameter list and return type. Delegates are commonly used in languages like C# to provide a way to encapsulate method references, allowing methods to be passed as parameters, assigned to variables, or invoked dynamically at runtime.

// // Key Features of Delegates
// // Type Safety: Delegates are type-safe, meaning they can only reference methods that match their signature.
// // Multicast Delegates: Delegates can reference more than one method, allowing multiple methods to be called with a single delegate invocation.
// // Anonymous Methods and Lambda Expressions: In addition to referencing named methods, delegates can also encapsulate anonymous methods or lambda expressions.
// // Example in C#
// // Here’s a basic example to illustrate the use of delegates in C#:

// // csharp
// // Copy code
// // using System;

// public class Deli
// {
// //     // Define a delegate
// //     public delegate void GreetDelegate(string name);

// //     // Method that matches the delegate signature
// //     public static void SayHello(string name)
// //     {
// //         Console.WriteLine($"Hello, {name}!");
// //     }

// //     // Another method that matches the delegate signature
// //     public static void SayGoodbye(string name)
// //     {
// //         Console.WriteLine($"Goodbye, {name}!");
// //     }

// //     public static void Main()
// //     {
// //         // Create an instance of the delegate, pointing to the SayHello method
// //         GreetDelegate greet = SayHello;
// //         greet("Alice"); // Output: Hello, Alice!

// //         // Reassign the delegate to point to another method
// //         greet = SayGoodbye;
// //         greet("Bob"); // Output: Goodbye, Bob!

// //         // Using multicast delegate
// //         greet += SayHello; // Add SayHello to the invocation list
// //         greet("Charlie"); // Output: Goodbye, Charlie!
// //                           //          Hello, Charlie!
// //     }
// // }
// // Breakdown of the Example
// // Delegate Declaration: public delegate void GreetDelegate(string name); defines a delegate that can reference methods taking a string parameter and returning void.

// // Method Matching: SayHello and SayGoodbye are methods that match the delegate's signature.

// // Delegate Instantiation: In Main, we create an instance of the GreetDelegate pointing to SayHello.

// // Reassignment: We can change which method the delegate points to by reassigning it.

// // Multicast Delegate: By using +=, we can add another method (SayHello) to the invocation list of the delegate, allowing multiple methods to be called in sequence when the delegate is invoked.

// // Use Cases
// // Event Handling: Delegates are commonly used in event-driven programming, allowing methods to be invoked in response to events.
// // Callback Functions: Delegates can be used to define callback methods that are executed after a task completes.
// // Strategy Pattern: Delegates can implement different algorithms or behaviors dynamically.
// // Conclusion
// // Delegates are a powerful feature in C# that allows for flexible and dynamic method invocation, making them essential for event handling, callbacks, and implementing various design patterns. Their type-safe nature ensures that only compatible methods can be invoked, leading to cleaner and more maintainable code.




// // Don't share sensitive info. Chats may be reviewed and used to train our models. Learn more

// // ChatGPT can make mistakes. Check important info.
// // ?

// var students = new List<Student>()
// {
//     new Student
//     {
//         Name = "Olabisi",
//         Age = 23,
//         Gender = 'M'
//     },
//     new Student
//     {
//         Name = "Ope",
//         Age = 12,
//         Gender = 'F',
//     },
//     new Student()
//     {
//         Name = "Oyeleye",
//         Age = 32,
//         Gender = 'F'
//     },
//     new Student()
//     {
//         Name = "Adeola",
//         Age = 16,
//         Gender = 'M'
//     },
//     new Student
//     {
//         Name = "Jobbs",
//         Age = 16,
//         Gender = 'M'
//     },
// };
//    MyDelegate ola =  delegate(Student student)
//    {
//         return student.Gender.Equals("IsMale20");
//    };
//    PrintAllDetails("IsMale20 students", students);
// //    PrintAllDetails("List Of Student", students);
//    MyDelegate md =  delegate(Student student)
//    {
//         return student.Gender.Equals("Male");
//    };
//    PrintAllDetails("Male students", students);



//    static void PrintAllDetails(string Title, List<Student> students)
//     {
//            foreach (var student in students)
//            {
//                 Console.WriteLine(student);
//            }
//     }

//     static void PrintAllDetailsInAll(string Title, List<Student> students, MyDelegate myFilter)
//     {
//        foreach (var student in students)
//         {
//             if(myFilter(student))
//             {
//                 Console.WriteLine(student);
//             }
//         }
//     }

//     public delegate bool MyDelegate(Student student);
//     public class Student
//     {
//         public string Name { get; set;}
//         public int Age { get; set;}
//         public char Gender { get; set;}

//         public override string ToString()
//         {
//             return $"Name: {Name} \t Age:{Age} \t Gender {Gender}";
//         }

//         static bool IsMale (Student student)
//         {
//             return student.Gender.Equals ("Male") || student.Age > 20;
//         }

//         MyDelegate FemalelessThanTwenty = (Student  student) =>
//         {
//             return student.Gender.Equals ("Female") && student.Age <20;
//         };
//         MyDelegate FemalelessThan20 = delegate (Student  student)
//         {
//             return student.Gender.Equals ("Female") && student.Age <20;
//         };
//         PrintAllDetailsInDelegate("Female Student Less Than Twenty Years",students,FemalelessThanTwenty);

//         MyDelegate FemalelessThan20 = (Student student)=>student.Gender.Equals ("Female");

//         PrintAllDetailsInMyDelegate("Female Student Less Than Twenty Years",students,FemalelessThan20);

//         PrintAllDetailsMyDelegate("Female Student Less Than Twenty Years",students,FemalelessThan20);
//     }

// }




// public class ScheduleEntry
// {
//     public DateTime DateTime { get; set; }
//     public string Purpose { get; set; }

//     public ScheduleEntry(DateTime dateTime, string purpose)
//     {
//         DateTime = dateTime;
//         Purpose = purpose;
//     }
// }

// public class Scheduler
// {
//     private List<ScheduleEntry> ola = new List<ScheduleEntry>();

//     public void SetSchedule(DateTime dateTime, string purpose)
//     {
//         ola.Add(new ScheduleEntry(dateTime, purpose));
//         Console.WriteLine("✅ Schedule added successfully!");
//     }

//     public void SendAlarmReminderToTheUser()
//     {
//         DateTime now = DateTime.Now;
//         foreach (var entry in ola)
//         {
//             // Only match year, month, day, hour, minute (ignore seconds)
//             if (entry.DateTime.ToString("yyyy-MM-dd HH:mm") == now.ToString("yyyy-MM-dd HH:mm"))
//             {
//                 Console.WriteLine($"⏰ Reminder: It's {entry.DateTime}, don't forget: {entry.Purpose}");
//             }
//         }
//     }
// }