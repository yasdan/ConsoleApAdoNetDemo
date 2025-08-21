using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApAdoNetDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Call the method to show data from the Customer table
            DbConnections.ShowDataFromCustomer();
            // Wait for user input before closing the console window
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
