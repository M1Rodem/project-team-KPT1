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
    }
}