/*
Плотников Александр
2 подгруппа 
вариант 4
*/

using System;
using System.Diagnostics;
using System.Formats.Asn1;
using System.Runtime.Intrinsics.X86;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Выход");
            Console.WriteLine("4. Простой математический тест");
            Console.WriteLine("5. Сортировка массива");
            Console.Write("Ваш ответ: ");


            byte answer = PromptInput<byte>("", "Введите, пожалуйста, корректное значения: ");

            switch (answer)
            {
                case 1:
                    PlayGame();
                    break;
                case 2:
                    InfoAboutAutor();
                    break;
                case 3:
                    {
                        if (ConfirmAndExit())
                        {
                            Console.Clear();
                            Environment.Exit(0);
                        }
                        break;
                    }
                case 4:
                    SimpleMathTest();
                    break;
                case 5:
                    ArraySort();
                    break;
                default:
                    Console.WriteLine("Выберете, пожалуйста, предложенные варианты");
                    break;
            }
        }
    }

    //Метод валидации
    public static T PromptInput<T>(string promptMessage, string errorMessage, Predicate<T> customValidator = null) where T : IParsable<T>
    {
        Console.Write(promptMessage);

        while (true)
        {
            string input = Console.ReadLine();

            if (T.TryParse(input, null, out T result))
            {
                if (customValidator == null || customValidator(result))
                {
                    return result;
                }
            }
            Console.Write(errorMessage);
        }
    }

    //Метод игры "Угадайки"
    public static void PlayGame()
    {
        double a = 0;
        double b = 0;
        double c = 0;
        double result;

        char[] operandsChr = { 'a', 'b', 'c' };
        double[] operandsDbl = { a, b, c };

        for (byte i = 0; i < 3; i++)
        {
            char currentChr = operandsChr[i];

            string welcomeText = currentChr != 'c' ? $"Введите число {currentChr}: " : "Введите предполагаемый ответ: ";
            string errorText = currentChr != 'c' ? $"Введите корректное значение {currentChr}: " : "Введите корректное значение ответа: ";

            Predicate<double> validator = val => currentChr != 'b' || Math.Abs(val) >= 1;

            operandsDbl[i] = PromptInput<double>(welcomeText, errorText, validator);
        }

        a = operandsDbl[0];
        b = operandsDbl[1];
        c = operandsDbl[2];


        result = Calculate(a, b);

        GuessLogic(result);

        return;
    }

    //Метод вычисления математической функция
    public static double Calculate(double a, double b)
    {
        const double pi = Math.PI;
        double denominator = Math.Pow(Math.Sin(pi / 2 + a), 2);
        double logValue = Math.Log(Math.Pow(b, 4));
        double result;
        double roundRes;


        if (denominator != 0 && logValue >= 0)
        {
            result = Math.Pow(Math.Cos(pi), 7) + Math.Sqrt(logValue) / denominator;
            roundRes = Math.Round(result, 2);
            return roundRes;
        }
        else
        {
            Console.WriteLine("Ошибка в вычислениях (деление на ноль или отрицательный корень)");
            return -1;
        }
    }

    //Метод логики простого математический тест
    public static void SimpleMathTest()
    {
        char[] operators = { '+', '-', '*' };
        sbyte count = 0;
        int answer;
        int currectAnswer = 0;
        char answerMenu = '0';


        for (int i = 0; i < 3; i++)
        {
            int a = Random.Shared.Next(10);
            int b = Random.Shared.Next(10);
            int index = Random.Shared.Next(3);


            switch (operators[index])
            {
                case '-':
                    currectAnswer = a - b;
                    break;
                case '+':
                    currectAnswer = a + b;
                    break;
                case '*':
                    currectAnswer = a * b;
                    break;
            }

            Console.WriteLine($"Сколько будет {a} {operators[index]} {b}?");
            Console.Write("Ответ: ");

            answer = PromptInput<int>("", "Введите число: ");

            if (currectAnswer == answer)
            {
                ++count;
            }
        }


        Console.WriteLine($"Ваш результат: {count}");

        Predicate<char> validator = val => val == 'н' || val == 'д';

        string promptText = "Вернуться в меню? (д/н): ";
        string errorText = "Выберите, пожалуйста, корректный вариант (д/н): ";

        answerMenu = PromptInput<char>(promptText, errorText, validator);

        if (answerMenu == 'н')
        {
            Console.Clear();
            SimpleMathTest();
        }
        else if (answerMenu == 'д')
        {
            return;
        }
    }

    //Метод проверки выигрыша
    public static void GuessLogic(double currentResult)
    {
        bool isWin = false;
        sbyte count = 1;
        double c = 0;

        while (!isWin && count < 3)
        {
            if (currentResult == c)
            {
                isWin = true;
                Console.WriteLine("Вы выиграли! Поздравляю!");
            }
            else
            {
                Console.Write($"Ответ неверный. У вас осталось {3 - count} попыток\nПопробуйте ещё раз: ");
                count++;

                c = PromptInput<double>("", "Введите верные значения: ");
            }
        }

        if (count == 3)
        {
            Console.WriteLine($"Вы проиграли. Правильный ответ: {currentResult}");
        }
    }

    //Метод вывода информации об авторе
    public static void InfoAboutAutor()
    {
        Console.Clear();
        Console.WriteLine("Плотников Александр Евгеньевич 6105-090301D");
    }

    //Метод выхода
    public static bool ConfirmAndExit()
    {

        char answerExit;

        Predicate<char> validator = val => val == 'н' || val == 'д';

        string promptText = "Вы уверены, что хотите выйти (д/н): ";
        string errorText = "Выберите, пожалуйста, корректный вариант (д/н): ";

        answerExit = PromptInput<char>(promptText, errorText, validator);

        switch (answerExit)
        {
            case 'д': return true;
            case 'н': return false;
        }
        return false;
    }

    //Метод пункта сортировки массива
    public static void ArraySort()
    {
        int n = CheckLength();

        int[] array = CreateArray(n);
        int[] copyArray = CopyArray(array);
        int[] originArray = CopyArray(array);
        Stopwatch stopwatch = new Stopwatch();

        stopwatch.Start();
        BubbleSort(array);
        stopwatch.Stop();
        double bubbleTime = stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Reset();

        stopwatch.Start();
        ShellSort(copyArray);
        stopwatch.Stop();
        double shellTime = stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Reset();

        Console.WriteLine("Сортировка пузырьком до/после");
        PrintArray(array, originArray);
        Console.WriteLine($"{bubbleTime:F5} мс");

        Console.WriteLine("Сортировка Шелла до/после");
        PrintArray(copyArray, originArray);
        Console.WriteLine($"{shellTime:F5} мс");

    }

    //Метод проверки длины массива
    public static int CheckLength()
    {
        int n;

        Predicate<int> variable = val => val > 0;

        n = PromptInput<int>("Введите размер масива, который хотите создать: ", "Введите корректное значение длины: ", variable);

        return n;
    }

    //Метод инициализации массива
    public static int[] CreateArray(int n)
    {
        int[] array = new int[n];

        for (int i = 0; i < n; i++)
        {
            array[i] = Random.Shared.Next(-11, 11);
        }
        return array;
    }

    //Метод вывода массива в строку
    public static void PrintArray(int[] array, int[] originArray)
    {
        int length = array.Length;
        if (length > 10)
        {
            Console.WriteLine("Массив не может быть выведен на экран, так как длина больше 10");
        }
        else
        {
            string originArrayStr = string.Join(", ", originArray);
            string arrayStr = string.Join(", ", array);
            Console.WriteLine(originArrayStr);
            Console.WriteLine(arrayStr);
        }
    }

    //Метод копирования массива
    public static int[] CopyArray(int[] array)
    {
        int[] newArray = new int[array.Length];

        for (int i = 0; i < array.Length; i++)
        {
            newArray[i] = array[i];
        }
        return newArray;
    }

    //Метод сортировки пузырьком
    public static int[] BubbleSort(int[] array)
    {
        int n = array.Length;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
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

    //Метод сортировки Шелла
    static int[] ShellSort(int[] array)
    {
        int n = array.Length;

        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < n; i++)
            {
                int temp = array[i];
                int j;

                for (j = i; j >= gap && array[j - gap] > temp; j -= gap)
                {
                    array[j] = array[j - gap];
                }

                array[j] = temp;
            }
        }
        return array;
    }
}