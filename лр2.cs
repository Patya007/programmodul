using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Витамин1
{
    internal class Program
    {
        class Vitamin
        {
            public string Name;
            public string Function;

            public void Take()
            {
                Console.WriteLine("Taking vitamin: " + Name);
            }
        }
        class VitaminC
        {
            public string source;
            public string benefit;
            public string dosage;
            public void Take()
            {
                Console.WriteLine("Vitamin" + Name + " is being absorbed. Function: " + " + Function);
            }
        }
        class Vitamin 
        {
        public string source;
        public string benefit;
        public string dosage;
         public void Take(
             )    
        {
            Console.WriteLine("Vitamin" + Name + " is being absorbed. Function: " + " + Function);
        }
        static void Main(string[] args)
        {
        }
    }
}
