using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача2_сем3
{
    internal class Complex
    {
        public double Re { get; set; }
        public double Im { get; set; }
        public Complex(double re, double im)
        {
            Re = re;
            Im = im;
        }
        public Complex()
        {
            Re = 0.0;
            Im = 0.0;
        }

        public static Complex Add(Complex a, Complex b)
        {
            return new Complex(a.Re+b.Re, a.Im+b.Im);
        }

        public static Complex Subtract(Complex a, Complex b)
        {
            return new Complex(a.Re - b.Re, a.Im - b.Im);
        }

        public static Complex Multiply(Complex a, Complex b)
        {
            Complex c = new Complex();
            c.Re = a.Re * b.Re - a.Im * b.Im;
            c.Im = a.Re * b.Im + a.Im * b.Re;
            return c;
        }

        public static Complex Divide(Complex a, Complex b)
        {
            Complex c = new Complex();
            c.Re = (a.Re * b.Re + a.Im * b.Im) / (b.Re * b.Re + b.Im * b.Im);
            c.Im = (a.Im * b.Re + a.Re * b.Im) / (b.Re * b.Re + b.Im * b.Im);
            return c;
        }

        public double Module()
        {
            return Math.Sqrt(Re * Re + Im * Im);          
        }

        public double Argument() // в радианах
        {
            if (Re == 0 && Im == 0)
                return 0;

            return Math.Atan2(Im, Re);
        }

        public void Print()
        {
            if (Im >= 0)
                Console.WriteLine($"{Re:F3} + {Im:F3}i");
            else
                Console.WriteLine($"{Re:F3} - {Math.Abs(Im):F3}i");
        }

    }
}
