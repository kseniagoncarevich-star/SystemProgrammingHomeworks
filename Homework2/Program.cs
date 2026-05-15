using System;
using System.Runtime.InteropServices;

class Program
{

    [DllImport("ForHomework2.dll")]
    public static extern double Add(double a, double b);

    [DllImport("ForHomework2.dll")]
    public static extern double Subtract(double a, double b);

    [DllImport("ForHomework2.dll")]
    public static extern double Multiply(double a, double b);

    [DllImport("ForHomework2.dll")]
    public static extern double Divide(double a, double b);

    static void Main()
    {
        Console.WriteLine("Введите первое число:");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите второе число:");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Выберите операцию: +, -, *, /");
        string operation = Console.ReadLine();

        double result = 0;

        switch (operation)
        {
            case "+":
                result = Add(num1, num2);
                break;
            case "-":
                result = Subtract(num1, num2);
                break;
            case "*":
                result = Multiply(num1, num2);
                break;
            case "/":
                if (num2 != 0)
                {
                    result = Divide(num1, num2);
                }
                else
                {
                    Console.WriteLine("Ошибка: деление на ноль!");
                    return;
                }
                break;
            default:
                Console.WriteLine("Некорректная операция");
                return;
        }

        Console.WriteLine($"Результат: {result}");
    }
}