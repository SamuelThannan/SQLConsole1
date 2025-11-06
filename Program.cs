using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace SQLConsole1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var dbService = new ProductService();

            //-- ADD PRODUCT --
            //Product potato = new Product();
            //potato.Name = "Gifflar";
            //potato.Price = 1.99m;
            //potato.CreateDate = DateTime.Now;


            //dbService.AddProduct(potato);

            //-- GET ALL PRODUCTS --
            //Console.WriteLine("All the products in the database:");

            //var products = dbService.GetProducts();

            //foreach(var p in products)
            //{
            //    Console.WriteLine($"{p.Id} {p.Name} {p.Price}");
            //}

            Console.WriteLine("Reading one product from DB");
            var product = dbService.GetProduct(5);
            Console.WriteLine(product.Name);

        }
    }
}
