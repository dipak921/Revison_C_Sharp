using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 - Single Cast Delegate :
Singlecast delegate point to single method at a time. In this the delegate is assigned to a single methdo at a time.
They are derived from 
System.Delegate class.
 
 */

namespace Revison_C_Sharp
{
    public delegate void Calculation3(int num1, int num2);
    internal class Single_Cast_Delegate
    {
        public static void Addition (int num1, int num2)
        {
            int result = num1 + num2;
            Console.WriteLine("Addition is : {0}", result);
        }
        static void Main(string[] args)
        {
            Calculation3 obj = new Calculation3(Addition);
            obj(10, 20);










            Console.ReadLine();
        }
    }
}
