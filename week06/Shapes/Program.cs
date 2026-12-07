using System;
using System.Reflection.Metadata;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>();
        
        Square square = new Square("Blue", 4);
        shapes.Add(square);

        Rectangle rectangle = new Rectangle("Red", 6, 8);
        shapes.Add(rectangle);

        Circle circle = new Circle("Yellow", 2);
        shapes.Add(circle);

        foreach (Shape s in shapes)
        {
            string color = s.GetColor();
            double area = s.GetArea();

            Console.WriteLine($"Color: {color}\n Area: {area}");
            Console.WriteLine("");
        }
    }   
}