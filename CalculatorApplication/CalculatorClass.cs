using System;

namespace CalculatorApplication
{
    public delegate T Formula<T>(T arg1, T arg2);

    public class CalculatorClass
    {
        public Formula<double> info;

        public double GetSum(double sum1, double sum2)
        {
            return sum1 + sum2;
        }

        public double GetDifference(double diff1, double diff2)
        {
            return diff1 - diff2;
        }

        public double GetProduct(double prod1, double prod2)
        {
            return prod1 * prod2;
        }

        public double GetQuotient(double quot1, double quot2)
        {
            if (quot2 == 0)
            {
                MessageBox.Show("Cannot divide by zero.");
            }
            return quot1 / quot2;
        }


        public event Formula<double> CalculateEvent
        {
            add
            {
                Console.WriteLine("Added the Delegate");
                info += value;
            }
            remove
            {
                Console.WriteLine("Removed the Delegate");
                info -= value;
            }
        }

        
    }
}
