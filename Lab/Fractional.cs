using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab
{
    internal class Fractional
    {

        #region Fields

        int numerator;
        int denominator;

        #endregion

        #region Constructors

        public Fractional(int _numerator)
        {
            numerator = _numerator;
            denominator = 1;
        }
        public Fractional(int _numerator, int _denominator)
        {
            numerator = _numerator;
            denominator = _denominator;
            Simplify();
        }

        #endregion

        #region Methods

        //Setters
        public void SetNumerator(int _numerator)
        {
            numerator = _numerator;
        }
        public void SetDenominator(int _denominator)
        {
            denominator = _denominator;
        }

        //Getters
        public int GetNumerator()
        {
            return numerator;
        }
        public int GetDenominator()
        {
            return denominator;
        }

        //Print
        public void Print()
        {
            if (denominator == 0)
                Console.WriteLine("Can't Divide By 0");
            else
                Console.WriteLine($"{numerator}/{denominator}");
        }

        public void Simplify()
        {
            int gcd = GCD(numerator, denominator);
            numerator /= gcd;
            denominator /= gcd;
        }

        //GCD
        private int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a == 0 ? 1 : a;
        }

        #endregion

    }
}
