using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CodingTest.Configuration;
using CodingTest.Models;
using CodingTest.Services;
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
        using (var client = new HttpClient())
        {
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
    }

    [HttpPut]
    [Route("createproduct}")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> CreateProuct(AddProductRequestModel requestModel)
    {
        var validatorResult = await _addProductValidator.ValidateAsync(requestModel);
        if (!validatorResult.IsValid)
        {
            return BadRequest();
        }

        using (var client = new HttpClient())
        {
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
    }
}
