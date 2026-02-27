using MyWebApi.Domain.DTOs;
using MyWebApi.Domain.Model;

namespace MyWebApi.Services
{
    public class ProductServiceImpl : IProductService
    {
        private readonly List<Product> _products = new()
        {
                new Product { Id = 1, Name = "AC Milan jersey", Price = 10.0m },
                new Product { Id = 2, Name = "LG 24inch monitor", Price = 20.0m },
                new Product { Id = 3, Name = "Oudwood table", Price = 30.0m }
        };

        public List<Product> GetProducts()
        {
            return _products;
        }
        public Product GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public void CreateProduct(ProductDTO productDto)
        {
            _products.Add(new Product
            {
                Id = productDto.ProductId,
                Name = productDto.ProductName,
                Price = productDto.Price
            });
        }
        public void UpdateProduct(int id, ProductDTO productDto)
        {
            var existingProduct = GetProductById(id);
            if (existingProduct != null)
            {
                existingProduct.Name = productDto.ProductName;
                existingProduct.Price = productDto.Price;
            }
        }
        public void DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }        
    }
}
