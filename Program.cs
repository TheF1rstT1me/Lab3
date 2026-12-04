using System;
using System.Diagnostics;

namespace BasicProgram3
{
    class Program
    {
        const char EXITKEYOFF = 'д';
        const char EXITKEYON = 'н';
        const int MAXANSWERSINGUESSMATH = 4;
        const int MAXARRAYDISPLAYLENGTH = 10;
        const int RANDOMMIN = -100;
        const int RANDOMMAX = 100;

        private static bool exitCode = false;

        static void ErrorLog()
        {
            MySoundPlayer.Play("zakadrovyi-smekh");

            Console.Clear();
            Console.WriteLine("\a ------ Ошибка -------\n");

            Console.WriteLine("Ошибочный ввод.");
            Thread.Sleep(2000);
            Console.Clear();
        }

        static T ReadValue<T>(string prompt, Func<string, (bool success, T value)> parser, Func<T, bool>? validator = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? string.Empty;
                var (success, value) = parser(input);

                if (success && (validator == null || validator(value)))
                {
                    return value;
                }

                ErrorLog();
            }
        }

        static bool Exit()
        {
            Console.Clear();

            bool result = false;
            bool exit = false;

            while (exit == false)
            {
                Console.WriteLine("------ Выход -------\n");
                Console.Write($"Нажмите \"{EXITKEYOFF}\", чтобы выйти и \"{EXITKEYON}\", чтобы остаться: ");
                ConsoleKeyInfo key = Console.ReadKey();

                if (key.KeyChar != EXITKEYOFF && key.KeyChar != EXITKEYON)
                {
                    ErrorLog();
                }
                else if (key.KeyChar == EXITKEYOFF)
                {
                    result = true;
                    exit = true;
                }
                else if (key.KeyChar == EXITKEYON)
                {
                    exit = true;
                }
            }

            return result;
        }

        static double CalculateFunction(double a, double b)
        {
            double right = Math.Sqrt(b) / Math.Log(b + 2, Math.E);
            double leftSin1 = Math.Sin(3 * a);
            double leftSinInCube = Math.Pow(leftSin1, 3);

            return Math.Round((-4 * leftSinInCube) + right, 2);
        }

        static void GuessGame(double correctAnswer)
        {
            int answerCount = 1;
            bool guessed = false;

            while (answerCount <= MAXANSWERSINGUESSMATH && !guessed)
            {
                double answer = ReadValue<double>(
                    $"Введите свой ответ {answerCount}: ",
                    s => (double.TryParse(s, out double v), v));

                if (answer == correctAnswer)
                {
                    Console.Clear();
                    Console.WriteLine("Молодец! Угадал! Возвращаю в меню...");

                    Thread.Sleep(2000);
                    Console.Clear();
                    guessed = true;
                }
                else
                {
                    if (answerCount == MAXANSWERSINGUESSMATH)
                    {
                        Console.Clear();
                        Console.WriteLine($"\nПроиграл!\nПравильным ответом было: {correctAnswer}\n\nВозвращаю в меню...");
                    }
                    else
                    {
                        Console.WriteLine("\nНеправильно! Попробуй еще раз!\n");
                    }

                    Thread.Sleep(2000);
                    answerCount++;
                }
            }
        }

        static void GuessResult()
        {
            Console.Clear();
            MySoundPlayer.Play("bad-to-the-bone-meme");
            Console.WriteLine("------ Отгадай ответ ------\n");

            double a = ReadValue<double>(
                "Введите a: ",
                s => (double.TryParse(s, out double v), v));

            double b = ReadValue<double>(
                "Введите b: ",
                s => (double.TryParse(s, out double v), v),
                v => v > 0);

            double sinRes = CalculateFunction(a, b);

            GuessGame(sinRes);
        }

