using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class CategoriesRepository:ICategoriesRepository
    {
        TamarStoreContext dbStore;

        public CategoriesRepository(TamarStoreContext dbStore)
        {
            this.dbStore = dbStore;
        }

        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            return await dbStore.Categories.ToListAsync();
        }
    }
}
