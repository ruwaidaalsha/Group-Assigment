using ProjectsClass._01;

namespace ProjectsClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer c1 = new Customer("Aisha", 1001, "Muscat, Oman");
            c1.DispalyInfo();
            Console.WriteLine("-------------------------");

            
            Driver d1 = new Driver("Ahmed", 202, "Seeb, Oman", "M-555");
            d1.DispalyInfo();
            Console.WriteLine("-------------------------");

       
            Delivery order1 = new Delivery();
            order1.driver = Status.Pending;   
            Console.WriteLine("Delivery Status:");
            order1.ShowDelivery();

            Console.WriteLine("-------------------------");
            order1.driver = Status.OnTheWay;  
            order1.ShowDelivery();

            Console.WriteLine("-------------------------");
            order1.driver = Status.Delivered; 
            order1.ShowDelivery();




        }
    }
}
