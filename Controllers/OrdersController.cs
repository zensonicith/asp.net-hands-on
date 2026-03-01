using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Domain.DTOs;
using MyWebApi.Services;
using MyWebApi.Exceptions;
using MyWebApi.Exceptions.CustomExceptions;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrderWrite")]
    [Authorize(Policy = "OrderRead")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = _orderService.GetOrders();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderById([FromRoute] int id)
        {
            var order = _orderService.GetOrderById(id);
            if (order == null)
            {
                throw new NotFoundException($"Order ID not found: {id}");
            }
            return Ok(order);
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] OrderDTO orderDto)
        {
            _orderService.CreateOrder(orderDto);
            return CreatedAtAction(nameof(GetOrderById), new { id = orderDto.OrderId }, orderDto);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateOrder([FromRoute] int id, [FromBody] OrderDTO orderDto)
        {
            var existingOrder = _orderService.GetOrderById(id);
            if (existingOrder == null)
            {
                throw new NotFoundException($"Order ID not found: {id}");
            }
            _orderService.UpdateOrder(id, orderDto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder([FromRoute] int id)
        {
            _orderService.DeleteOrder(id);
            return NoContent();
        }
    }
}