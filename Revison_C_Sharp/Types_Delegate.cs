using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 TYPES OF DELEGATES
- Multiple Delegates :
In c#, a user can invoke multiple delegates within a single program. Depending on the 
delegate name or the type of parameters passed to the delegate, the appropriate delegate is invoked.
 
 */
namespace Revison_C_Sharp
{
    public delegate void Calculation1(int a, int b);
    public delegate void show_Delegate();
    public delegate void Calculation2(int num);
    internal class Types_Delegate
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
        public static void Show()
        {
            Console.WriteLine("This is a show method");
        }

        public static void Square(int num)
        {
            int result = num * num;
            Console.WriteLine("Square is : {0}", result);
        }

        public static void Cube(int num)
        {
            int result = num * num * num;
            Console.WriteLine("Cube is : {0}", result);
        }

        static void Main(string[] args)
        {
            show_Delegate obj = new show_Delegate(Show);
            obj.Invoke();


            Calculation2 obj1 = new Calculation2(Square);
            obj1.Invoke(5);
            Calculation2 obj2 = new Calculation2(Cube);
            obj2.Invoke(5);






            Console.ReadLine();
        }
    }
}
