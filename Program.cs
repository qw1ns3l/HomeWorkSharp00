namespace HomeWorkSharp00;

using System;
class Program
{
    static void Main(string[] args)
    {
        //задача 1
        Console.WriteLine("Задача 1\n");
        Console.Write("Введите A: ");
        int A = int.Parse(Console.ReadLine());
        Console.Write("Введите B: ");
        int B = int.Parse(Console.ReadLine());
        Console.Write("Введите C: ");
        int C = int.Parse(Console.ReadLine());

        if (C > A || C > B)
        {
            Console.WriteLine("Нельзя разместить ни одного квадрата");
        }
        else
        {
            int countA = A / C;
            int countB = B / C;
            int total = countA * countB;
            int freeArea = A * B - total * C * C;
            Console.WriteLine($"Количество квадратов: {total}");
            Console.WriteLine($"Свободная площадь: {freeArea}");
        }

        // Задача 2
        Console.WriteLine("\nЗадача 2\n");
        double S = 10000;
        double P;
        int K = 0;

        Console.WriteLine("Введите значения P: ");
        P = double.Parse(Console.ReadLine());

        if (P <= 0 || P >= 25)
        {
            Console.WriteLine("P должна быть больше чем 0 и меньше чем 25");
            return;
        }

        while (S <= 11000)
        {
            S = S + S * P / 100;
            K++;

        }
        Console.WriteLine("Кол-во месяцев: " + K);
        Console.WriteLine("Итоговый размер вклада: " + S);

        // Задача 3
        Console.WriteLine("\nЗадача 3\n");
        int z = 3;
        int x = 7;
        if (z <= 0 || x <= 0 || z >= x)
        {
            Console.WriteLine("A и B должны быть положительными, A должна быть меньше чем B");
            return ;
        }
        for (int i = z; i <= x; i++)
        {
            for (int j = i; j <= x; j++)
            {
                Console.Write(i + " ");

            }
            Console.WriteLine();
        }

        // Задача 4
        Console.WriteLine("\nЗадача 4\n");
        Console.Write("Введите N: ");
        int N = int.Parse(Console.ReadLine());
        int reversed = 0;
        while (N > 0)
        {
            reversed = reversed * 10 + N % 10;
            N /= 10;
        }
        Console.WriteLine($"Перевернутое число: {reversed}");
    }




}