        static void ShowInfo()
        {
            Console.Clear();
            MySoundPlayer.Play("auraa");

            Console.WriteLine("------ Об авторе -------\n");

            ImagePrinter.Print("main2.jpeg", width: 210);

            Console.WriteLine("\nФИО: Наумов Станислав Дмитриевич\nГруппа: 6103-090301D\n\nВозврат в меню через 10 секунд...");
            Thread.Sleep(10000);
        }

        static int ReadArrayLength()
        {
            return ReadValue<int>(
                "Введите размер массива n: ",
                s => (int.TryParse(s, out int v), v),
                v => v > 0);
        }

        static int[] CreateAndFillArray(int n)
        {
            int[] array = new int[n];
            Random rnd = new Random();

            for (int i = 0; i < n; i++)
            {
                array[i] = rnd.Next(RANDOMMIN, RANDOMMAX);
            }

            return array;
        }
        static int[] CloneArray(int[] source)
        {
            int[] copy = new int[source.Length];
            Array.Copy(source, copy, source.Length);
            return copy;
        }

        static void PrintArray(int[] array)
        {
            if (array.Length > MAXARRAYDISPLAYLENGTH)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                Console.WriteLine(string.Join(" ", array));
            }
        }

        static int[] GnomeSort(int[] array)
        {
            int index = 0;

            while (index < array.Length)
            {
                if (index == 0 || array[index] >= array[index - 1])
                {
                    index++;
                }
                else
                {
                    (array[index], array[index - 1]) = (array[index - 1], array[index]);
                    index--;
                }
            }

            return array;
        }

        static int[] SelectionSort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[j] < array[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    (array[i], array[minIndex]) = (array[minIndex], array[i]);
                }
            }

            return array;
        }

        static void SortArrayMenu()
        {
            Console.Clear();
            Console.WriteLine("------ Сортировка массива ------\n");

            int n = ReadArrayLength();
            int[] originalArray = CreateAndFillArray(n);

            int[] arrayForGnome = CloneArray(originalArray);
            int[] arrayForSelection = CloneArray(originalArray);

            Console.WriteLine("\nИсходный массив:");
            PrintArray(originalArray);

            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();
            int[] gnomeSorted = GnomeSort(arrayForGnome);
            stopwatch.Stop();
            long gnomeTicks = stopwatch.ElapsedTicks;

            stopwatch.Restart();
            int[] selectionSorted = SelectionSort(arrayForSelection);
            stopwatch.Stop();
            long selectionTicks = stopwatch.ElapsedTicks;

            Console.WriteLine("\nМассив после гномьей сортировки:");
            PrintArray(gnomeSorted);
            Console.WriteLine($"Время выполнения гномьей сортировки: {gnomeTicks} тиков");

            Console.WriteLine("\nМассив после сортировки выбором:");
            PrintArray(selectionSorted);
            Console.WriteLine($"Время выполнения сортировки выбором: {selectionTicks} тиков");

            Console.WriteLine();
            if (gnomeTicks < selectionTicks)
                Console.WriteLine("Гномья сортировка оказалась быстрее.");
            else if (gnomeTicks > selectionTicks)
                Console.WriteLine("Сортировка выбором оказалась быстрее.");
            else
                Console.WriteLine("Обе сортировки выполнились за одинаковое время.");

            Console.WriteLine("\nВозврат в меню через 5 секунд...");
            Thread.Sleep(5000);
        }

        static void RunProgram(Menu classMenu)
        {
            try
            {
                while (exitCode == false)
                {
                    classMenu.StartMenu();
                }
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine($"Ошибка: {ex.Message}");
                Thread.Sleep(2000);
                RunProgram(classMenu);
            }
        }

        static void Main(string[] args)
        {
            List<string> menuActionsText = new List<string>() {
                "Отгадай ответ", "Об авторе", "Сортировка массива", "Выход"
            };

            List<Action> menuActions = new List<Action>() {
                () => GuessResult(),
                () => ShowInfo(),
                () => SortArrayMenu(),
                () => { if (Exit()) exitCode = true; }
            };

            Menu menu = new(menuActionsText, menuActions);

            RunProgram(menu);
        }
    }
}