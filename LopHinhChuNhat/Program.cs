using System;

namespace LopHinhChuNhat
{
    internal class Program
    {
        public class Rectangle 
        {
            double width, height;
            public Rectangle() { }
            public Rectangle(double width, double height)
            {
                this.width = width;
                this.height = height;
            }
            public double GetArea()
            {
                return width * height;
            }
            public double GetPerimeter()
            {
                return (width + height)*2;
            }
            public string Display()
            {
                return "Rectangle (" + width + "," + height + ")";
            }
        } 

       
        static void Main(string[] args)
        {
            Console.Write("Enter the width: ");
            double width = double.Parse(Console.ReadLine());
            Console.Write("Enter the height: ");
            double height = double.Parse(Console.ReadLine());
            Rectangle rectangle = new Rectangle(width,height);
            Console.WriteLine("Your rectangle: " + rectangle.Display());
            Console.WriteLine("Perimeter of rectangle: " + rectangle.GetPerimeter());
            Console.WriteLine("Area of rectangle: " + rectangle.GetArea());

        }
    }
}
