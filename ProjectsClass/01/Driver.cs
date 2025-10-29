using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectsClass._01
{
    public  class Driver : Person
    {

        public Driver(string name, int number, string address,string Vnumber) : base(name, number, address)
        {
            this.Vnumber = Vnumber;    
        }

        public string Vnumber { get; set; }

        public void DispalyInfo()
        {
            Console.WriteLine($"Driver Name: {Name}\nDriver Number{Number}\n {Address}\nVechil Number{this.Vnumber}");

            return;
        }


    }

}
