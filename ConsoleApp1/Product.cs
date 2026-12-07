using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Product
    {
        public int id { get; }
        public string name { get; set; }
        private decimal price;

        public Product(int id, string name,decimal price)
        {
            this.id = id;
            this.name = name;
            Price = price;
            
        }

        public decimal Price{
            get { return price; }
            set
            {
                if (value <= 0)
                {
                    price = 100;
                }
                else
                {
                    price = value;
                }
            }
        }
        public override string ToString()
        {
            return $"Id: {id} Name: {name} Price: {price}";
        }

    }
}
