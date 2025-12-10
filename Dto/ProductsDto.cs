using WebApplication1.Models;

namespace WebApplication1.Dto
{
    public class ProductsDto
    {
        public String Name { get; set; }
        public Boolean IsDeleted { get; set; }
        public int Price { get; set; }
    }

    public class ProductsCategoryDto
    {
        public String CaegoryName { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
    }

    public class CreateProductDto
    {
        public string Name { get; set; }
        public string price { get; set; }        
        public int CategoryId { get; set; }
    }

    public class ProductEverythingDto
    {
        public string MainCategoryName { get; set; }
        public ICollection<CategoryDto> Categories { get; set; }
    }

    public class CategoryDto
    {
        public string Name { get; set; }
        public ICollection<ProductsDto> Products { get; set; }
    }

    public class UserOrderDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public ICollection<ProductsDto> Products { get; set; }
    }
}
