using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1_advanced_C_
{
    public interface IShape // Q10 عملت الكلاسات كلها هنا متعا للخبطه 
    {
        string Name { get; }
        double GetArea();
    }
    public class Circle : IShape
    {
        public Circle(double radius)
        {
            Radius = radius;
        }

        public string Name => "Circle";
        public double Radius { get; set; }
        public double GetArea()
        {
            return Radius * Radius * Math.PI;
        }
    }
    public class Rectangle : IShape
    {
        public double Width { get; }
        public double Height { get; }
        public Rectangle(double width, double height)
        {
            Width = width; Height = height;
        }

        public string Name => "Rectangle";
        public double GetArea() => Width * Height;
    }
    public class ShapeProcessor<T> where T : IShape
    {
        private readonly List<T> shapes = new List<T>();

        public void Add(T shape)
        {
            shapes.Add(shape);
        }

        public void PrintAreas()
        {
            foreach (T shape in shapes)
            {
               
                Console.WriteLine($"{shape.Name}: {shape.GetArea()}");
            }
        }
    }
}
