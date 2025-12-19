using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab6
{
    internal class Customer
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int? Age { get; set; }

        public Customer(string name, string surname, int? age)
        {
            Name = name;
            Surname = surname;
            Age = age;
        }
        
    }
}
