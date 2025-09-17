using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CodingTest.Configuration;
using CodingTest.Models;
using CodingTest.Repositories;

namespace CodingTest.Services
{
    public class ProductService
    {
        private static ProductService _instance = new ProductService();

        public static ProductService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new ProductService();
                return _instance;
            }
            set
            {
                _instance = value;
            }
        }

        /// <summary>
        /// Get all products from both the database and the external API
        /// </summary>
        /// <param name="client"></param>
        /// <param name="settings"></param>
        /// <returns></returns>
        public static IList<ProductResponseModel> GetProducts(HttpClient client, EnvironmentSettings settings)
        {
            Console.WriteLine("Service: Checking local repository first...");
            var localProducts = ProductRepository.Instance.GetAllProducts();
            var apiProducts = new List<ProductResponseModel>();

            Console.WriteLine("Service: No local products, calling external API");

            try
            {
                client.Timeout = TimeSpan.FromSeconds(1);
                var request = new HttpRequestMessage(HttpMethod.Get, $"{settings.ProductApiUrl}/products");
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", settings.ProductApiKey);

                var response = client.SendAsync(request).GetAwaiter().GetResult();
                apiProducts = (List<ProductResponseModel>)JsonSerializer.Deserialize<IList<ProductResponseModel>>(response.Content.ReadAsStringAsync().Result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException != null ? ex.InnerException.ToString() : ex.Message);
            }
            return apiProducts.Concat(localProducts).ToList();
        }

        /// <summary>
        /// Create a product in both the local database and the external API
        /// </summary>
        /// <param name="client"></param>
        /// <param name="settings"></param>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public static bool CreateProduct(HttpClient client, EnvironmentSettings settings, AddProductRequestModel requestModel)
        {
            Console.WriteLine("Service: Adding to local repository first...");
            var localResult = ProductRepository.Instance.AddProduct(requestModel);

            Console.WriteLine("Service: Now adding to external API...");

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, $"{settings.ProductApiUrl}/addproduct");
                request.Content = new StringContent(JsonSerializer.Serialize(settings), Encoding.UTF8, "application/json");
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", settings.ProductApiKey);
                client.Timeout = TimeSpan.FromSeconds(1);
                var response = client.SendAsync(request).Result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException != null ? ex.InnerException.ToString() : ex.Message);
            }
            Console.WriteLine($"Adding product {requestModel}");

            return true;
        }

        /// <summary>
        /// Update a product in both the local database and the external API
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestModel"></param>
        /// <param name="settings"></param>
        /// <param name="client"></param>
        public static void UpdateProduct(Guid id, AddProductRequestModel requestModel, EnvironmentSettings settings, HttpClient client)
        {
            ProductRepository.Instance.UpdateProduct(id, requestModel);
            Console.WriteLine($"Service: Update product");

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, $"{settings.ProductApiUrl}/updateproduct");
                request.Content = new StringContent(JsonSerializer.Serialize(settings), Encoding.UTF8, "application/json");
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", settings.ProductApiKey);
                client.Timeout = TimeSpan.FromSeconds(1);
                var response = client.SendAsync(request).Result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException != null ? ex.InnerException.ToString() : ex.Message);
            }
            Console.WriteLine($"updating product {requestModel}");
        }
        
        /// <summary>
        /// Update a product in both the local database and the external API
        /// </summary>
        /// <param name="id"></param>
        /// <param name="settings"></param>
        /// <param name="client"></param>
        public static void DeleteProduct(Guid id, EnvironmentSettings settings, HttpClient client)
        {
            ProductRepository.Instance.DeleteProduct(id);
            Console.WriteLine($"Service: Delete product");

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, $"{settings.ProductApiUrl}/deleteproduct");
                request.Content = new StringContent(JsonSerializer.Serialize(settings), Encoding.UTF8, "application/json");
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", settings.ProductApiKey);
                client.Timeout = TimeSpan.FromSeconds(1);
                var response = client.SendAsync(request).Result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException != null ? ex.InnerException.ToString() : ex.Message);
            }
            Console.WriteLine($"deleting product {id}");
        }
    }
}