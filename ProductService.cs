using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQLConsole1
{
    class ProductService
    {

        private readonly AppDbContext db;


        public ProductService()
        {
            db = new AppDbContext();
        }


        //Add product to database
        public void AddProduct(Product product)
        {
            db.Products.Add(product);
            db.SaveChanges();
            Console.WriteLine("Added product succesfully");
        }


        //Read all products in the database
        public List<Product> GetProducts()
        {
            return db.Products.ToList();
        }

        //Read ONE product from database
        public Product GetProduct(int id)
        {
            return db.Products.Find(id);
        }
    }
}
