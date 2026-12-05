using System;
using System.Data;
using System.Formats.Asn1;
using System.Diagnostics;
using Microsoft.VisualBasic;

namespace lab3
{
    class Program
    {
        static bool working = true;
        public static void Main(string[] args)
        {
            Console.CursorVisible = false;
            while (working)
            {
                Console.Clear();
                string[] menuItems = { "Отгадай ответ ", "Об авторе (вывод на экран информации о ФИО студента и его группа) ", "Сортировка массива", "Морской бой", "Выход" };
                int activeIndex = 0;
                bool point = true;
                while (point)
                {
                    Console.Clear();
                    for (int i = 0; i < menuItems.Length; i++)
                    {
                        if (i == activeIndex)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"> {menuItems[i]}");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.WriteLine($"  {menuItems[i]}");
                        }
                    }
                    Console.ResetColor();


                    ConsoleKey key = Console.ReadKey(true).Key;

                    if (key == ConsoleKey.UpArrow)
                    {
                        activeIndex--;
                        if (activeIndex < 0)
                        {
                            activeIndex = menuItems.Length - 1;
                        }
                    }
                    else if (key == ConsoleKey.DownArrow)
                    {
                        activeIndex++;
                        if (activeIndex >= menuItems.Length)
                        {
                            activeIndex = 0;
                        }
                    }
                    else if (key == ConsoleKey.Enter)
                    {
                        point = false;
                    }
                }
                switch (activeIndex + 1)
                {
                    case 1:
                        Game();
                        break;
                    case 2:
                        About();
                        break;
                    case 3:
                        ArraySort();
                        break;
                    case 4:
                        BattleShip.Start();
                        break;
                    case 5:
                        Exit();
                        break;
                }
            }


        }

        static void Game()
        {
            bool cs1 = true;
            while (cs1)
            {
                float b;
                float a;
                Console.Clear();
                Console.WriteLine("Введите b: ");
                b = ReadFloat(Console.ReadLine(), -100000, 100000);
                while (b == 0)
                {
                    Console.Beep(2000, 1000);
                    b = ReadFloat(Console.ReadLine(), -100000, 100000);
                }

                Console.Clear();

                Console.WriteLine("Введите a: ");
                a = ReadFloat(Console.ReadLine(), -100000, 100000);
                while (Math.Cos(a) == 1)
                {
                    Console.Beep(2000, 1000);
                    a = ReadFloat(Console.ReadLine(), -100000, 100000);
                }

                Console.Clear();

                if (Math.Cos(a) != 1 && b > 0)
                {
                    double result = CalculateFunction(a, b);
                    RunGuessGame(result);

                    Console.ReadKey();
                    Console.Clear();
                    cs1 = false;
                }
                else
                {
                    Console.Beep(2000, 1000);
                    Console.WriteLine("Содержится операция деления на ноль, или логарифм отрицательного числа, измените значени a или b");
                }
            }
        }

        static double CalculateFunction(double a, double b)
        {
            return Math.Round((Math.Pow(Math.Log(b), 2)) / (Math.Cos(a) - 1), 2);
        }

        static void RunGuessGame(double result)
        {
            double answer;
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Функция: (log b)^2 / (cosa - 1)\nВведите ответ: ");
                answer = ReadFloat(Console.ReadLine(), -1000000, 1000000);
                if (answer == result)
                {
                    Console.WriteLine($"Верно, правильный ответ{result}");
                    i = 3;
                }
                else
                {
                    Console.WriteLine($"Неверный ответ\nОсталось попыток: {2 - i}");
                    if (i == 2)
                    {
                        Console.WriteLine($"Лох\n\nПравильный ответ - {result}\n\nНажмите любую клавишу чтобы никогда больше сюда не заходить");
                    }
                }
            }
        }

        static void About()
        {
            Console.Clear();
            Console.WriteLine("ФИО: Пыжов Данила Сергеевич\nГруппа: 6102-090301\n\nНажмите любую кнопку чтобы вернуться назад");
            Console.WriteLine(@"
                           |~~~~~~~|
                           |       |
                         |~~~~~~~~~~~|
                         |           |
                         |___________|
                           |       |
|~.\\\_\~~~~~~~~~~~~~~xx~~~         ~~~~~~~~~~~~~~~~~~~~~/_//;~|
|  \  o \_         ,XXXXX),                         _..-~ o /  |
|    ~~\  ~-.     XXXXX`)))),                 _.--~~   .-~~~   |
 ~~~~~~~`\   ~\~~~XXX' _/ ';))     |~~~~~~..-~     _.-~ ~~~~~~~
          `\   ~~--`_\~\, ;;;\)__.---.~~~      _.-~
            ~-.       `:;;/;; \          _..-~~
               ~-._      `''        /-~-~
                   `\              /  /
                     |         ,   | |
                      |  '        /  |
                       \/;          |
                        ;;          |
                        `;   .       |
                        |~~~-----.....|
                       | \             \
                      | /\~~--...__    |
                      (|  `\       __-\|
                      ||    \_   /~    |
                      |)     \~-'      |
                       |      | \      '
                       |      |  \    :
                        \     |  |    |
                         |    )  (    )
                          \  /;  /\  |
                          |    |/   |
                          |    |   |
                           \  .'  ||
                           |  |  | |
                           (  | |  |
                           |   \ \ |
                           || o `.)|
                           |`\\\\) |
                           |       |
                           |       |
                           |       |");
            Console.ReadKey();
        }

        static void ArraySort()
        {
            Console.Clear();
            int n = ReadArrayLength();
            int[] array = CreateAndInitArray(n);
            int[] arrayClone = CopyArray(array);

            PrintArrayMessage(array, "Массив BS");
            Stopwatch sw = Stopwatch.StartNew();
            BubbleSort(array);
            sw.Stop();
            double bubbleTime = sw.Elapsed.TotalMilliseconds;
            PrintArrayMessage(array, "Новый массив BS");
            Console.WriteLine($"Затраченное время: {bubbleTime} мс");

            PrintArrayMessage(arrayClone, "Массив SS");
            sw.Restart();
            ShakerSort(arrayClone);
            sw.Stop();
            double shakerTime = sw.Elapsed.TotalMilliseconds;
            PrintArrayMessage(arrayClone, "Новый массив SS");
            Console.WriteLine($"Затраченное время: {shakerTime} мс");

            Console.ReadKey();
        }

        static int ReadArrayLength()
        {
            int n;
            Console.WriteLine("Введите длину массива:");
            n = ReadInt(Console.ReadLine(), -100000, 100000);
            while (n <= 0)
            {
                Console.Beep(2000, 1000);
                n = ReadInt(Console.ReadLine(), -100000, 100000);
            }
            return n;
        }

        static int[] CreateAndInitArray(int n)
        {
            Random random = new Random();
            int[] array = new int[n];
            for (int i = 0; i < n; i++)
            {
                array[i] = random.Next(0, 101);
            }
            return array;
        }

        static int[] CopyArray(int[] array)
        {
            return (int[])array.Clone();
        }

        static void PrintArrayMessage(int[] array, string prefix)
        {
            Console.WriteLine(array.Length > 10 ? "Массив слишком большой для вывода" : $"{prefix}: {string.Join(" ", array)}");
        }

        static void BubbleSort(int[] array)
        {
            for (int i = array.Length - 1; i > 0; i--)
                for (int j = 0; j < i; j++)
                    if (array[j] > array[j + 1])
                    {
                        (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    }
        }

        static void ShakerSort(int[] array)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left < right)
            {
                bool swapped = false;

                for (int i = left; i < right; i++)
                {
                    if (array[i] > array[i + 1])
                    {
                        (array[i], array[i + 1]) = (array[i + 1], array[i]);
                        swapped = true;
                    }
                }
                right--;

                if (!swapped) break;

                swapped = false;

                for (int i = right; i > left; i--)
                {
                    if (array[i - 1] > array[i])
                    {
                        (array[i - 1], array[i]) = (array[i], array[i - 1]);
                        swapped = true;
                    }
                }
                left++;

                if (!swapped) break;
            }
        }

        static void Exit()
        {
            Console.Clear();
            Console.WriteLine("Вы точно хотите покинуть приложение? (Да - д, Нет - н)");
            char ansTrue = Console.ReadKey(true).KeyChar;
            while (!(ansTrue == 'д' || ansTrue == 'н'))
            {
                Console.Beep(2000, 1000);
                Console.WriteLine(ansTrue);
                ansTrue = Console.ReadKey(true).KeyChar;
            }
            if (ansTrue == 'д')
            {
                working = false;
            }
        }

        static float ReadFloat(string text, double min, double max)
        {
            float value;
            while (!float.TryParse(text, out value) || value < min || value > max)
            {
                Console.Beep(2000, 1000);
                text = Console.ReadLine();
            }
            return value;
        }

        static int ReadInt(string text, double min, double max)
        {
            int value;
            while (!int.TryParse(text, out value) || value < min || value > max)
            {
                Console.Beep(2000, 1000);
                text = Console.ReadLine();
            }
            return value;
        }
    }
}
