using System;
using System.Linq;
using System.Text;

namespace tumakov
{
    class ACipher : ICipher
    {
        public void Encode(string str)
        {
            Console.WriteLine("\n=================Шифратор строк для русского алфавита(ACipher)=================");

            if (String.IsNullOrEmpty(str))
            {
                Console.WriteLine("Строка не должна быть пустая!");
                return;
            }

            string encrypted = "";
            foreach (char c in str)
            {
                if (c >= 'А' && c <= 'Я')
                {
                    // Для заглавных букв
                    char newChar = (char)(c + 1);
                    if (newChar > 'Я') newChar = 'А';
                    encrypted += newChar;
                }
                else if (c >= 'а' && c <= 'я')
                {
                    // Для строчных букв
                    char newChar = (char)(c + 1);
                    if (newChar > 'я') newChar = 'а';
                    encrypted += newChar;
                }
                else
                {
                    // Все остальные символы без изменений
                    encrypted += c;
                }
            }

            Console.WriteLine($"Зашифрованная строка: {encrypted}");
        }
        public void Decode(string str)
        {
            Console.WriteLine("\n=================Дешифратор строк для русского алфавита(ACipher)=================");
            if (String.IsNullOrEmpty(str))
            {
                Console.WriteLine("Строка не должна быть пустая!");
                return;
            }

            string encrypted = "";
            foreach (char c in str)
            {
                if (c >= 'А' && c <= 'Я')
                {
                    // Для заглавных букв
                    char newChar = (char)(c - 1);
                    if (newChar > 'Я') newChar = 'А';
                    encrypted += newChar;
                }
                else if (c >= 'а' && c <= 'я')
                {
                    // Для строчных букв
                    char newChar = (char)(c - 1);
                    if (newChar > 'я') newChar = 'а';
                    encrypted += newChar;
                }
            }

            Console.WriteLine($"\nРасшифрованная строка: {encrypted}");
        }
    }
    class BCipher : ICipher
    {
        private const string RussianAlphabetLower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private const string RussianAlphabetUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        public void Encode(string str)
        {
            Console.WriteLine("\n=================Шифратор строк для русского алфавита(BCipher)=================");
            if (String.IsNullOrEmpty(str))
            {
                Console.WriteLine("Строка не должна быть пустая!");
                return;
            }

            // Поскольку шифрование симметричное, один метод выполняет обе операции
            string result = ProcessString(str);
            Console.WriteLine($"Результат: {result}");
        }

        private string ProcessString(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            StringBuilder result = new StringBuilder();

            foreach (char c in input)
            {
                result.Append(ProcessChar(c));
            }

            return result.ToString();
        }

        private char ProcessChar(char c)
        {
            // Для русского алфавита в нижнем регистре
            if (RussianAlphabetLower.Contains(c))
            {
                int index = RussianAlphabetLower.IndexOf(c);
                return RussianAlphabetLower[RussianAlphabetLower.Length - 1 - index];
            }

            // Для русского алфавита в верхнем регистре
            if (RussianAlphabetUpper.Contains(c))
            {
                int index = RussianAlphabetUpper.IndexOf(c);
                return RussianAlphabetUpper[RussianAlphabetUpper.Length - 1 - index];
            }

            // Возвращаем символ без изменений, если это не буква
            return c;
        }

        public void Decode(string str)
        {
            Console.WriteLine("\n=================Шифратор строк для русского алфавита(BCipher)=================");
            if (String.IsNullOrEmpty(str))
            {
                Console.WriteLine("Строка не должна быть пустая!");
                return;
            }
            // Поскольку шифрование симметричное, один метод выполняет обе операции
            string result = ProcessString(str);
            Console.WriteLine($"Результат: {result}");
        }
    }
}

