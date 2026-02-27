using MyWebApi.Domain.DTOs;
using MyWebApi.Domain.Model;

namespace MyWebApi.Services
{
    public interface IOrderService
    {
        public List<Order> GetOrders();
        public Order GetOrderById(int id);
        public void CreateOrder(OrderDTO orderDto);
        public void UpdateOrder(int id, OrderDTO orderDto);
        public void DeleteOrder(int id);
    }
}
