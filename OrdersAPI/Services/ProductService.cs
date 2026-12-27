using OrdersAPI.Data;
using OrdersAPI.Models.Domain;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public List<Product> GetProducts(int page, int pageSize,decimal? minPrice = null,string? sortBy = null)
        {
            var query = _context.Products.AsQueryable();

            //filter
            if (minPrice.HasValue)
            {
                query = query.Where(item => item.Price > minPrice.Value);
            }

            //sort
            if(sortBy != null)
            {
                var sortString = sortBy.ToLower();

                switch (sortString)
                {
                    case "price_asc":
                        query = query.OrderBy(item => item.Price);
                        break;

                    case "price_desc":
                        query = query.OrderByDescending(item => item.Price);
                        break;
                }
            }

            //page
            query = query.Skip((page - 1) * pageSize)
                .Take(pageSize);


            var products = query.ToList();

            return products;
        }


        public Product? GetProduct(int id)
        {
            if(id <= 0)
            {
                throw new ArgumentException("Invalid Product Id");
            }

            var product = _context.Products.FirstOrDefault(item => item.Id == id);
            return product;
        }

    }
}
