using System;
using System.Diagnostics;


namespace LabWork5
{
    /// <summary>
    /// Главный класс программы с меню
    /// </summary>
    class Program
    {
        // Меню Мб главное
        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== Меню выбора ===");
                Console.WriteLine("1 - Отгадай ответ");
                Console.WriteLine("2 - Об авторе");
                Console.WriteLine("3 - Сортировка массива");
                Console.WriteLine("4 - Сапёр");
                Console.WriteLine("5 - Выход");
                Console.Write("Выберите пункт (1-5): ");

                int menu = InputValue.Check_Int(1, 5);

                switch (menu)
                {
                    case 1:
                        PlayGame();
                        break;
                    case 2:
                        Author();
                        break;
                    case 3:
                        SortArrays();
                        break;
                    case 4:
                        MineSweeper();
                        break;
                    case 5:
                        bool exactly = true;
                        while (exactly)
                        {
                            Console.WriteLine("Вы точно хотите выйти?");
                            Console.Write("д - да, н - нет: ");
                            string ext = Console.ReadLine();
                            if (ext == "д" || ext == "l")
                            {
                                exactly = false;
                                exit = true;
                            }
                            else if (ext == "н" || ext == "y")
                            {
                                exactly = false;
                            }
                            else
                            {
                                Console.WriteLine("Вы ввели неправильное значение!");
                            }
                        }
                        break;
                }
            }
        }

        // Начало игры угадайки
        static void PlayGame()
        {
            Console.Clear();
            Console.WriteLine("=== Игра: Отгадай ответ ===");
            int a = InputValue.CheckInt("Введите число для a: ");

            double result = RandomNum.Task(a);
            Console.WriteLine("Попробуйте угадать число (округление до 2 знаков).");

            bool isGuessed = RandomNum.GuessNumber(result);
            if (isGuessed)
                Console.WriteLine("✅ Вы отгадали число!");
            else
                Console.WriteLine($"❌ Вы не отгадали. Правильный ответ: {result}");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
        // Конец игры угадайки

        // Об авторе
        static void Author()
        {
            Console.Clear();
            Console.WriteLine("------ Автор ------");
            Console.WriteLine("Бояков Алексей Юрьевич");
            Console.WriteLine("6101-090301D");
            Console.WriteLine("-------------------");
            Console.WriteLine("Нажмите клавишу...");
            Console.ReadKey();
        }
        // В С Ё


        // Начало сортировки
    static void SortArrays()
    {
        Console.Clear();
        Console.WriteLine("=== Сортировка массива ===");

        // Демонстрация конструктора с параметрами
        int n = InputValue.CheckArray();
        ArrayWorker worker1 = new ArrayWorker(n);

        // Демонстрация конструктора без параметров
        ArrayWorker worker2 = new ArrayWorker();

        Console.WriteLine("\n--- Массив созданный конструктором с параметрами ---");
        Console.WriteLine($"Количество элементов: {worker1.Count}");
        Console.Write("Исходный массив: ");
        worker1.PrintArray();

        Stopwatch swB = Stopwatch.StartNew();
        int[] arrBubble = worker1.BubbleSort();
        swB.Stop();

        Stopwatch swS = Stopwatch.StartNew();
        int[] arrSelection = worker1.SelectionSort();
        swS.Stop();

        Console.WriteLine($"\n1) Пузырьком — {swB.ElapsedMilliseconds} ms");
        Console.Write("Результат: ");

        Console.WriteLine("[ " + string.Join(", ", arrBubble) + " ]");

        Console.WriteLine($"\n2) Выбором — {swS.ElapsedMilliseconds} ms");
        Console.Write("Результат: ");
        Console.WriteLine("[ " + string.Join(", ", arrSelection) + " ]");
        

        Console.WriteLine("\n--- Массив созданный конструктором без параметров ---");
        Console.WriteLine($"Количество элементов: {worker2.Count}");
        Console.Write("Исходный массив: ");
        worker2.PrintArray();

        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
    // Конец сортировки


        // Начало игры сапёр
        static void MineSweeper()
        {
            Console.Clear();
            Console.WriteLine("Вы выбрали игру сапер, для победы откройте все ячейки, не попадя в мину! Удачи!");
            Console.ReadLine();

            bool exit = false;
            while (!exit)
            {

                Minesweeper.StartGame();
                Minesweeper.PlayMinesweeper();

                Console.WriteLine("Сыграть еще раз?");
                string leave = Console.ReadLine().ToLower();
                if (leave == "н" || leave == "y")
                    exit = true;
            }
        }
        //Конец игры В. С. Ё
    }
}