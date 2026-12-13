using Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Repository;

namespace Service
{
    public class ProductService:IProductService
    {
        IProductRepository productRepository;

        public ProductService(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return await productRepository.GetAllProducts();
        }
        public async Task<List<Product> > getProducts(int position, int skip, string? desc,
        int? maxPrice, int? minPrice, int?[] categoryIds)
        {
            return await productRepository.getProducts(position,skip,desc,maxPrice,minPrice,categoryIds);
        }
    }
}
