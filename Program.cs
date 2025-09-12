using CodingTest.Configuration;
using CodingTest.Models;
using CodingTest.Validators;
using FluentValidation;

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
app.MapControllers(); // Poor practice: Added controller mapping
app.Run();