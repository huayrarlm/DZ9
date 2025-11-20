using System;

namespace tumakov
{
    // Абстрактный базовый класс для всех фигур
    public abstract class Figure : IFigure
    {
        // Поля класса
        protected string color;
        protected bool isVisible;
        protected int x, y; // Координаты фигуры

        // Конструктор
        protected Figure(string color, bool isVisible, int x, int y)
        {
            this.color = color;
            this.isVisible = isVisible;
            this.x = x;
            this.y = y;
        }

        // Реализация методов интерфейса
        public virtual void MoveHorizontal(int distance)
        {
            x += distance;
            Console.WriteLine($"Фигура перемещена по горизонтали на {distance}. Новые координаты: ({x}, {y})");
        }

        public virtual void MoveVertical(int distance)
        {
            y += distance;
            Console.WriteLine($"Фигура перемещена по вертикали на {distance}. Новые координаты: ({x}, {y})");
        }

        public virtual void ChangeColor(string newColor)
        {
            color = newColor;
            Console.WriteLine($"Цвет фигуры изменен на: {newColor}");
        }

        public bool IsVisible()
        {
            return isVisible;
        }

        // Виртуальный метод для вывода информации
        public virtual void Display()
        {
            Console.WriteLine($"Цвет: {color}");
            Console.WriteLine($"Видимость: {(isVisible ? "Видимая" : "Невидимая")}");
            Console.WriteLine($"Координаты: ({x}, {y})");
        }

        // Свойства для доступа к координатам
        public int X { get => x; set => x = value; }
        public int Y { get => y; set => y = value; }
        public string Color { get => color; }
    }
}

