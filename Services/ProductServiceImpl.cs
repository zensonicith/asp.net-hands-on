using Microsoft.Extensions.Caching.Memory;
using MyWebApi.Domain.DTOs;
using MyWebApi.Domain.Model;
using MyWebApi.Exceptions.CustomExceptions;
using MyWebApi.Mappers;
using Serilog;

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

        private readonly ProductMapper _mapper = new();
        private readonly ILogger<ProductServiceImpl> _logger;
        private readonly IMemoryCache _memoryCache;
        private readonly string _cacheKey = "list_products";

        public ProductServiceImpl(ILogger<ProductServiceImpl> logger, ProductMapper mapper, IMemoryCache memoryCache)
        {
            _logger = logger;
            _mapper = mapper;
            _memoryCache = memoryCache;
        }

        public List<Product> GetProducts()
        {
            // HIT flow
            if (_memoryCache.TryGetValue(_cacheKey, out List<Product>? cachedProducts))
            {
                _logger.LogInformation("[{Time}] Cache HIT for key: {CacheKey}", DateTime.Now, _cacheKey);
                return cachedProducts ?? [];
            }

            // MISS flow
            _logger.LogInformation("[{Time}] Cache MISS: {CacheKey} is expired or not existed. Loading new data....",
                DateTime.Now, _cacheKey);

            var options = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                .SetSlidingExpiration(TimeSpan.FromMinutes(2));

            _memoryCache.Set(_cacheKey, _products, options);

            return _products;
        }
        public Product GetProductById(int id)
        {
            return _products.First(p => p.Id == id) ?? throw new NotFoundException("Product not found!");
        }

        public void CreateProduct(ProductDTO productDto)
        {
            var product = _mapper.MapToModel(productDto);
            _products.Add(product);
            _memoryCache.Remove(_cacheKey);
        }
        public void UpdateProduct(int id, ProductDTO productDto)
        {
            var existingProduct = GetProductById(id);
            if (existingProduct != null)
            {
                existingProduct.Name = productDto.ProductName;
                existingProduct.Price = productDto.Price;
            }
            _memoryCache.Remove(_cacheKey);
        }
        public void DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            _memoryCache.Remove(_cacheKey);
        }
    }
}
