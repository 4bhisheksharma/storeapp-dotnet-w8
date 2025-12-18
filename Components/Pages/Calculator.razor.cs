using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreApp.Components.Pages
{
    public partial class Calculator
    {
        protected double num1;
        protected double num2;
        protected double result;

        protected void Add()
        {
            result = num1 + num2;
        }

        protected void Subtract()
        {
            result = num1 - num2;
        }

        protected void Multiply()
        {
            result = num1 * num2;
        }

        protected void Divide()
        {
            if (num2 != 0)
                result = num1 / num2;
            else
                result = 0;
        }
    }

}
