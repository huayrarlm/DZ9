using System;

namespace tumakov
{
    // Класс точки как потомок геометрической фигуры
    public class Point : Figure
    {
        // Конструкторы
        public Point(string color, bool isVisible, int x, int y)
            : base(color, isVisible, x, y)
        {

        }

        public Point(int x, int y)
            : base("Black", true, x, y)
        {

        }

        // Переопределение метода Display
        public override void Display()
        {
            Console.WriteLine("=== Точка ===");
            base.Display();
            Console.WriteLine("Тип: Точка");
        }
    }
}
