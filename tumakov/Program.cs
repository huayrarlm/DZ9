using System;
using tumakov.Classes;

namespace tumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///////////////////////////////////// =УПРАЖНЕНИЕ 1= /////////////////////////////////////
            Console.WriteLine("===Упражнение 1===");
            ACipher acipher = new ACipher();

            Console.WriteLine("\nВведите строку для шифрования:");
            string inputStringAEncryption = Console.ReadLine();
            acipher.Encode(inputStringAEncryption);

            Console.WriteLine("\nВведите строку для дешифрования:");
            string inputStringADesecration = Console.ReadLine();
            acipher.Decode(inputStringADesecration);



            BCipher bCipher = new BCipher();

            Console.WriteLine("\nВведите строку для шифрования:");
            string inputStringBEncryption = Console.ReadLine();
            bCipher.Encode(inputStringBEncryption);

            Console.WriteLine("\nВведите строку для дешифрования:");
            string inputStringBDesecration = Console.ReadLine();
            bCipher.Decode(inputStringBDesecration);


            ///////////////////////////////////// =УПРАЖНЕНИЕ 2= /////////////////////////////////////
            Console.WriteLine("===Упражнение 2===");

            Console.WriteLine("Демонстрация работы с геометрическими фигурами:\n");

            // Создание точек
            Point point = new Point("Red", true, 10, 20);
            point.Display();
            point.MoveHorizontal(5);
            point.MoveVertical(-3);
            point.ChangeColor("Blue");
            Console.WriteLine();

            // Создание окружности
            Circle circle = new Circle("Green", true, 0, 0, 5.0);
            circle.Display();
            circle.MoveHorizontal(10);
            Console.WriteLine($"Площадь окружности: {circle.CalculateArea():F2}");
            Console.WriteLine();

            // Создание прямоугольника
            Rectangle rectangle = new Rectangle("Yellow", false, 15, 25, 8.0, 6.0);
            rectangle.Display();
            rectangle.MoveVertical(5);
            rectangle.ChangeColor("Purple");
            Console.WriteLine($"Площадь прямоугольника: {rectangle.CalculateArea():F2}");
            Console.WriteLine();

            // Работа через интерфейс
            Console.WriteLine("Работа через интерфейс IFigure:");
            IFigure[] figures = new IFigure[] { point, circle, rectangle };

            foreach (var figure in figures)
            {
                figure.Display();
                Console.WriteLine($"Видима: {figure.IsVisible()}");
                Console.WriteLine();
            }
        }
    }
}
