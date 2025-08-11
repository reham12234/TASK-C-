using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello \ninput the first number ");
            int first_num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("input the second number \n");
            int second_num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("What do you want to do with those numbers?\n[A]dd\r\n[S]ubtract\r\n[M]ultiply");
            char condition = Console.ReadKey().KeyChar;
            if (condition == 'S' || condition == 's')
                Console.WriteLine($"subtraction of two numbers = {Math.Abs(first_num - second_num)}");
            else if (condition == 'A' || condition == 'a')
                Console.WriteLine($"Addition of two numbers = {first_num + second_num}");
            else if (condition == 'M' || condition == 'm')
                Console.WriteLine($"Multiblication of two numbers = {first_num * second_num}");
            else
                Console.WriteLine("Invalid option");

            Console.WriteLine("Press any key to close");
            Console.ReadKey();
        }
    }
}
