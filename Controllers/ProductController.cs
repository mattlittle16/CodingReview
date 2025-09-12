using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CodingTest.Configuration;
using CodingTest.Models;
using CodingTest.Services;
using CodingTest.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CodingTest.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private readonly EnvironmentSettings _settings;
    private readonly IValidator<AddProductRequestModel> _addProductValidator;

    public ProductController(IValidator<AddProductRequestModel> addProductValidator)
    {
        _settings = new EnvironmentSettings();
        _addProductValidator = addProductValidator;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Get()
    {
        Console.WriteLine("Getting products");
        var client = new HttpClient();
        try
        {                
            return Ok(ProductService.GetProducts(client, _settings));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.InnerException != null ? ex.InnerException.ToString() : ex.Message);
            throw ex;
        }        
    }

    [HttpPut]
    [Route("createproduct")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> CreateProuct(AddProductRequestModel requestModel)
    {
        var validatorResult = await _addProductValidator.ValidateAsync(requestModel);
        Console.WriteLine($"Creating product {requestModel}");

        var client = new HttpClient();
        try
        {                
            if (ProductService.CreateProduct(client, _settings, requestModel))
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.InnerException != null ? ex.InnerException.ToString() : ex.Message);
            throw ex;
        }        
    }

    [HttpPut("{id}")]
    public IActionResult UpdateProduct(Guid id, AddProductRequestModel requestModel)
    {
        var result = ProductRepository.Instance.UpdateProduct(id, requestModel);
        
        if (result == "Success")
        {
            return Ok("Product updated successfully");
        }
        else
        {
            return BadRequest(result); 
        }
    }

    [HttpGet("delete/{id}")]
    public IActionResult DeleteProduct(Guid id)
    {
        var result = ProductRepository.Instance.DeleteProduct(id);
        
        if (result == 1)
        {
            return Ok("Product deleted successfully");
        }
        else if (result == -1)
        {
            return Ok("Product not found");
        }
        else
        {
            return Ok("Unknown error occurred");
        }
    }
}
