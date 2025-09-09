// to overload “+” and “-“ operator for adding the areas of 2 circles
// and getting their area difference respectively.

using System;
using System.Drawing;
using System.Numerics;
namespace OverloadCircleOperator
{
    class Circle
    {
        public double Radius { get; set; }
        public Circle(double radius)
        {
            Radius = radius;
        }

        //Property to calculate area
        public double Area
        {
            get { return Math.PI * Radius * Radius; }
        }

        //Overload +operator to add area of two circles
        public static double operator +(Circle c1, Circle c2)
        {
            return c1.Area + c2.Area;
        }

        //Overload +operator to get area difference of two circles
        public static double operator -(Circle c1, Circle c2)
        {
            return Math.Abs(c1.Area - c2.Area);
        }

        //Display result

        class Program

        {
            static void Main(string[] args)
            {
                Console.Write("Enter the radius of first circle: ");
                double r1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter the radius of second circle: ");
                double r2 = Convert.ToDouble(Console.ReadLine());

                var c1 = new Circle(r1);
                var c2 = new Circle(r2);

                double sumArea = c1 + c2;
                double diffArea = c1 - c2;

                Console.WriteLine($"\nArea of first circle: {c1.Area:F2}");
                Console.WriteLine($"\nArea of second circle: {c2.Area:F2}");
                Console.WriteLine($"\nSum of the two circles: {sumArea:F2}");
                Console.WriteLine($"\nDifferences of the two circles: {diffArea:F2}");
            }
        }
    }
}


     