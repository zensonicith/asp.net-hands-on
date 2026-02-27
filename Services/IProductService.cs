using MyWebApi.Domain.DTOs;
using MyWebApi.Domain.Model;

namespace MyWebApi.Services
{
    public interface IProductService
    {
        public List<Product> GetProducts();
        public Product GetProductById(int id);
        public void CreateProduct(ProductDTO productDto);
        public void UpdateProduct(int id, ProductDTO productDto);
        public void DeleteProduct(int id);
    }
}
