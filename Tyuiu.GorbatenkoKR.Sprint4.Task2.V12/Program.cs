using Tyuiu.GorbatenkoKR.Sprint4.Task2.V12.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #4                                                               *");
        Console.WriteLine("* Тема: Одномерные массивы (генератор случайных чисел)                    *");
        Console.WriteLine("* Задание #4.2                                                            *");
        Console.WriteLine("* Вариант #12                                                             *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПб-26-1                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Дан одномерный целочисленный массив на 14 элементов заполненный         *");
        Console.WriteLine("* случайными в диапазоне от 4 до 9 подсчитать сумму                       *");
        Console.WriteLine("* нечетных элементов массива.                                             *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

        int[] array = new int[14];
        Random rnd = new Random();

        Console.Write("* Массив: {");
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = rnd.Next(4, 10); 
            if (i == array.Length - 1)
                Console.Write(array[i]);
            else
                Console.Write(array[i] + ", ");
        }
        Console.WriteLine("}");

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");

        Console.WriteLine(ds.Calculate(array));

        Console.ReadLine();
    }
}
