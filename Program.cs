using CodingTest.Configuration;
using CodingTest.Data;
using CodingTest.Models;
using CodingTest.Repositories;
using CodingTest.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers(); // Poor practice: Added controllers but should have been there from start
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddSingleton<EnvironmentSettings>();
builder.Services.AddScoped<IValidator<AddProductRequestModel>, AddProductRequestValidator>();

var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI();
app.UseDeveloperExceptionPage();

app.UseHttpsRedirection();
app.MapControllers(); 
app.Run();