using TomadaStore.SaleApi.Data;
using TomadaStore.SaleApi.Repositories;
using TomadaStore.SaleApi.Repositories.Interfaces;
using TomadaStore.SaleApi.Services;
using TomadaStore.SaleApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDB"));

builder.Services.AddSingleton<ConnectionDB>();

builder.Services.AddSingleton<ISaleRepository, SaleRepository>();
builder.Services.AddSingleton<ISaleService, SaleService>();


builder.Services.AddHttpClient("customerClient", client => client.BaseAddress = new Uri("https://localhost:5001/api/v1/customer/"));
builder.Services.AddHttpClient("productClient", client => client.BaseAddress = new Uri("https://localhost:6001/api/v1/Product/"));


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
