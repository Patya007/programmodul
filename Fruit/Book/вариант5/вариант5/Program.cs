using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace вариант5
{
    internal class Program
    {
        public class Tariff
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
            public Tariff(string name, decimal price)
            {
                Name = name; Price = price;
            }
        }
        public class PerSecTariff : Tariff
        {
            public decimal SecPrice { get; set; }
            public PerSecTariff(string name, decimal price, decimal secprice): base(name, price)
            {
                SecPrice = secprice;
            }
        }
        public class Subscriber
        {
            public string Name { get; set; }
            public string Phone { get; set; }
            public Subscriber(string name, string phone)
            {

                Name = name; Phone = phone;
            }
        }
        public class Company
        {
            public string Name { get; set; }
            public string TaxId { get; set; }
            public Company(string name, string id)
            {
                Name = name; TaxId = id;
            }
        }
        class Programm
        {
            static void Main()
            {
            }
        }
        }
    }