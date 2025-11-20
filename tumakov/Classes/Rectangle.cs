using System;

namespace tumakov
{
    // Класс прямоугольника как потомок точки
    public class Rectangle : Point
    {
        private double width;
        private double height;

        // Конструкторы
        public Rectangle(string color, bool isVisible, int x, int y, double width, double height)
            : base(color, isVisible, x, y)
        {
            this.width = width;
            this.height = height;
        }

        public Rectangle(int x, int y, double width, double height)
            : base(x, y)
        {
            this.width = width;
            this.height = height;
        }

        // Метод для вычисления площади прямоугольника
        public double CalculateArea()
        {
            return width * height;
        }

        // Переопределение метода Display
        public override void Display()
        {
            Console.WriteLine("=== Прямоугольник ===");
            base.Display();
            Console.WriteLine($"Ширина: {width}");
            Console.WriteLine($"Высота: {height}");
            Console.WriteLine($"Площадь: {CalculateArea():F2}");
        }

        // Свойства
        public double Width { get => width; set => width = value; }
        public double Height { get => height; set => height = value; }
    }
}
