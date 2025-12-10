using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using WebApplication1.Data;
using WebApplication1.Dto;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class ProductRepository
    {

        StoreContext context = StoreContextFactory.CreateContext();


        public List<ProductsDto> GetAllProducts()
        {
            return context.Products
                .Select(p => new ProductsDto
                {
                    Name = p.Name,
                    Price = p.Price
                }).ToList();
        }
        public Product AddProduct (Product product)
        {
            context.Products.Add(product);
            context.SaveChanges();

            return product;
        }
        public List<Product> AddProducts(List<Product> products)
        {
            context.Products.AddRange(products);
            context.SaveChanges();

            return products;
        }
        public List<Product> GetProductByCategory(int categoryId)
        {
            //var products = context.Products
            //    .Where(pc => pc.CategoryId == categoryId && pc.IsDeleted == false)
            //    .Select(p => new ProductsDto
            //    {
            //       Name = p.Name,
            //       Price = p.Price
            //    }).ToList();
            //return products;
            return context.Products
                .FromSqlInterpolated($"EXEC getProductsByCtegoryPro @categoryId = {categoryId}")
                .ToList();
        }

        public List<ProductsDto> GetProductSort()
        {
            var products = context.Products
                .OrderBy(pc => pc.CategoryId)
                .Where(pc => pc.IsDeleted == false)
                .Select(p => new ProductsDto
                {
                    Name = p.Name,
                    Price = p.Price
                }).ToList();

            return products;
        }

        public List<CategoryDto> GetProductsWhithCategoies()
        {
            var products = context.Categories
                .Select(c => new CategoryDto
                {
                    Name = c.Name,
                    Products = c.Products
                    .Select(p => new ProductsDto
                    {
                        Name = p.Name,
                        Price = p.Price
                    }).ToList()
                }).ToList();
            return products;
        }

        public List<UserOrderDto> GetOrderByUser(int userId)
        {
            return context.Users
                .Where(us => us.Id == userId)
                .Select(u => new UserOrderDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Products = u.Products
                    .Where(p => p.IsDeleted == false)
                    .Select(p => new ProductsDto
                    {
                        Name = p.Name,
                        Price =p.Price
                    }).ToList()
                }).ToList(); 
     
        }

        public Product DeleteProduct(int productId)
        {
            var product = context.Products.FirstOrDefault
                (p => p.Id == productId);
            product.IsDeleted = true;
            context.SaveChanges();

            return product;
        }

        public List<ProductEverythingDto> GetEvrything()
        {
            return context.MainCategories
                .Select(mc => new ProductEverythingDto
                {
                    MainCategoryName = mc.Name,
                    Categories = mc.Categories
                      .Select(c => new CategoryDto
                      {
                          Name = c.Name,
                          Products = c.Products
                            .Where(p => p.IsDeleted == false)
                            .Select(p => new ProductsDto
                            {
                                Name = p.Name,
                                Price = p.Price
                            }).ToList()
                      }).ToList()
                }).ToList();
        }
    }
}
