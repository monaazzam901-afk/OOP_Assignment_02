using OOP_Assignment_Lib;

namespace OOP_Assignment_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Display array of Persons
            //Person[] persons = new Person[3];

            //persons[0] = new Person { Name = "Ali", Age = 25 };
            //persons[1] = new Person { Name = "Mona", Age = 30 };
            //persons[2] = new Person { Name = "Sara", Age = 22 };

            //Console.WriteLine("---- Persons Details ----");
            //foreach (var person in persons)
            //{
            //    Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            //}
            #endregion

            #region Q2 - Distance Between Two Points

            //Point p1 = new Point();
            //Point p2 = new Point();

            //Console.WriteLine("Enter coordinates for Point 1:");
            //Console.Write("X1 = ");
            //p1.X = double.Parse(Console.ReadLine());
            //Console.Write("Y1 = ");
            //p1.Y = double.Parse(Console.ReadLine());

            //Console.WriteLine("\nEnter coordinates for Point 2:");
            //Console.Write("X2 = ");
            //p2.X = double.Parse(Console.ReadLine());
            //Console.Write("Y2 = ");
            //p2.Y = double.Parse(Console.ReadLine());

            //double distance = Point.CalculateDistance(p1, p2);

            //Console.WriteLine($"\nThe distance between the two points is: {distance:F2}");

            #endregion

            #region Q3 - Oldest Person Finder

            //Person[] persons = new Person[3];

            //for (int i = 0; i < persons.Length; i++)
            //{
            //    Console.WriteLine($"Enter details for Person {i + 1}:");

            //    Console.Write("Name: ");
            //    persons[i].Name = Console.ReadLine();

            //    Console.Write("Age: ");
            //    persons[i].Age = int.Parse(Console.ReadLine());

            //    Console.WriteLine();
            //}


            //Person oldest = persons[0];

            //for (int i = 1; i < persons.Length; i++)
            //{
            //    if (persons[i].Age > oldest.Age)
            //    {
            //        oldest = persons[i];
            //    }
            //}

            //Console.WriteLine($"The oldest person is {oldest.Name} with age {oldest.Age}.");

            #endregion

            #region Q4 - Rectangle Struct with Encapsulation

            //Rectangle rect = new Rectangle();

            //Console.WriteLine("Enter rectangle width:");
            //rect.Width = double.Parse(Console.ReadLine());

            //Console.WriteLine("Enter rectangle height:");
            //rect.Height = double.Parse(Console.ReadLine());

            //Console.WriteLine("\nRectangle Details:");
            //rect.DisplayInfo();

            #endregion

        }
    }
 }


    
    

