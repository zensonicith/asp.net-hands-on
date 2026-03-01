using MyWebApi.Domain.DTOs;
using MyWebApi.Domain.Model;
using Riok.Mapperly.Abstractions;

namespace MyWebApi.Mappers
{
    [Mapper]
    public partial class ProductMapper
    {
        [MapProperty(nameof(ProductDTO.ProductId), nameof(Product.Id))]
        [MapProperty(nameof(ProductDTO.ProductName), nameof(Product.Name))]
        public partial Product MapToModel(ProductDTO dto);
    }
}
