using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicalOperatorn
{
    /*
     * Logical Operator is used to perform logical operations and resultant will be a boolean value like
     * Logical and(&&):
     * Where both statements should be true the resultant is also true.
     * R
     * Logical Or(||)
     * Logical Not(!):If it is true it will make false
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a number");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a number");
            int c = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("(a>b)&&(a>c) is {0}", (a > b) && (a > c));
            Console.WriteLine("(a<b)&&(a>c) is {0}", (a < b) && (a > c));
            Console.WriteLine("(a>b)&&(a<c) is {0}", (a > b) && (a < c));
            Console.WriteLine("(a<b)&&(a<c) is {0}", (a < b) && (a < c));

            Console.WriteLine("(a>b)||(a>c) is {0}", (a > b) || (a > c));
            Console.WriteLine("(a<b)|| (a>c) is {0}", (a < b) || (a > c));
            Console.WriteLine("(a>b)||(a<c) is {0}", (a > b) || (a < c));
            Console.WriteLine("(a<b)||(a<c) is {0}", (a < b) || (a < c));

            Console.WriteLine("!(a>b) is {0}", !(a > b));

        }
    }
}
