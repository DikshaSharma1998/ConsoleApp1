using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp1
{
    internal class Program
    {
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Econtact());


            //data types in C#
            /*
                integer = int 4
                floating point number = floart f; 4 bytes
                charater 2 = char;
                boolean 1
                string 2
                long 8
             */

            //read lines
           /* string st = Console.ReadLine();
            Console.WriteLine(st);

            //type casting
            int a = 2;
            float b = 3.4f;
            double c = 43.2d;
            bool d = false;
            string e = "help";
            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);

            //Types of type casting
            //implicit casting
            //char to int to long to flot to double

            //explicit casting
            //int x = (int) 3.5


            Console.Write("test"); // use write and writeline function in for print 
            Console.ReadLine();// used for stay on the screen*/
        }
    }
}
