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
        }
    }
}