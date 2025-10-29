using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectsClass._01
{
    public  class Customer:Person
    {
        public Customer(string name, int number, string address) : base(name, number, address)
        {


        }

        public virtual void DispalyInfo()
        {
            
            Console.WriteLine($"Customer Name:{Name}\nCustomer Number:{Number}\nAdress:{Address}");
        return;
        }
    }
}

