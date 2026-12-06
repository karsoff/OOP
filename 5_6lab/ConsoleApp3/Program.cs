
using Lab5_6.Jagged;
using Lab5_6.matrix;
using Lab5_6.Strings;
using System;
using System.Text.RegularExpressions;

namespace MainProgram
{
    public class Program
    {
        static void Main()
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\nГЛАВНОЕ МЕНЮ");
                Console.WriteLine("1. Работа с двумерным массивом");
                Console.WriteLine("2. Работа с рваным массивом");
                Console.WriteLine("3. Работа со строкой");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        MatrixMenu();
                        break;
                    case 2:
                        JaggedMenu();
                        break;
                    case 3:
                        StringMenu();
                        break;
                    case 0:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Такого пункта меню нет!");
                        break;
                }
            }
        }

        static int ReadInt()
        {
            int number;

            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Ошибка! Введите целое число: ");
            }

            return number;
        }

        static void MatrixMenu()
        {
            int[,] matrix = null;

            bool back = false;

            while (!back)
            {
                Console.WriteLine("\nДВУМЕРНЫЙ МАССИВ");
                Console.WriteLine("1. Создать вручную");
                Console.WriteLine("2. Создать случайно");
                Console.WriteLine("3. Печать");
                Console.WriteLine("4. Добавить столбец в конец");
                Console.WriteLine("5. Сумма элементов (foreach)");
                Console.WriteLine("0. Назад");
                Console.Write("Выбор: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        matrix = MatrixService.CreateManually();
                        break;
                    case 2:
                        matrix = MatrixService.CreateRandom();
                        break;
                    case 3:
                        MatrixService.Print(matrix);
                        break;
                    case 4:
                        matrix = MatrixService.AddColumn(matrix);
                        break;
                    case 5:
                        MatrixService.PrintSum(matrix);
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Такого пункта меню нет!");
                        break;
                }
            }
        }

        static void JaggedMenu()
        {
            int[][] jagged = null;

            bool back = false;

            while (!back)
            {
                Console.WriteLine("\nРВАНЫЙ МАССИВ");
                Console.WriteLine("1. Создать вручную");
                Console.WriteLine("2. Создать случайно");
                Console.WriteLine("3. Печать");
                Console.WriteLine("4. Удалить строки с числом K");
                Console.WriteLine("5. Сумма элементов (foreach)");
                Console.WriteLine("0. Назад");
                Console.Write("Выбор: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        jagged = JaggedService.CreateManually();
                        break;
                    case 2:
                        jagged = JaggedService.CreateRandom();
                        break;
                    case 3:
                        JaggedService.Print(jagged);
                        break;
                    case 4:
                        jagged = JaggedService.RemoveRows(jagged);
                        break;
                    case 5:
                        JaggedService.PrintSum(jagged);
                        break;
                    case 0:
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Такого пункта меню нет!");
                        break;
                }
            }
        }

        static void StringMenu()
        {
            string text = "";

            bool back = false;

            while (!back)
            {
                Console.WriteLine("\nСТРОКА");
                Console.WriteLine("1. Ввести с клавиатуры");
                Console.WriteLine("2. Взять тестовую строку");
                Console.WriteLine("3. Показать строку");
                Console.WriteLine("4. Поменять местами первое и последнее предложение");
                Console.WriteLine("0. Назад");
                Console.Write("Выбор: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Введите строку:");
                        text = Console.ReadLine();

                        if (text == null)
                            text = "";

                        break;

                    case 2:
                        text = StringService.GetTestString();
                        Console.WriteLine("Тестовая строка загружена.");
                        break;

                    case 3:
                        StringService.Print(text);
                        break;

                    case 4:
                        text = StringService.Process(text);
                        break;

                    case 0:
                        back = true;
                        break;

                    default:
                        Console.WriteLine("Такого пункта меню нет!");
                        break;
                }
            }
        }
    }
}

namespace Lab5_6.matrix
{
    public class MatrixService
    {
        static Random rnd = new Random();

        public static int[,] CreateManually()
        {
            Console.Write("Введите количество строк: ");
            int rows = ReadPositiveInt();

            Console.Write("Введите количество столбцов: ");
            int columns = ReadPositiveInt();

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write("Элемент [{0},{1}]: ", i, j);
                    matrix[i, j] = ReadInt();
                }
            }

            Console.WriteLine("Матрица создана.");

            return matrix;
        }

        public static int[,] CreateRandom()
        {
            Console.Write("Введите количество строк: ");
            int rows = ReadPositiveInt();

            Console.Write("Введите количество столбцов: ");
            int columns = ReadPositiveInt();

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = rnd.Next(0, 100);
                }
            }

            Console.WriteLine("Матрица создана случайным образом.");

            return matrix;
        }

        public static void Print(int[,] matrix)
        {
            if (matrix == null)
            {
                Console.WriteLine("Матрица пустая!");
                return;
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }

                Console.WriteLine();
            }
        }

        public static int[,] AddColumn(int[,] matrix)
        {
            if (matrix == null)
            {
                Console.WriteLine("Сначала создайте матрицу!");
                return matrix;
            }

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            int[,] newMatrix = new int[rows, columns + 1];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    newMatrix[i, j] = matrix[i, j];
                }

                Console.Write("Введите элемент нового столбца для строки {0}: ", i);
                newMatrix[i, columns] = ReadInt();
            }

            Console.WriteLine("Столбец добавлен в конец матрицы.");

            return newMatrix;
        }

        public static void PrintSum(int[,] matrix)
        {
            if (matrix == null)
            {
                Console.WriteLine("Матрица пустая!");
                return;
            }

            int sum = 0;

            foreach (int number in matrix)
            {
                sum += number;
            }

            Console.WriteLine("Сумма элементов матрицы: " + sum);
        }

        static int ReadPositiveInt()
        {
            int number;

            while (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
            {
                Console.Write("Введите положительное целое число: ");
            }

            return number;
        }

        static int ReadInt()
        {
            int number;

            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Ошибка! Введите целое число: ");
            }

            return number;
        }
    }
}

