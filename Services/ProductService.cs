using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CodingTest.Configuration;
using CodingTest.Models;

namespace CodingTest.Services
{
    public class ProductService
    {
        protected static ProductService _instance = new ProductService();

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

        public static IList<ProductResponseModel> GetProducts(HttpClient client, EnvironmentSettings settings)
        {
            return Instance.GetProductsInternal(client, settings);
        }

        private IList<ProductResponseModel> GetProductsInternal(HttpClient client, EnvironmentSettings settings)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{settings.ProductApiUrl}/products");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", settings.ProductApiKey);

            var response = client.SendAsync(request).GetAwaiter().GetResult();
            var products = JsonSerializer.Deserialize<IList<ProductResponseModel>>(response.Content.ReadAsStringAsync().GetAwaiter().GetResult());

            return products;
        }

        public static bool CreateProduct(HttpClient client, EnvironmentSettings settings, AddProductRequestModel requestModel)
        {
            return Instance.CreateProductInternal(client, settings, requestModel);
        }

        private bool CreateProductInternal(HttpClient client, EnvironmentSettings settings, AddProductRequestModel requestModel)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{settings.ProductApiUrl}/addproduct");
            request.Content = new StringContent(JsonSerializer.Serialize(settings), Encoding.UTF8, "application/json");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", settings.ProductApiKey);

            Console.WriteLine($"Adding product {requestModel}");

            var response = client.SendAsync(request).GetAwaiter().GetResult();
            return response.IsSuccessStatusCode;
        }
    }
}