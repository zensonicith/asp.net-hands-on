using MyWebApi.Domain.DTOs;
using MyWebApi.Domain.Model;
using MyWebApi.Exceptions.CustomExceptions;

namespace MyWebApi.Services
{
    public class OrderServiceImpl : IOrderService
    {
        private readonly List<Order> _orders = new()
        {
                new Order { Id = 1, ProductId = 1, Quantity = 2 },
                new Order { Id = 2, ProductId = 2, Quantity = 3 },
                new Order { Id = 3, ProductId = 3, Quantity = 4 }
        };
        public List<Order> GetOrders()
        {
            return _orders;
        }
        public Order GetOrderById(int id)
        {
            return _orders.First(o => o.Id == id) ?? throw new NotFoundException("Order not found!");
        }
        public void CreateOrder(OrderDTO orderDto)
        {
            _orders.Add(new Order
            {
                Id = orderDto.OrderId,
                ProductId = orderDto.ProductId,
                Quantity = orderDto.Quantity
            });
        }
        public void UpdateOrder(int id, OrderDTO orderDto)
        {
            var existingOrder = GetOrderById(id);
            if (existingOrder != null)
            {
                existingOrder.ProductId = orderDto.ProductId;
                existingOrder.Quantity = orderDto.Quantity;
            }
        }
        public void DeleteOrder(int id)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                _orders.Remove(order);
            }
        }
    }
}
