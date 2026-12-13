using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class ProductRepository : IProductRepository
    {
        TamarStoreContext storeContext;

        public ProductRepository(TamarStoreContext storeContext)
        {
            this.storeContext = storeContext;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return await storeContext.Products.ToListAsync();
        }
        public async Task<List<Product>> getProducts(int position, int skip, string? desc,
            int? maxPrice, int? minPrice, int?[] categoryIds)
        {

            var query = storeContext.Products.Where(product =>
           (desc == null ? (true) : (product.Descreption.Contains(desc)))
           && ((minPrice == null) ? (true) : (product.Price >= minPrice))
          && ((maxPrice == null) ? (true) : (product.Price <= maxPrice))
           && ((categoryIds.Length == 0) ? (true) : (categoryIds.Contains(product.CategoryId)))).OrderBy(product => product.Price);

            Console.WriteLine(query.ToQueryString());
            List<Product> products = await query.Skip((position - 1) * skip)
            .Take(skip).Include(product => product.CategoryId/*אמור להיות רק קטגוריה בלי ID*/).ToListAsync();
            var total = await query.CountAsync();
            return products;


            }
        }
}
