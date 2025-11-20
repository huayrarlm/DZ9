using System;

namespace tumakov.Classes
{
    // Класс окружности как потомок точки
    public class Circle : Point
    {
        private double radius;

        // Конструкторы
        public Circle(string color, bool isVisible, int x, int y, double radius)
            : base(color, isVisible, x, y)
        {
            this.radius = radius;
        }

        public Circle(int x, int y, double radius)
            : base(x, y)
        {
            this.radius = radius;
        }

        // Метод для вычисления площади окружности
        public double CalculateArea()
        {
            return Math.PI * radius * radius;
        }

        // Переопределение метода Display
        public override void Display()
        {
            Console.WriteLine("=== Окружность ===");
            base.Display();
            Console.WriteLine($"Радиус: {radius}");
            Console.WriteLine($"Площадь: {CalculateArea():F2}");
        }

        // Свойство для радиуса
        public double Radius
        {
            get => radius;
            set => radius = value;
        }
    }
}
