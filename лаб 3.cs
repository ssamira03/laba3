using System;
using System.Diagnostics;

class Program
{
    static Random rnd = new Random();

    static void Main()
    {
        bool vyhod = false;

        while (!vyhod)
        {
            Console.WriteLine();
            Console.WriteLine("Меню");
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Выход");

            int vibor = ReadInt("Выберите пункт: ");

            if (vibor == 1)
            {
                GameMenu();
            }
            else if (vibor == 2)
            {
                AboutAuthor();
            }
            else if (vibor == 3)
            {
                SortMenu();
            }
            else if (vibor == 4)
            {
                vyhod = ExitMenu();
            }
            else
            {
                Console.WriteLine("Такого пункта нет");
            }
        }
    }

    static void GameMenu()
    {
        double a = ReadA();
        double b = 3;
        double f = Calculate(a, b);

        Console.WriteLine("Попробуйте угадать ответ");
        Guess(f);
    }

    static void AboutAuthor()
    {
        Console.WriteLine("Автор: Салихова Самира");
        Console.WriteLine("Группа: 6103-090301D");
    }

    static void SortMenu()
    {
        int n = ReadArrayLength();
        int[] original = CreateArray(n);

        int[] arrayBubble = CopyArray(original);
        int[] arraySelection = CopyArray(original);

        Console.WriteLine("Массив до сортировки:");
        PrintArray(original);

        Stopwatch timer = new Stopwatch();

        timer.Start();
        arrayBubble = BubbleSort(arrayBubble);
        timer.Stop();
        double timeBubble = timer.Elapsed.TotalMilliseconds;

        timer.Restart();
        arraySelection = SelectionSort(arraySelection);
        timer.Stop();
        double timeSelection = timer.Elapsed.TotalMilliseconds;

        Console.WriteLine("Массив после сортировки пузырьком:");
        PrintArray(arrayBubble);
        Console.WriteLine("Массив после сортировки выбором:");
        PrintArray(arraySelection);

        Console.WriteLine("Время сортировки пузырьком: " + timeBubble.ToString("F4") + " мс");
        Console.WriteLine("Время сортировки выбором: " + timeSelection.ToString("F4") + " мс");

        if (timeBubble < timeSelection)
            Console.WriteLine("Быстрее сработала сортировка пузырьком.");
        else if (timeSelection < timeBubble)
            Console.WriteLine("Быстрее сработала сортировка выбором.");
        else
            Console.WriteLine("Время одинаковое.");
    }

    static bool ExitMenu()
    {
        Console.Write("Вы хотите выйти? Выберите д/н: ");
        string otv = Console.ReadLine();

        while (otv != "д" && otv != "н")
        {
            Console.WriteLine("Введите д или н");
            otv = Console.ReadLine();
        }

        if (otv == "н")
        {
            return false;
        }

        Console.WriteLine("Выход из программы");
        return true;
    }

    static int ReadInt(string message)
    {
        int number;
        Console.Write(message);
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Ошибка! Введите целое число: ");
        }
        return number;
    }

    static double ReadDouble(string message)
    {
        double number;
        Console.Write(message);
        while (!double.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Ошибка! Введите число: ");
        }
        return number;
    }

    static double ReadA()
    {
        double a = ReadDouble("Введите a: ");

        while (Math.Abs(Math.Cos(2 * a)) == 0)
        {
            Console.WriteLine("Тангенс не существует для этого значения");
            a = ReadDouble("Введите другое a: ");
        }
        return a;
    }

    static int ReadArrayLength()
    {
        int n = ReadInt("Введите размер массива: ");

        while (n <= 0)
        {
            Console.WriteLine("Размер должен быть больше 0!");
            n = ReadInt("Введите размер массива: ");
        }
        return n;
    }

    static double Calculate(double a, double b)
    {
        return (Math.Sin(a) + Math.Tan(2 * a)) / Math.Sqrt(Math.Log(Math.E * Math.E, b));
    }

    static void Guess(double correctAnswer)
    {
        const int maxColPopitok = 3;
        int colPopitok = 0;
        bool ugadal = false;

        while (colPopitok < maxColPopitok && !ugadal)
        {
            double otvet = ReadDouble("Ваш ответ: ");
            colPopitok++;

            if (Math.Round(otvet, 2) == Math.Round(correctAnswer, 2))
            {
                Console.WriteLine("Правильно! Вы выиграли!");
                ugadal = true;
            }
            else
            {
                Console.WriteLine("Неправильно!");
                if (colPopitok < maxColPopitok)
                {
                    Console.WriteLine("Осталось попыток: " + (maxColPopitok - colPopitok));
                }
            }
        }

        if (!ugadal)
        {
            Console.WriteLine("Вы проиграли!");
            Console.WriteLine("Правильный ответ: " + correctAnswer.ToString("F2"));
        }
    }

    static int[] CreateArray(int n)
    {
        int[] array = new int[n];
        for (int i = 0; i < n; i++)
        {
            array[i] = rnd.Next(-100, 100);
        }
        return array;
    }

    static int[] CopyArray(int[] array)
    {
        int[] copy = new int[array.Length];
        for (int i = 0; i < array.Length; i++)
        {
            copy[i] = array[i];
        }
        return copy;
    }

    static void PrintArray(int[] array)
    {
        if (array.Length > 10)
        {
            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            return;
        }

        foreach (int x in array)
        {
            Console.Write(x + " ");
        }
        Console.WriteLine();
    }

    static int[] BubbleSort(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - 1 - i; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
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

            int temp = array[i];
            array[i] = array[minIndex];
            array[minIndex] = temp;
        }
        return array;
    }
}