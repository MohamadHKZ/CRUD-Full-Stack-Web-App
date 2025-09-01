using CRUD.API;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using Services;
using System.ComponentModel.DataAnnotations;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Open", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services.AddScoped<IPeopleService, PeopleService>();
builder.Services.AddScoped<ICountriesService, CountriesService>();
builder.Services.AddDbContext<PeopleDbContext>(options => { options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")); options.EnableSensitiveDataLogging(); });
var app = builder.Build();
app.UseCors("Open");
app.MapControllers();

app.Run();
