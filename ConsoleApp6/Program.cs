using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите число (k < 30): ");
        int k = int.Parse(Console.ReadLine());

        if (k < 1 || k >= 30)
        {
            Console.WriteLine("Число должно быть от 1 до 29.");
            return;
        }

        string word;

        switch (k)
        {
            case 1:
            case 21:
                word = "гриб";
                break;

            case 2:
            case 3:
            case 4:
            case 22:
            case 23:
            case 24:
                word = "гриба";
                break;

            default:
                word = "грибов";
                break;
        }

        Console.WriteLine($"Мы нашли {k} {word} в лесу.");
    }
}
