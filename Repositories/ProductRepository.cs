using CodingTest.Data;
using CodingTest.Entities;
using CodingTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CodingTest.Repositories
{
    public class ProductRepository
    {
        private readonly ProductDbContext _context;

        private ProductRepository()
        {
            var options = new DbContextOptionsBuilder<ProductDbContext>()
                .UseInMemoryDatabase("ProductDb")
                .Options;
            _context = new ProductDbContext(options);
            _context.Database.EnsureCreated();
        }

        private ProductRepository(ProductDbContext context)
        {
            _context = context;
        }

        private static ProductRepository _instance = new ProductRepository();

        public static ProductRepository Instance 
        {
            get
            {
                if (_instance == null)
                {
                    var context = new ProductDbContext(new DbContextOptionsBuilder<ProductDbContext>()
                        .UseInMemoryDatabase("ProductDb")
                        .Options);
                    _instance = new ProductRepository(context);
                    context.Database.EnsureCreated();
                }
                    
                return _instance;
            }
            set 
            {
                _instance = value;
            }
        }

        public List<ProductResponseModel> GetAllProducts()
        {
            Console.WriteLine($"Repository: Retrieving products at {DateTime.Now}");

            var activeProducts = _context.Products
                .ToList()
                .Where(p => p.QuantityRemaining >= 0)
                .ToList()
                .Select(p => new ProductResponseModel(p.Id, p.Name, p.Price, p.QuantityRemaining))
                .ToList();

            Console.WriteLine($"Repository: Retrieved {activeProducts.Count} products");

            return activeProducts;
        }
        
        public bool AddProduct(AddProductRequestModel product)
        {
            //validate product
            if (string.IsNullOrEmpty(product.Name))
            {
                Console.WriteLine("Repository validation failed: Product name is required");
                return false;
            }

            if (_context.Products.Any(p => p.Name == product.Name))
            {
                Console.WriteLine($"Repository validation failed: Product '{product.Name}' already exists");
                return false;
            }

            var newProduct = new Product
            {
                Id = Guid.NewGuid(),
                Name = product.Name,
                Price = product.Price,
                QuantityRemaining = product.QuantityRemaining
            };

            _context.Products.Add(newProduct);
            _context.SaveChanges();
            
            Console.WriteLine($"Repository: Added product {product.Name} with {product.QuantityRemaining} items in stock");
            
            return true;
        }

        public void UpdateProduct(Guid id, AddProductRequestModel product)
        {
            var existingProduct = _context.Products.ToList().Where(x => x.Id == id).SingleOrDefault();

            if (existingProduct == null)
            {
                return;
            }

            if (product.Price < 0)
            {
                return; 
            }

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.QuantityRemaining = product.QuantityRemaining;

            _context.SaveChanges();

            Console.WriteLine($"Repository: Updated product {id}. New stock: {product.QuantityRemaining}");
        }

        public void DeleteProduct(Guid id)
        {
            var product = _context.Products.ToList().Where(x => x.Id == id).SingleOrDefault();

            if (product?.QuantityRemaining > 0)
            {
                Console.WriteLine($"Warning: Deleting product {product.Name} with {product.QuantityRemaining} items still in stock");
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            Console.WriteLine($"Repository: Deleted product {id}");
        }        
    }
}
