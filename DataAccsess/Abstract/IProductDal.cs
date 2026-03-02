using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccsess.Abstarct
{
    public interface IProductDal
    {
        //Tüm ürünleri listeleme metodu
        List<Product> GetAll();

        // Yeni ürün ekleme metodu
        void Add(Product product);

        // Ürün güncelleme metodu
        void Update(Product product);

        // Ürün silme metodu
        void Delete(Product product);

        //  Belirli bir kategoriye ait ürünleri listeleme metodu (Özel istek)
        List<Product> GetAllByCategory(int categoryId);
    }
}
