using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public interface ICategoriesRepository
    {
        public  Task<IEnumerable<Category>> GetAllCategories();
    }
}
