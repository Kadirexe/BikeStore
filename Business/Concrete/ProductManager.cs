using Business.Abstract;
using DataAccsess.Abstarct;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class ProductManager : IProductService
    {
         IProductDal _productDal;

        public ProductManager(IProductDal productDal)
        {
            // Constructor içeriği burada olabilir, örneğin veri erişim katmanına bağımlılık eklenebilir.
            _productDal = productDal;
        }
        public void Add(Product product)
        {
            if (product.ProductName.Length < 2)
            {
                Console.WriteLine("Ürün ismi en az 2 karakter olmalıdır.");
                return;
            }
            _productDal.Add(product);
        }

        public List<Product> GetAll()
        {
            return _productDal.GetAll();
        }

        public List<Product> GetAllByCategory(int CategoryId)
        {
           return _productDal.GetAllByCategory(CategoryId);
        }
    }
}
