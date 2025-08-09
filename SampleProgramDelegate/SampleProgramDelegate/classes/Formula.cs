using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleProgramDelegate.classes
{
    public delegate int GetAnswer (int num1 , int num2);
    class Formula
    {
        public static int getSum(int  num1, int num2) => num1 + num2;
        
    }
}
