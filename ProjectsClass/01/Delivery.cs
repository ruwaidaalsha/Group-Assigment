using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectsClass._01
{
    public class Delivery
    {
    
        
          public Status driver { get; set; }


        public void ShowDelivery()
        {
            if (this.driver == Status.Pending) 
            
            {
                Console.WriteLine("Delivery still Pending");
            }

           else if (this.driver == Status.OnTheWay)

            {
                Console.WriteLine("Delivery On Way");
            }

            else if (this.driver == Status.OnTheWay)

            {
                Console.WriteLine(" yay! Delivery is Deliverd" );
            }


        }
        }
    }


