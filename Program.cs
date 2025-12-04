using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Product_of_three_numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" This programm a product_of_three_numbers :)))");

            Console.WriteLine("Enter your first number");

            string first_number = Console.ReadLine();

            int a = Convert.ToInt32(first_number);

            Console.WriteLine("Enter your second number");

            string second_number = Console.ReadLine();

            int b = Convert.ToInt32(second_number);

            Console.WriteLine("Enter your third number");

            string third_number = Console.ReadLine();

            int c = Convert.ToInt32(third_number);

            int result_sum = a + b + c;
            
            int result_multiplication = a * b * c;

            Console.WriteLine("The sum of your tree numbers are: " + result_sum);
            Console.WriteLine("The multiplication of your numbers are: " + result_multiplication);

            Console.WriteLine("Press Enter to close this window :))))");


        }
    }
}
