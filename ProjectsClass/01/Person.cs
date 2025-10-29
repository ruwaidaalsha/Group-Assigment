using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectsClass._01
{
    public abstract class Person
    {
        protected Person(string name, int number, string address)
        {
            Name = name;
            Number = number;
            Address = address;
        }

        public string Name { get; set; }
        public int Number { get; set; }
        public String Address { get; set; }
    }
}
