using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 - delegate meaning from google  a person sent or authoriexed to represent other in particular an elected representtive sent to a conferences.
- Delegate is  a type which holds a method's referecne in an object.
- Delegate is of reference type.
- Delegate signature should be as same as the method signature reference by a delegate.
- delegate can point to parameterized method and non parameterized method.
- Delegate Has No implemention means no boydy wiht {}.
- We can use invoke() method with delegate.
- Delegate are used to encapsulate a method.
 */

namespace Revison_C_Sharp
{
    public delegate void Calculation(int a, int b);
    class Delegates
    {
        public static void Addtion(int a, int b)
        {
            int result = a + b;
            Console.WriteLine("Addtion is : {0}", result);
        }

        public static void Substractio(int a, int b)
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
            Calculation obj = new Calculation(Delegates.Addtion);
            //obj(10, 20);
            obj.Invoke(10, 20);// second way to pass the value to the method

            obj = new Calculation(Delegates.Substractio);
            obj(10, 20);

            

            obj = Multi;
            obj(10, 20);


            Console.ReadLine();
        }
    }
}
