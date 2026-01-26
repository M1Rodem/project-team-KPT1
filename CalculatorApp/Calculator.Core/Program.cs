using System;

namespace Calculator.Core
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование Calculator ===");

            Calculator calc = new Calculator();

            // Тест сложения
            double sum = calc.Add(10, 5);
            Console.WriteLine($"10 + 5 = {sum}");
            Console.WriteLine($"Текущий результат: {calc.Result}");

            // Тест вычитания
            double diff = calc.Subtract(20, 8);
            Console.WriteLine($"20 - 8 = {diff}");
            Console.WriteLine($"Текущий результат: {calc.Result}");

            // Тест очистки
            calc.Clear();
            Console.WriteLine($"После Clear: {calc.Result}");

            Console.WriteLine("\nТестирование завершено!");

            // Тест умножения
            calc.Clear();
            double product = calc.Multiply(6, 7);
            Console.WriteLine($"\n6 * 7 = {product}");
            Console.WriteLine($"Текущий результат: {calc.Result}");

            // Тест деления
            calc.Clear();
            double quotient = calc.Divide(15, 3);
            Console.WriteLine($"15 / 3 = {quotient}");
            Console.WriteLine($"Текущий результат: {calc.Result}");

            // Тест деления на ноль (с обработкой исключения)
            try
            {
                calc.Clear();
                double error = calc.Divide(10, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"\nПоймано исключение: {ex.Message}");
            }
        }
    }
}