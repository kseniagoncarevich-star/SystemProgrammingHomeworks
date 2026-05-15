using System;
using System.Threading;
using System.Threading.Tasks;

public class Bankomat
{
    private decimal balance;
    private readonly object lockObject = new object();

    public Bankomat(decimal initialBalance = 0)
    {
        balance = initialBalance;
    }

    // Пополнение счета
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Некорректная сумма пополнения.");
            return;
        }

        lock (lockObject)
        {
            balance += amount;
            Console.WriteLine($"Пополнено: {amount}. Текущий баланс: {balance}");
        }
    }

    // Снятие средств
    public bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Некорректная сумма снятия.");
            return false;
        }

        lock (lockObject)
        {
            if (balance >= amount)
            {
                balance -= amount;
                Console.WriteLine($"Снято: {amount}. Текущий баланс: {balance}");
                return true;
            }
            else
            {
                Console.WriteLine($"Недостаточно средств для снятия: {amount}. Текущий баланс: {balance}");
                return false;
            }
        }
    }

    public decimal GetBalance()
    {
        lock (lockObject)
        {
            return balance;
        }
    }
}

class Program
{
    static void Main()
    {
        Bankomat bankomat = new Bankomat(1000); // начальный баланс

        while (true)
        {
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1 - Посмотреть баланс");
            Console.WriteLine("2 - Пополнить");
            Console.WriteLine("3 - Снять");
            Console.WriteLine("0 - Выйти");
            Console.Write("Введите номер действия: ");
            string input = Console.ReadLine();

            if (input == "1")
            {
                Console.WriteLine($"Текущий баланс: {bankomat.GetBalance()}");
            }
            else if (input == "2")
            {
                Console.Write("Введите сумму для пополнения: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    bankomat.Deposit(amount);
                }
                else
                {
                    Console.WriteLine("Некорректный ввод суммы.");
                }
            }
            else if (input == "3")
            {
                Console.Write("Введите сумму для снятия: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    bankomat.Withdraw(amount);
                }
                else
                {
                    Console.WriteLine("Некорректный ввод суммы.");
                }
            }
            else if (input == "0")
            {
                Console.WriteLine("Выход из программы.");
                break;
            }
            else
            {
                Console.WriteLine("Некорректный ввод. Попробуйте снова.");
            }
        }
    }
}