using Tyuiu.GorbatenkoKR.Sprint4.Task3.V8.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4                                                               *");
        Console.WriteLine("* Тема: Двумерные массивы (статический ввод)                              *");
        Console.WriteLine("* Задание #4.3                                                            *");
        Console.WriteLine("* Вариант #8                                                              *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПб-26-1                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Дан двумерный целочисленный массив 5 на 5 элементов, заполненный        *");
        Console.WriteLine("* статическими значениями в диапазоне от 2 до 8.                          *");
        Console.WriteLine("* Найдите минимальный элемент в четвертом столбце массива.                *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

        int[,] array = new int[,] {
            { 4, 8, 3, 4, 8 },
            { 5, 3, 5, 7, 8 },
            { 3, 7, 2, 7, 7 },
            { 5, 2, 4, 6, 4 },
            { 4, 4, 6, 7, 2 }
        };

        Console.WriteLine("* Массив:                                                                 *");
        for (int i = 0; i < 5; i++)
        {
            Console.Write("* ");
            for (int j = 0; j < 5; j++)
            {
                Console.Write(array[i, j] + " ");
            }
            Console.WriteLine("                                                      *");
        }

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");

        Console.WriteLine(ds.Calculate(array));

        Console.ReadLine();
    }
}
