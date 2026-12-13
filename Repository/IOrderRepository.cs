using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public interface IOrderRepository
    {
        public Task<Order> GetOrderById(int id);
        public  Task<Order> SaveOrder(Order order);

        }
}
