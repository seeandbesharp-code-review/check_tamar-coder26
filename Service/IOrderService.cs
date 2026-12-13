using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public interface IOrderService
    {
        public Task<Order> GetOrderById(int id);
        public Task<Order> SaveOrder( Order order);

    }
}
