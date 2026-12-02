using System;

namespace Uppgift_5._4
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] namn = { "Alexander", "Erik", "Anna", "Lisa", "David" };

            string första = namn[0];

            foreach (string namn1 in namn)
            {
                if (string.Compare(namn1, första) < 0)
                {
                    första = namn1;
                }
            }

            Console.WriteLine("Första namnet i bokstavsordning är: " + första);
        }
    }
}