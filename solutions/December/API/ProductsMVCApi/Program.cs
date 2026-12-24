using ProductsMVCApi.Repositories;
using ProductMVCApi.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});


builder.Services.AddSingleton<ProductStore>();
builder.Services.AddSingleton<IProductService, ProductService>();
var app = builder.Build();
app.MapControllers();
app.UseCors("ReactApp");
app.Run();