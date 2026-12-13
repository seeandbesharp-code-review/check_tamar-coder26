using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public interface IProductService
    {
        public Task<IEnumerable<Product>> GetAllProducts();
        public Task<List<Product> > getProducts(int position, int skip, string? desc,
        int? maxPrice, int? minPrice, int?[] categoryIds);
    }
}
