using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ASSLINQ
{
    public class Product
    {
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
    }

    public class Customer
    {
        public string CustomerID { get; set; }
        public string CompanyName { get; set; }
        public string City { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
    }

    public static class ListGenerators
    {
        public static List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product { ProductName="Chai", Category="Beverages", UnitPrice=18, UnitsInStock=39 },
                new Product { ProductName="Chang", Category="Beverages", UnitPrice=19, UnitsInStock=17 },
                new Product { ProductName="Aniseed Syrup", Category="Condiments", UnitPrice=10, UnitsInStock=13 },
                new Product { ProductName="Chef Anton's Cajun Seasoning", Category="Condiments", UnitPrice=22, UnitsInStock=0 },
                new Product { ProductName="Ikura", Category="Seafood", UnitPrice=31, UnitsInStock=20 },
            };
        }

        public static List<Customer> GetCustomers()
        {
            return new List<Customer>
            {
                new Customer
                {
                    CustomerID="ALFKI",
                    CompanyName="Alfreds Futterkiste",
                    City="Berlin",
                    Orders = new List<Order>
                    {
                        new Order { OrderID=10643, OrderDate=new DateTime(1997,8,25)},
                        new Order { OrderID=10692, OrderDate=new DateTime(1997,10,3)},
                    }
                },
                new Customer
                {
                    CustomerID="ANATR",
                    CompanyName="Ana Trujillo Emparedados",
                    City="Mexico D.F.",
                    Orders = new List<Order>
                    {
                        new Order { OrderID=10308, OrderDate=new DateTime(1996,9,18)},
                    }
                }
            };
        }
    }
}