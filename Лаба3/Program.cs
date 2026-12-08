using System;
using System.Diagnostics;

namespace Laba3
{
    class Program
    {
        //Переменные
        static Random random = new Random();
        static Stopwatch timer = new Stopwatch();


        //Методы ввода
        static void Input(string text, out int num)
        {
            bool isntParse = false;

            Console.Write($"{text}: ");
            do
            {
                isntParse = !int.TryParse(Console.ReadLine(), out num);

                if (isntParse)
                {
                    Console.Write("Ошбка ввода. Повторите попытку: ");
                }
            }
            while (isntParse);
        }

        static void Input(string text, out double num)
        {
            bool isntParse = false;

            Console.Write($"{text}: ");
            do
            {
                isntParse = !double.TryParse(Console.ReadLine(), out num);

                if (isntParse)
                {
                    Console.Write("Ошбка ввода. Повторите попытку: ");
                }
            }
            while (isntParse);
        }

        static int InputArrayLenght()
        {
            bool isntParse = false;
            int arrayLen;

            Console.Write($"Введите длину массива: ");
            do
            {
                isntParse = !int.TryParse(Console.ReadLine(), out arrayLen);

                if (isntParse)
                {
                    Console.Write("Ошбка ввода. Повторите попытку: ");
                }
                else if (arrayLen < 1)
                {
                    Console.WriteLine("Ошибка: длина массива должна быть больше 0. Повторите попытку: ");
                }
            }
            while (isntParse);

            return arrayLen;
        }

        static char CharParse()
        {
            char symbol = '0';
            bool isNotParse = true;

            do
            {
                try
                {
                    symbol = char.Parse(Console.ReadLine());
                    isNotParse = false;
                }
                catch
                {
                    Console.Write("Ошибка ввода. Повторите попытку: ");
                    isNotParse = true;
                }
            }
            while (isNotParse);

            return symbol;
        }

        static char menuChoose(char minItem, char maxItem)
        {
            bool isntParse = false;
            char menuItem;

            Console.Write("Выберите пункт меню: ");
            do
            {
                isntParse = !char.TryParse(Console.ReadLine(), out menuItem);

                if (isntParse)
                {
                    Console.Write("Ошбка ввода. Повторите попытку: ");
                }
                else if (menuItem < minItem || minItem > maxItem)
                {
                    Console.Write("Такого пункта меню нет. Повторите попытку: ");
                    isntParse = true;
                }
            }
            while (isntParse);

            return menuItem;
        }

        static void Leave()
        {
            Console.Write("\nНажмите любую кнопку, чтобы выйти...");
            Console.ReadKey(true);
        }


        //Метод работы с массивами
        static int[] ArrayCreater(int n)
        {
            int[] array = new int[n];

            for (int i = 0; i < n; i++)
            {
                array[i] = random.Next(-100, 100 + 1);
            }

            return array;
        }

        static void ArrayPrint(int[] array)
        {
            string line = "";

            foreach (int i in array)
            {
                line += $"{i} ";
            }

            Console.WriteLine(line);
        }

        static int[] ArrayCloner(int[] array)
        {
            int[] arrayClone = (int[])array.Clone();

            return arrayClone;
        }


        //Сортировки
        public static double BubbleSort(int[] array)
        {
            timer.Restart();

            int tempVar;

            for (int i = array.Length - 1; i > 0; i--)
            {
                for (int j = 0; j < i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        tempVar = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = tempVar;
                    }
                }
            }
            timer.Stop();

            return timer.Elapsed.TotalMilliseconds;
        }

        public static double InsertionSort(int[] array)
        {
            timer.Restart();

            int tempVar;
            int j;

            for (int i = 1; i < array.Length; i++)
            {
                tempVar = array[i];
                j = i - 1;

                while (j >= 0 && array[j] > tempVar)
                {
                    array[j + 1] = array[j];
                    j--;
                }

                array[j + 1] = tempVar;
            }
            timer.Stop();

            return timer.Elapsed.TotalMilliseconds;
        }


