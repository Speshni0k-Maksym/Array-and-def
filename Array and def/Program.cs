namespace Array_and_def
{
    using System;
    using System.Linq;

    class Program
    {
        static Random random = new Random();

        static void Task1()
        {
            double[] A = new double[5];
            double[,] B = new double[3, 4];

            Console.WriteLine("=== Завдання 1 ===");

            Console.WriteLine("Введіть 5 чисел для масиву A:");
            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"A[{i}] = ");
                while (!double.TryParse(Console.ReadLine(), out A[i]))
                {
                    Console.Write("Помилка! Введіть число: ");
                }
            }

            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    B[i, j] = Math.Round(random.NextDouble() * 100, 2);
                }
            }

            Console.WriteLine("\nМасив A:");
            Console.WriteLine(string.Join("\t", A));

            Console.WriteLine("\nМасив B:");
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    Console.Write($"{B[i, j]:F2}\t");
                }
                Console.WriteLine();
            }

            double max = double.MinValue;
            double min = double.MaxValue;
            double sum = 0;
            double product = 1;
            double sumEvenA = 0;
            double sumOddColumnsB = 0;

            foreach (double element in A)
            {
                if (element > max) max = element;
                if (element < min) min = element;
                sum += element;
                product *= element;

                if (element % 2 == 0)
                    sumEvenA += element;
            }

            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    double element = B[i, j];
                    if (element > max) max = element;
                    if (element < min) min = element;
                    sum += element;
                    product *= element;

                    if ((j + 1) % 2 != 0)
                        sumOddColumnsB += element;
                }
            }

            Console.WriteLine("\nРезультати обчислень:");
            Console.WriteLine($"Максимальний елемент: {max:F2}");
            Console.WriteLine($"Мінімальний елемент: {min:F2}");
            Console.WriteLine($"Загальна сума всіх елементів: {sum:F2}");
            Console.WriteLine($"Загальний добуток всіх елементів: {product:F2}");
            Console.WriteLine($"Сума парних елементів масиву A: {sumEvenA:F2}");
            Console.WriteLine($"Сума непарних стовпців масиву B: {sumOddColumnsB:F2}");
        }

        static void Task2()
        {
            Console.WriteLine("\n=== Завдання 2 ===");

            int[,] array = new int[5, 5];

            Console.WriteLine("Масив 5x5 (від -100 до 100):");
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    array[i, j] = random.Next(-100, 101);
                    Console.Write($"{array[i, j],5}");
                }
                Console.WriteLine();
            }

            int min = array[0, 0];
            int max = array[0, 0];
            int minRow = 0, minCol = 0, maxRow = 0, maxCol = 0;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (array[i, j] < min)
                    {
                        min = array[i, j];
                        minRow = i;
                        minCol = j;
                    }
                    if (array[i, j] > max)
                    {
                        max = array[i, j];
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            Console.WriteLine($"\nМінімальний елемент: {min} (позиція [{minRow},{minCol}])");
            Console.WriteLine($"Максимальний елемент: {max} (позиція [{maxRow},{maxCol}])");

            int sum = 0;
            bool startCounting = false;

            int[] flatArray = new int[25];
            int index = 0;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    flatArray[index++] = array[i, j];
                }
            }

            int minIndex = minRow * 5 + minCol;
            int maxIndex = maxRow * 5 + maxCol;

            int startIndex = Math.Min(minIndex, maxIndex);
            int endIndex = Math.Max(minIndex, maxIndex);

            for (int i = startIndex + 1; i < endIndex; i++)
            {
                sum += flatArray[i];
            }

            Console.WriteLine($"Сума елементів між мінімальним та максимальним: {sum}");
        }

        static void Task3()
        {
            Console.WriteLine("\n=== Завдання 3: Шифр Цезаря ===");

            Console.Write("Введіть рядок для шифрування: ");
            string input = Console.ReadLine();

            Console.Write("Введіть зсув (ціле число): ");
            if (!int.TryParse(Console.ReadLine(), out int shift))
            {
                Console.WriteLine("Помилка! Введіть ціле число.");
                return;
            }

            shift %= 33;

            string encrypted = CaesarCipher(input, shift);
            Console.WriteLine($"Зашифрований текст: {encrypted}");

            string decrypted = CaesarCipher(encrypted, -shift);
            Console.WriteLine($"Розшифрований текст: {decrypted}");
        }

        static string CaesarCipher(string text, int shift)
        {
            string alphabetLower = "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя";
            string alphabetUpper = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";

            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (alphabetLower.Contains(c))
                {
                    int index = alphabetLower.IndexOf(c);
                    int newIndex = (index + shift) % 33;
                    if (newIndex < 0) newIndex += 33;
                    result[i] = alphabetLower[newIndex];
                }
                else if (alphabetUpper.Contains(c))
                {
                    int index = alphabetUpper.IndexOf(c);
                    int newIndex = (index + shift) % 33;
                    if (newIndex < 0) newIndex += 33;
                    result[i] = alphabetUpper[newIndex];
                }
                else
                {
                    result[i] = c;
                }
            }

            return new string(result);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Оберіть завдання (1-3): ");
            string taskNumber = Console.ReadLine();

            switch (taskNumber)
            {
                case "1": Task1(); break;
                case "2": Task2(); break;
                case "3": Task3(); break;
                default: Console.WriteLine("Невірний номер завдання."); break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
