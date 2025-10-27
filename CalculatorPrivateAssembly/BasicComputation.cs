using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorPrivateAssembly
{
    public class BasicComputation
    {
        public static float Addition(float num1, float num2)
        {
            return num1 + num2;
        }
        public static float Subtraction(float num1, float num2)
        {
            return num1 - num2;
        }
        public static float Multiplication(float num1, float num2)
        {
            return num1 * num2;
        }
        public static float Divide(float num1, float num2)
        {
            if (num2 == 0)
                throw new DivideByZeroException("Cannot divide by Zero!");
            return num1 / num2;
        }
    }
}
