using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class OrderRepository:IOrderRepository
    {
        TamarStoreContext storeContext;
        public async  Task<Order> GetOrderById(int id)
        {
            return await storeContext.Orders.FindAsync(id);
        }
        public async Task<Order> SaveOrder(Order order)
        {
            storeContext.Orders.AddAsync(order);
            await storeContext.SaveChangesAsync();
            return order;
        }
    }
}
