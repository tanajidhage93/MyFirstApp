using System;
using System.Collections.Generic;

namespace PrimeNumber
{
    class Program
    {
        public static void Main(string[] args)
        {
            int Number;
            Console.WriteLine("Enter a number: ");
            Number = Convert.ToInt32(Console.ReadLine());

            if(IsPrime(Number))
            {
                Console.WriteLine("The number is Prime.");
            }
            else
            {
                Console.WriteLine("The number is not Prime.");
            }
        }

        public static bool IsPrime(int number)
        {
            if (number <= 1)
            {
                return false;
            }

            for(int i = 2; i < number; i++)
            {
                if(number % i == 0)
                    return false;
            }

            return true;
        }
    }
}