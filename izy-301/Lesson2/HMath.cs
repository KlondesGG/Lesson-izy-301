using System;
using System.Collections.Generic;
using System.Text;


    //internal class HMath:Lesson1.MMath
        namespace Lesson2
    {
        public class HMath
        {
            // Метод суммы
            public int Sum(int[] arr)
            {
                int sum = 0;
                foreach (int item in arr)
                {
                    sum += item;
                }
                return sum;
            }

            // Метод максимума
            public int Max(int[] arr)
            {
                int max = arr[0];
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] > max) max = arr[i];
                }
                return max;
            }

            // Метод минимума
            public int Min(int[] arr)
            {
                int min = arr[0];
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] < min) min = arr[i];
                }
                return min;
            }

            // Факториал 
            public int Factorial(int n)
            {
                int result = 1;
                for (int i = 1; i <= n; i++)
                {
                    result *= i;
                }
                return result;
            }
        }
    }


