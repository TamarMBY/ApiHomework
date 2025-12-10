using WebApplication1.Dto;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class ProductService
    {
        private readonly ProductRepository repository = new();

       

        public List<ProductsDto> GetAllProducts()
        {
            return repository.GetAllProducts();
        }

        public Product AddProduct(Product product)
        {
            return repository.AddProduct(product);
        }
        public List<Product> AddProducts(List<Product> products)
        {
            return repository.AddProducts(products);
        }

        public List<Product> GetProductByCategory(int categoryId)
        {
            return repository.GetProductByCategory(categoryId);
        }

        public List<ProductsDto> GetProductSort()
        {
            return repository.GetProductSort();
        }

        public List<CategoryDto> GetProductsWhithCategoies()
        {
            return repository.GetProductsWhithCategoies();
        }

        public List<UserOrderDto> GetOrderByUser(int userId)
        {
            return repository.GetOrderByUser(userId);
        }

        public Product DeleteProduct(int productId)
        {
            return repository.DeleteProduct(productId);
        }
        public List<ProductEverythingDto> GetEvrything()
        {
            return repository.GetEvrything();
        }


    }
}
