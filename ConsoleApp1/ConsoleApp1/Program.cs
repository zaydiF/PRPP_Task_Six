using System;

namespace OOPTasksSet2
{
    // ═══════════════════════════════════════════════════════════
    // ЗАДАЧА 1: Класс «Книга» (Book)
    // ═══════════════════════════════════════════════════════════
    public class Book
    {
        // Публичные поля с начальным значением для title
        public string title = "Неизвестно";
        public string author;
        public int year;

        // Метод вывода информации о книге
        public void DisplayInfo()
        {
            Console.WriteLine($"Название: {title}, Автор: {author}, Год: {year}");
        }
    }

    // ═══════════════════════════════════════════════════════════
    // ЗАДАЧА 2: Класс «Счет в банке» (BankAccount)
    // ═══════════════════════════════════════════════════════════
    public class BankAccount
    {
        // Публичные поля
        public string accountNumber;
        public double balance = 0; // Начальное значение 0

        // Метод внесения средств
        public void Deposit(double amount)
        {
            balance += amount;
            Console.WriteLine($"Внесено {amount}. Текущий баланс: {balance}");
        }

        // Метод снятия средств
        public void Withdraw(double amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Недостаточно средств");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Снято {amount}. Текущий баланс: {balance}");
            }
        }
    }

    // ═══════════════════════════════════════════════════════════
    // ЗАДАЧА 3: Структура «Точка на координатной плоскости» (Point)
    // ═══════════════════════════════════════════════════════════
    public struct Point
    {
        // Публичные поля координат
        public int X;
        public int Y;

        // Метод перемещения точки
        public void Move(int deltaX, int deltaY)
        {
            X += deltaX;
            Y += deltaY;
        }

        // Метод вывода координат
        public void PrintCoordinates()
        {
            Console.WriteLine($"Точка: ({X}, {Y})");
        }
    }

    // ═══════════════════════════════════════════════════════════
    // ГЛАВНЫЙ КЛАСС ПРОГРАММЫ
    // ═══════════════════════════════════════════════════════════
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     КОНСОЛЬНОЕ ПРИЛОЖЕНИЕ: 3 ЗАДАЧИ ПО ООП (НАБОР 2)     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            // ═══════════════════════════════════════════════════════
            // РЕШЕНИЕ ЗАДАЧИ 1: Книга
            // ═══════════════════════════════════════════════════════
            Console.WriteLine("┌────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ ЗАДАЧА 1: Класс «Книга» (Основы класса)                   │");
            Console.WriteLine("└────────────────────────────────────────────────────────────┘");

            // Создание объекта класса Book
            Book myBook = new Book();

            // Присваивание значений полям
            myBook.title = "Мастер и Маргарита";
            myBook.author = "Михаил Булгаков";
            myBook.year = 1967;

            // Вызов метода DisplayInfo()
            Console.WriteLine("→ Вызов метода DisplayInfo():");
            myBook.DisplayInfo();

            // Вывод значений полей по отдельности (прямое обращение)
            Console.WriteLine("\n→ Прямое обращение к полям:");
            Console.WriteLine($"Название: {myBook.title}");
            Console.WriteLine($"Автор: {myBook.author}");
            Console.WriteLine($"Год: {myBook.year}");
            Console.WriteLine();

            // ═══════════════════════════════════════════════════════
            // РЕШЕНИЕ ЗАДАЧИ 2: Счет в банке
            // ═══════════════════════════════════════════════════════
            Console.WriteLine("┌────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ ЗАДАЧА 2: Класс «Счет в банке» (Изменение состояния)       │");
            Console.WriteLine("└────────────────────────────────────────────────────────────┘");

            // Создание объекта счета и установка номера
            BankAccount myAccount = new BankAccount();
            myAccount.accountNumber = "40817810099910004312";

            Console.WriteLine($"Создан счет №: {myAccount.accountNumber}");
            Console.WriteLine($"Начальный баланс: {myAccount.balance}\n");

            // Внесение 500
            Console.WriteLine("→ Операция: Deposit(500)");
            myAccount.Deposit(500);

            // Снятие 200
            Console.WriteLine("\n→ Операция: Withdraw(200)");
            myAccount.Withdraw(200);

            // Попытка снять 400 (недостаточно средств)
            Console.WriteLine("\n→ Операция: Withdraw(400) - проверка недостатка средств");
            myAccount.Withdraw(400);
            Console.WriteLine();

            // ═══════════════════════════════════════════════════════
            // РЕШЕНИЕ ЗАДАЧИ 3: Точка на координатной плоскости
            // ═══════════════════════════════════════════════════════
            Console.WriteLine("┌────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ ЗАДАЧА 3: Структура «Точка на координатной плоскости»      │");
            Console.WriteLine("└────────────────────────────────────────────────────────────┘");

            // Способ 1: Создание с использованием new
            Console.WriteLine("→ Способ 1: Создание с использованием new");
            Point p1 = new Point();
            p1.X = 10;
            p1.Y = 20;
            Console.Write("Точка p1: ");
            p1.PrintCoordinates();

            // Способ 2: Создание без использования new
            Console.WriteLine("\n→ Способ 2: Создание без использования new");
            Point p2; // Просто объявляем переменную
            // Перед использованием полей необходимо их инициализировать!
            p2.X = 5;  // Обязательная инициализация!
            p2.Y = 8;  // Обязательная инициализация!
            Console.Write("Точка p2: ");
            p2.PrintCoordinates();

            // Перемещение точки p1
            Console.WriteLine("\n→ Перемещение точки p1 на (5, -3) методом Move(5, -3)");
            p1.Move(5, -3);
            Console.Write("Точка p1 после перемещения: ");
            p1.PrintCoordinates();

            // Проверка, что p2 не изменилась
            Console.Write("\nТочка p2 (без изменений): ");
            p2.PrintCoordinates();

            // ═══════════════════════════════════════════════════════
            Console.WriteLine("\n════════════════════════════════════════════════════════════");
            Console.WriteLine("              Все задачи выполнены успешно!                 ");
            Console.WriteLine("════════════════════════════════════════════════════════════");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}