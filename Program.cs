using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp_LINQ_02
{
    using ASSLINQ;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;

    namespace ConsoleApp
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                // 1) Products من ListGenerators
                var products = ListGenerators.GetProducts();

                Console.WriteLine("All Products:");
                foreach (var p in products)
                    Console.WriteLine($"{p.ProductName} - {p.Category} - {p.UnitPrice} - {p.UnitsInStock}");
                Console.WriteLine();

                // 2) Customers 
                var customers = ListGenerators.GetCustomers();

                Console.WriteLine("All Customers:");
                foreach (var c in customers)
                    Console.WriteLine($"{c.CustomerID} - {c.CompanyName} - {c.City}");
                Console.WriteLine();

                // 3) Customers 
                try
                {
                    var xmlPath = "Customers.xml";
                    if (File.Exists(xmlPath))
                    {
                        XDocument xdoc = XDocument.Load(xmlPath);

                        var xmlCustomers = xdoc.Descendants("Customer")
                            .Select(c => new Customer
                            {
                                CustomerID = c.Element("CustomerID")?.Value,
                                CompanyName = c.Element("CompanyName")?.Value,
                                City = c.Element("City")?.Value,
                                Orders = c.Element("Orders") != null ?
                                    c.Element("Orders").Elements("Order")
                                    .Select(o => new Order
                                    {
                                        OrderID = int.Parse(o.Element("OrderID")?.Value ?? "0"),
                                        OrderDate = DateTime.Parse(o.Element("OrderDate")?.Value ?? DateTime.Now.ToString())
                                    }).ToList()
                                    : new List<Order>()
                            }).ToList();

                        Console.WriteLine("Customers from XML:");
                        foreach (var c in xmlCustomers)
                            Console.WriteLine($"{c.CustomerID} - {c.CompanyName} - {c.City}");
                    }
                    else
                    {
                        Console.WriteLine("File Customers.xml not found in project folder!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error reading XML: " + ex.Message);
                }

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }
    }
}