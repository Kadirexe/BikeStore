using DataAccsess.Abstarct;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Concrete
{
    public class InMemoryProductDal : IProductDal             
    {
        List<Product> _products; // Bellekte ürünleri tutacak bir liste
        public InMemoryProductDal()
        {
            // Bu constructor, ürünleri simüle etmek için örnek verilerle doldurulabilir.
            _products = new List<Product>()
            {
                new Product { ProductId = 1, CategoryId = 1, ProductName = "Yol Bisikleti", UnitPrice = 15000, UnitsInStock = 10 },
                new Product { ProductId = 2, CategoryId = 1, ProductName = "Dağ Bisikleti", UnitPrice = 12000, UnitsInStock = 5 },
                new Product { ProductId = 3, CategoryId = 2, ProductName = "Kask", UnitPrice = 850, UnitsInStock = 20 },
                new Product { ProductId = 4, CategoryId = 2, ProductName = "Eldiven", UnitPrice = 350, UnitsInStock = 100 },
            };
        }
        public void Add(Product product)
        {
            _products.Add(product);
        }

        public void Delete(Product product)
        {
           Product productToDelete = _products.SingleOrDefault(p => p.ProductId == product.ProductId);
            _products.Remove(productToDelete);
        }

        public List<Product> GetAll()
        {
           return _products;
        }

        public List<Product> GetAllByCategory(int categoryId)
        {
            return _products.Where(p => p.CategoryId == categoryId).ToList();
        }

        public void Update(Product product)
        {
            Product productToUpdate = _products.SingleOrDefault(p => p.ProductId == product.ProductId);
            productToUpdate.ProductName = product.ProductName;
            productToUpdate.CategoryId = product.CategoryId;
            productToUpdate.UnitPrice = product.UnitPrice;
            productToUpdate.UnitsInStock = product.UnitsInStock;
        }
    }
}
