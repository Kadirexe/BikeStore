using Business.Concrete;
using DataAccess.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleUI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            ProductManager productManager = new ProductManager(new InMemoryProductDal());

            foreach (var product in productManager.GetAll())
            {
                Console.WriteLine(
                    $"ID: {product.ProductId} " +
                    $"| Ürün: {product.ProductName} " +
                    $"| Fiyat: {product.UnitPrice} TL " +
                    $"| Stok: {product.UnitsInStock}"
                    );
            }
        }
    }
}
