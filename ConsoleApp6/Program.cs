using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите k (натуральное число < 30): ");
        int k = int.Parse(Console.ReadLine());

        string form;

        if (k % 100 >= 11 && k % 100 <= 14)
        {
            form = "грибов";
        }
        else if (k % 10 == 1)
        {
            form = "гриб";
        }
        else if (k % 10 >= 2 && k % 10 <= 4)
        {
            form = "гриба";
        }
        else
        {
            form = "грибов";
        }

        Console.WriteLine("Мы нашли " + k + " " + form + " в лесу");
    }
}