        //Метод подпунктов меню
        static double Calculation(double a, double b)
        {
            const double PI = Math.PI;

            return Math.Round(PI * (Math.Pow(b, 5) / (Math.Sin(a) + 1)), 2);
        }

        static void GuessingGame(double result)
        {
            bool otgadaika = true;
            double otvet;

            for (int popitka = 2; popitka >= 0 && otgadaika; popitka--)
            {
                Input("Введите ваш ответ", out otvet);

                if (result == otvet)
                {
                    Console.WriteLine("\nВы отгадали!");
                    otgadaika = false;
                }
                else
                {
                    if (popitka > 0)
                    {
                        Console.Write($"Неверно. Осталось {popitka} попыток.\n");
                    }
                    else
                    {
                        Console.WriteLine($"\nВы проиграли! Правильный ответ {result}");
                    }
                }
            }
        }


        //Методы пунктов меню
        static void Guessing() 
        {
            double a, b;

            Console.WriteLine("\n- - - Отгадай загадку - - -");

            Input("Введите угол a в радианах", out a);

            if (Math.Round(Math.Sin(a), 2) + 1 == 0)
            {
                Console.WriteLine("Ошибка: допущено деление на 0.");
                return;
            }

            Input("Введите угол b в радианах", out b);

            GuessingGame(Calculation(a, b));
        }

        static void Information()
        {
            Console.WriteLine("\n- - - Об авторе - - -\n" +
                                          "ФИО: Панарина Анастасия Викторовна\n" +
                                          "Группа: 6105-090301D\n");
        }

        static void ArraySorting()
        {
            int n;
            int[] array, arrayClone;
            double sortingTime1, sortingTime2;

            Console.WriteLine("\n- - - Сортировка массива - - -");
            n = InputArrayLenght();
            array = ArrayCreater(n);
            arrayClone = ArrayCloner(array);

            if (n > 10)
            {
                Console.WriteLine("\nНельзя вывести массив длинной больше 10.");
            }
            else
            {
                Console.Write("\nВаш массив: ");
                ArrayPrint(array);
            }

            sortingTime1 = BubbleSort(array);
            sortingTime2 = InsertionSort(arrayClone);

            if (n <= 10)
            {
                Console.Write("\nВаш отсортированный массив: ");
                ArrayPrint(array);
            }

            Console.WriteLine($"\nВремя работы сортировки пузырьком: {sortingTime1} мс");
            Console.WriteLine($"Время работы сортировки вставкой: {sortingTime2} мс");
        }

        static bool Exit()
        {
            char exit;
            bool flag;

            Console.WriteLine("\n- - - Выход - - -");
            Console.Write("Вы уверены, что хотите выйти (д / н): ");

            do
            {
                flag = !char.TryParse(Console.ReadLine(), out exit);

                if (flag)
                {
                    Console.Write("Ошибка ввода. Повторите ввод: ");
                }
                else if (exit != 'д' && exit != 'н')
                {
                    Console.Write("Ошибка: нужно ввести либо да, либо нет. Повторите ввод: ");
                    flag = true;
                }
            }
            while (flag);
            Console.WriteLine();

            if (exit == 'д')
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        //Метод меню
        static void Main()
        {
            bool menuIsWorks = true;

            while (menuIsWorks)
            {
                Console.WriteLine("- - - Меню - - -");
                Console.WriteLine("1. Отгадай загадку");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");

                switch (menuChoose('1', '4'))
                {
                    case '1':
                        Guessing();
                        Leave();
                        break;

                    case '2':
                        Information();
                        Leave();
                        break;

                    case '3':
                        ArraySorting();
                        Leave();
                        break;

                    case '4':
                        menuIsWorks = ! Exit();
                        break;
                }

                Console.Clear();
            }
        }
    }
}