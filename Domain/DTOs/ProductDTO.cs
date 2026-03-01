using System.ComponentModel.DataAnnotations;

namespace MyWebApi.Domain.DTOs
{
    public class ProductDTO
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal Price { get; set; }
    }
}
