using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Lab
{
    internal struct Complex
    {

        #region Fields

        int real;
        int img;

        #endregion

        #region Constructors

        public Complex(int _real, int _img)
        {
            real = _real;
            img = _img;
        }

        #endregion

        #region Methods

        //Setters
        public void SetReal(int _real)
        {
            real = _real;
        }
        public void SetImg(int _img)
        {
            real = _img;
        }

        //Getters
        public int GetReal()
        {
            return real;
        }
        public int GetImg()
        {
            return img;
        }

        //Print
        public void Print()
        {
            if (img > 0)
                Console.WriteLine($"Complex Number => {real} + {img}i");
            else if (img < 0)
                Console.WriteLine($"Complex Number => {real}{img}i");
            else
                Console.WriteLine($"Complex Number => {real}");


        }

        #endregion


    }
}
