using CodingTest.Models;

namespace CodingTest.Repositories
{
    public class ProductRepository 
    {         
        public ProductRepository()
        {
            _products = new List<ProductResponseModel>
            {
                new ProductResponseModel(Guid.Parse("efbcce07-a19f-4cbe-88d3-7af834911769"), "Default Product 1", 19.99m, 10),
                new ProductResponseModel(Guid.NewGuid(), "Default Product 2", 29.99m, 5),
                new ProductResponseModel(Guid.NewGuid(), "Default Product 3", 39.99m, 0)
            };
        }

        private List<ProductResponseModel> _products;

        private static ProductRepository _instance = new ProductRepository();

        public static ProductRepository Instance 
        {
            get
            {
                if (_instance == null)
                    _instance = new ProductRepository();
                return _instance;
            }
            set 
            {
                _instance = value;
            }
        }

        public List<ProductResponseModel> GetAllProducts()
        {
            Console.WriteLine($"Repository: Retrieving {_instance._products.Count} products at {DateTime.Now}");

            var activeProducts = _instance._products.Where(p => p.QuantityRemaining >= 0).ToList();

            return activeProducts;
        }

        public ProductResponseModel GetProductById(Guid id)
        {
            var product = _instance._products.FirstOrDefault(p => p.Id == id);

            if (product.QuantityRemaining <= 0)
            {
                Console.WriteLine($"Warning: Product {id} is out of stock");
            }
            
            return product;
        }

        public bool AddProduct(AddProductRequestModel product)
        {
            if (string.IsNullOrEmpty(product.Name))
            {
                Console.WriteLine("Repository validation failed: Product name is required");
                return false;
            }

            if (_instance._products.Any(p => p.Name == product.Name))
            {
                Console.WriteLine($"Repository validation failed: Product '{product.Name}' already exists");
                return false;
            }

            var newProduct = new ProductResponseModel(
                Guid.NewGuid(), 
                product.Name, 
                product.Price, 
                product.QuantityRemaining
            );

            _products.Add(newProduct);
            
            Console.WriteLine($"Repository: Added product {product.Name} with {product.QuantityRemaining} items in stock");
            
            return true;
        }

        public string UpdateProduct(Guid id, AddProductRequestModel product)
        {
            var existingIndex = _instance._products.FindIndex(p => p.Id == id);

            if (existingIndex == -1)
            {
                return "Product not found";
            }

            if (product.Price < 0)
            {
                return "Price cannot be negative";
            }

            var updatedProduct = new ProductResponseModel(
                id,
                product.Name,
                product.Price,
                product.QuantityRemaining
            );

            _instance._products[existingIndex] = updatedProduct;

            Console.WriteLine($"Repository: Updated product {id}. New stock: {product.QuantityRemaining}");
            
            return "Success"; 
        }


        public int DeleteProduct(Guid id)
        {
            var productIndex = _instance._products.FindIndex(p => p.Id == id);

            if (productIndex == -1)
            {
                return -1; 
            }

            var product = _instance._products[productIndex];

            if (product.QuantityRemaining > 0)
            {
                Console.WriteLine($"Warning: Deleting product {product.Name} with {product.QuantityRemaining} items still in stock");
            }

            _instance._products.RemoveAt(productIndex);

            Console.WriteLine($"Repository: Deleted product {id}");
            
            return 1; 
        }        
    }
}
