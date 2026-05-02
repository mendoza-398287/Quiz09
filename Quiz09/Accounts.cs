using System;

namespace Accounts
{
    class Accounts
    {
        public int account_number;
    }
}

namespace StudentExercises
{
    struct Product
    {
        public string code;
        public string description;
        public double price;
    }
    class Person
    {
        public string full_name;

        public Person()
        {
            full_name = "Rhobbie Mendoza";
        }
    }

    class Account
    {
        static double getCircleDiameter(double radius)
        {
            return radius * 2;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Circle Diameter ===");
            double diameter = getCircleDiameter(5);
            Console.WriteLine("Diameter: " + diameter);

            Console.WriteLine("\n=== Product ===");
            Product p = new Product();
            p.code = "P001";
            p.description = "Ballpen";
            p.price = 10.50;
            Console.WriteLine("Code: " + p.code);
            Console.WriteLine("Description: " + p.description);
            Console.WriteLine("Price: " + p.price);

            Console.WriteLine("\n=== Person ===");
            Person person = new Person();
            Console.WriteLine("Full Name: " + person.full_name);

            Console.WriteLine("\n=== Account ===");
            Accounts.Accounts acc = new Accounts.Accounts();
            acc.account_number = 12345;
            Console.WriteLine("Account Number: " + acc.account_number);

            Console.ReadLine();
        }
    }
}
