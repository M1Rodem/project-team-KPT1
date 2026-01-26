using System;

namespace Calculator.Core
{
    public class Calculator
    {
        public double Result { get; private set; }

        public Calculator()
        {
            Result = 0;
        }

        public double Add(double a, double b)
        {
            Result = a + b;
            return Result;
        }

        public double Subtract(double a, double b)
        {
            Result = a - b;
            return Result;
        }

        public void Clear()
        {
            Result = 0;
        }

        public override string ToString()
        {
            return $"Calculator result: {Result}";
        }
        public double Multiply(double a, double b)
        {
            Result = a * b;
            return Result;
        }

        public double Divide(double a, double b)
        {
            if (Math.Abs(b) < double.Epsilon)
            {
                throw new DivideByZeroException("Ошибка: деление на ноль!");
            }

            Result = a / b;
            return Result;
        }
    }
}