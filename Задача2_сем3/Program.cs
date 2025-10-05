using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача2_сем3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Complex current = new Complex();

            bool exit = true;
            while (exit)
            {
                Console.WriteLine("Меню программы");
                Console.WriteLine("1. Создать комплексное число");
                Console.WriteLine("2. Сложить два числа");
                Console.WriteLine("3. Вычесть из одного числа другое");
                Console.WriteLine("4. Умножить числа");
                Console.WriteLine("5. Поделить числа");
                Console.WriteLine("6. Модуль и аргумент числа");
                Console.WriteLine("7. Вернуть мнимую и вещественную часть числа");
                Console.WriteLine("q. Выход из программы");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            current = CreateNewNumber(current);
                            break;
                        case "2":
                            AddNumber(current);
                            break;
                        case "3":
                            SubtractNumber(current);
                            break;
                        case "4":
                            MultiplyNumber(current);
                            break;
                        case "5":
                            DiverceNumber(current);
                            break;
                        case "6":
                            FindModuleArgument(current);
                            break;
                        case "7":
                            current.Print();
                            break;
                        case "q":
                            exit = false;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                Console.WriteLine("Нажмите любую клавишу");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static Complex CreateNewNumber(Complex current)
        {
            Console.Write("Введите вещественную часть: ");
            double real = double.Parse(Console.ReadLine());

            Console.Write("Введите мнимую часть: ");
            double imaginary = double.Parse(Console.ReadLine());

            current = new Complex(real, imaginary);
            Console.Write("Новое число: ");
            current.Print();
            return current;
        }

        static void AddNumber(Complex current)
        {
            Console.Write("Текущее число: ");
            current.Print();

            Console.Write("Введите вещественную часть: ");
            double real = double.Parse(Console.ReadLine());
            Console.Write("Введите мнимую часть: ");
            double imaginary = double.Parse(Console.ReadLine());
            Complex number = new Complex(real, imaginary);

            Console.Write("Результат ({0}, {1}) + ({2},{3}) : ", current.Re, current.Im, number.Re, number.Im);
            current = Complex.Add(number, current);
            current.Print();
        }

        static void SubtractNumber(Complex current)
        {
            Console.Write("Текущее число: ");
            current.Print();

            Console.Write("Введите вещественную часть: ");
            double real = double.Parse(Console.ReadLine());
            Console.Write("Введите мнимую часть: ");
            double imaginary = double.Parse(Console.ReadLine());
            Complex number = new Complex(real, imaginary);

            Console.Write("Результат ({0}, {1}) - ({2},{3}) : ", current.Re, current.Im, number.Re, number.Im);
            current = Complex.Subtract(current, number);
            current.Print();
        }

        static void MultiplyNumber(Complex current)
        {
            Console.Write("Текущее число: ");
            current.Print();

            Console.Write("Введите вещественную часть: ");
            double real = double.Parse(Console.ReadLine());
            Console.Write("Введите мнимую часть: ");
            double imaginary = double.Parse(Console.ReadLine());
            Complex number = new Complex(real, imaginary);

            Console.Write("Результат ({0}, {1}) * ({2},{3}) : ", current.Re, current.Im, number.Re, number.Im);
            current = Complex.Multiply(current, number);
            current.Print();
        }

        static void DiverceNumber(Complex current)
        {
            Console.Write("Текущее число: ");
            current.Print();

            Console.Write("Введите вещественную часть: ");
            double real = double.Parse(Console.ReadLine());
            Console.Write("Введите мнимую часть: ");
            double imaginary = double.Parse(Console.ReadLine());
            Complex number = new Complex(real, imaginary);

            Console.Write("Результат ({0}, {1}) / ({2},{3}) : ", current.Re, current.Im, number.Re, number.Im);
            current = Complex.Divide(current, number);
            current.Print();
        }

        static void FindModuleArgument(Complex current)
        {
            Console.Write("Текущее число: ");
            current.Print();
            Console.WriteLine("\nМодуль числа: {0:F3}", current.Module());
            Console.WriteLine("Аргумент числа: {0:F3}", current.Argument());
        }
    }
}
