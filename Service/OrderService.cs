using Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;
using Repository;

namespace Service
{
    public class OrderService:IOrderService
    {
        IOrderRepository orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            this.orderRepository = orderRepository;
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await orderRepository.GetOrderById(id);
        }
        public async Task<Order> SaveOrder( Order order)
        {
            return await orderRepository.SaveOrder(order);
        }
    }
}
