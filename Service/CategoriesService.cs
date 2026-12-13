using Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public  class CategoriesService:ICategoriesService
    {
        ICategoriesRepository categoriesRepository;

        public CategoriesService(ICategoriesRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }

        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            return await categoriesRepository.GetAllCategories();
        }
    }
}
