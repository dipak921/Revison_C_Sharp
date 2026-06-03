using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 MULTICAST DELEGATE :
- When a delegate is wrapped with more than one method that is known as a multicast delegate.
In C#, delegates are multicast, which means that they can point to more than one function at a time. they are derived from 
System.MulticastDelegate class.
We can use += and -= assignenment operators to implement multi cast delegates.

 */

namespace Revison_C_Sharp
{
    public delegate void Calculation4(int num1, int num2);
    internal class Multicast_Delegate
    {
        public static void Addtion(int a, int b)
        {
            int result = a + b;
            Console.WriteLine("Addtion is : {0}", result);
        }

        public static void Substraction(int a, int b)
        {
            int result = a - b;
            Console.WriteLine("Sub is : {0}", result);
        }

        public static void Multi(int a, int b)
        {
            int result = a * b;
            Console.WriteLine("Multiplication is : {0}", result);
        }


        static void Main(string[] args)
        {
            Calculation4 obj = new Calculation4(Addtion);
            obj += Substraction;
            obj += Multi;
            obj(10, 5);


            Console.ReadLine();
        }
    }
}
