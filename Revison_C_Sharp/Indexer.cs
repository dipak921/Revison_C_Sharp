using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 Definition
An indexer is a special kind of property in C# that allows an object to be indexed like an array. Instead of calling methods like GetItem(0) or SetItem(0, value), you can use the more natural syntax obj[0].

2. Purpose
Provides array-like access to class objects.

Encapsulates internal data structures while still offering intuitive access.

Improves readability and ease of use for collection-like classes.

3. Syntax Characteristics
Declared using the keyword this with parameters.

Must have at least one parameter (unlike normal properties).

Can have both get and set accessors, or only get (making it read-only).

The parameter type doesn’t have to be int; it can be string, char, or even custom types.

4. Key Features
Overloading: You can define multiple indexers with different parameter types.

Access Modifiers: Indexers can be public, private, or protected.

Polymorphism: Indexers can be overridden in derived classes.

Flexibility: They can represent one-dimensional, multi-dimensional, or associative collections.
 */
namespace Revison_C_Sharp
{
    class Employee
    {
        private int[] Age = new int[3];
        public int this[int index]
        {
            set
            {
                if (index >= 0 && index < Age.Length)
                {
                    if (value > 0)
                    {
                        Age[index] = value;
                    }
                    else
                    {
                        Console.WriteLine("Value is Invalid...");
                    }
                }
            }
            get
            {
                return Age[index];
            }
        }

    }
    class Indexer
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee(); 
            emp[2] = 5;
            Console.WriteLine(emp[2]); 






            Console.ReadLine();
        }
    }
}
