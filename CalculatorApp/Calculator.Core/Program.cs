using System;

namespace Calculator.Core
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            bool continueRunning = true;

            Console.WriteLine("=== КОНСОЛЬНЫЙ КАЛЬКУЛЯТОР ===");
            Console.WriteLine("Доступные операции: +, -, *, /, c (очистка), x (выход)");

            while (continueRunning)
            {
                try
                {
                    Console.WriteLine($"\nТекущий результат: {calculator.Result}");
                    Console.Write("Введите операцию (+, -, *, /, c, x): ");
                    string operation = Console.ReadLine()?.ToLower();

                    if (operation == "x")
                    {
                        continueRunning = false;
                        Console.WriteLine("Выход из калькулятора.");
                        continue;
                    }

                    if (operation == "c")
                    {
                        calculator.Clear();
                        Console.WriteLine("Результат очищен.");
                        continue;
                    }

                    if (operation != "+" && operation != "-" && operation != "*" && operation != "/")
                    {
                        Console.WriteLine("Неизвестная операция!");
                        continue;
                    }

                    Console.Write("Введите первое число: ");
                    if (!double.TryParse(Console.ReadLine(), out double num1))
                    {
                        Console.WriteLine("Ошибка ввода числа!");
                        continue;
                    }

                    Console.Write("Введите второе число: ");
                    if (!double.TryParse(Console.ReadLine(), out double num2))
                    {
                        Console.WriteLine("Ошибка ввода числа!");
                        continue;
                    }

                    double result = 0;
                    switch (operation)
                    {
                        case "+":
                            result = calculator.Add(num1, num2);
                            break;
                        case "-":
                            result = calculator.Subtract(num1, num2);
                            break;
                        case "*":
                            result = calculator.Multiply(num1, num2);
                            break;
                        case "/":
                            result = calculator.Divide(num1, num2);
                            break;
                    }

                    Console.WriteLine($"Результат: {num1} {operation} {num2} = {result}");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
                }
            }
        }
    }
}