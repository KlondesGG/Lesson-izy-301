using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Leason1
{
    public class Math
    {
        private int sum(int[] numbers)
        {
            var result = 0;

            foreach (var number in numbers) {
                result += number;
            }

            return 0;
        }

        internal int Max(int[] numbers)
        {
            var result = numbers[0];
            foreach (var number in numbers) {
                    if (number > result)
                {
                    result = number;
                }
            }
            return result;
        }


        protected int Min(int[] numbers)
        {
            var result = numbers[0];
            foreach (var number in numbers)
            {
                if (number < result)
                {
                    result = number;
                }
            }
            return result;
        }

        public int factorial(int number)
        {
            var result = 0;

            for (int i = 0; i < number; i++)
            {
                result *= i;
            }

            return result;
        }
    }
}
