using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Domain.DTOs;
using MyWebApi.Domain.Model;
using MyWebApi.Services;
using MyWebApi.Utils.CustomPipeline;
using System.Security;
using System.Security.Claims;
using System.Security.Permissions;
using MyWebApi.Exceptions;
using MyWebApi.Exceptions.CustomExceptions;


namespace MyWebApi.Controllers
{
    // Add filter to verify apiToken in header for create, update and delete requests
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public ActionResult<List<Product>> GetProducts()
        {
            var products = _productService.GetProducts();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById([FromRoute] int id)
        {
            if (!User.HasClaim("permissions", "product-read"))
            {
                throw new ForbiddenAccessException("You do not have permission to interact with this endppint! Please login, redirect to login page...");
            }

            var product = _productService.GetProductById(id);
            if (product == null)
            {
                throw new NotFoundException($"Product ID not found: {id}");
            }
            return Ok(product);
        }

        //[ApiKey]
        [Authorize(Roles = "Senior")]
        [HttpPost]
        public IActionResult CreateProduct([FromBody] ProductDTO productDto)
        {
            _productService.CreateProduct(productDto);
            return CreatedAtAction(nameof(GetProductById), new { id = productDto.ProductId }, productDto);
        }

        //[ApiKey]
        [Authorize(Policy = "SeniorOnly")]
        [HttpPut("{id}")]
        public IActionResult UpdateProduct([FromRoute] int id, [FromBody] ProductDTO productDto)
        {
            var existingProduct = _productService.GetProductById(id);
            if (existingProduct == null)
            {
                throw new NotFoundException($"Product ID not found: {id}");
            }
            _productService.UpdateProduct(id, productDto);
            return Ok();
        }

        //[ApiKey]
        [Authorize(Policy = "SeniorOnly")]
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct([FromRoute] int id)
        {
            _productService.DeleteProduct(id);
            return NoContent();
        }
    }
}