namespace Lab5_6.Jagged
{
    public class JaggedService
    {
        static Random rnd = new Random();

        public static int[][] CreateManually()
        {
            Console.Write("Введите количество строк: ");
            int rows = ReadPositiveInt();

            int[][] jagged = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                Console.Write("Введите количество элементов в строке {0}: ", i);
                int columns = ReadPositiveInt();

                jagged[i] = new int[columns];

                for (int j = 0; j < columns; j++)
                {
                    Console.Write("Элемент [{0}][{1}]: ", i, j);
                    jagged[i][j] = ReadInt();
                }
            }

            Console.WriteLine("Рваный массив создан.");

            return jagged;
        }

        public static int[][] CreateRandom()
        {
            Console.Write("Введите количество строк: ");
            int rows = ReadPositiveInt();

            int[][] jagged = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                int columns = rnd.Next(1, 6);

                jagged[i] = new int[columns];

                for (int j = 0; j < columns; j++)
                {
                    jagged[i][j] = rnd.Next(0, 100);
                }
            }

            Console.WriteLine("Рваный массив создан случайным образом.");

            return jagged;
        }

        public static void Print(int[][] jagged)
        {
            if (jagged == null || jagged.Length == 0)
            {
                Console.WriteLine("Рваный массив пустой!");
                return;
            }

            for (int i = 0; i < jagged.Length; i++)
            {
                if (jagged[i] == null || jagged[i].Length == 0)
                {
                    Console.WriteLine("Пустая строка.");
                    continue;
                }

                foreach (int number in jagged[i])
                {
                    Console.Write(number + "\t");
                }

                Console.WriteLine();
            }
        }

        public static int[][] RemoveRows(int[][] jagged)
        {
            if (jagged == null || jagged.Length == 0)
            {
                Console.WriteLine("Рваный массив пустой!");
                return jagged;
            }

            Console.Write("Введите число K: ");
            int k = ReadInt();

            int count = 0;

            for (int i = 0; i < jagged.Length; i++)
            {
                foreach (int number in jagged[i])
                {
                    if (number == k)
                    {
                        count++;
                        break;
                    }
                }
            }

            if (count == 0)
            {
                Console.WriteLine("Строк с числом K не найдено.");
                return jagged;
            }

            int[][] newJagged = new int[jagged.Length - count][];
            int index = 0;

            for (int i = 0; i < jagged.Length; i++)
            {
                bool containsK = false;

                foreach (int number in jagged[i])
                {
                    if (number == k)
                    {
                        containsK = true;
                        break;
                    }
                }

                if (!containsK)
                {
                    newJagged[index] = jagged[i];
                    index++;
                }
            }

            Console.WriteLine("Удалено строк: " + count);

            return newJagged;
        }

        public static void PrintSum(int[][] jagged)
        {
            if (jagged == null || jagged.Length == 0)
            {
                Console.WriteLine("Рваный массив пустой!");
                return;
            }

            int sum = 0;

            for (int i = 0; i < jagged.Length; i++)
            {
                foreach (int number in jagged[i])
                {
                    sum += number;
                }
            }

            Console.WriteLine("Сумма элементов рваного массива: " + sum);
        }

        static int ReadPositiveInt()
        {
            int number;

            while (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
            {
                Console.Write("Введите положительное целое число: ");
            }

            return number;
        }

        static int ReadInt()
        {
            int number;

            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Ошибка! Введите целое число: ");
            }

            return number;
        }
    }
}

namespace Lab5_6.Strings
{
    public class StringService
    {
        static string[] testStrings =
        {
            "В лесу родилась елочка. В лесу она росла. Зимой и летом стройная, зеленая была!",
            "Сегодня хорошая погода! Мы идем гулять. Вечером будет дождь?",
            "Программирование на C# интересно. Нужно много практиковаться! Результат обязательно будет."
        };

        static int testIndex = 0;

        public static string GetTestString()
        {
            string text = testStrings[testIndex];

            testIndex++;

            if (testIndex >= testStrings.Length)
                testIndex = 0;

            return text;
        }

        public static void Print(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Строка пустая!");
                return;
            }

            Console.WriteLine("Текущая строка:");
            Console.WriteLine(text);
        }

        public static string Process(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Строка пустая!");
                return text;
            }

            MatchCollection sentences = Regex.Matches(
                text,
                @"\s*[^.!?]*[.!?]+|\s*[^.!?]+$"
            );

            if (sentences.Count < 2)
            {
                Console.WriteLine("В строке должно быть хотя бы два предложения!");
                return text;
            }

            string[] parts = new string[sentences.Count];

            for (int i = 0; i < sentences.Count; i++)
            {
                parts[i] = sentences[i].Value;
            }

            string temp = parts[0];

            parts[0] = parts[parts.Length - 1];

            parts[parts.Length - 1] = temp;

            string result = string.Join("", parts);

            Console.WriteLine("Результат обработки:");
            Console.WriteLine(result);

            return result;
        }
    }
}
