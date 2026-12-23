var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ProductStore>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("ReactApp");

app.MapGet("/products", async (ProductStore store, CancellationToken cancellationToken) =>
    await store.GetAllAsync(cancellationToken));

app.MapGet("/products/{id:int}", async Task<IResult> (int id,ProductStore store,CancellationToken cancellationToken) =>
{
    var product = await store.GetByIdAsync(id, cancellationToken);
    return product is null ? Results.NotFound() : Results.Ok(product);
}).WithName("GetProductById");

app.MapPost("/products", async Task<IResult>( ProductInput input, ProductStore store, CancellationToken cancellationToken) =>
{
    if (!IsValid(input, out var errors))
    {
        return Results.ValidationProblem(errors);
    }

    var product = await store.CreateAsync(input, cancellationToken);
    return Results.CreatedAtRoute("GetProductById", new { id = product.Id }, product);
});

app.MapPut("/products/{id:int}", async Task<IResult> (int id, ProductInput input,ProductStore store, CancellationToken cancellationToken) =>
{
    if (!IsValid(input, out var errors))
    {
        return Results.ValidationProblem(errors);
    }

    var product = await store.UpdateAsync(id, input, cancellationToken);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.MapDelete("/products/{id:int}", async Task<IResult> (int id,ProductStore store, CancellationToken cancellationToken) =>
{
    var removed = await store.DeleteAsync(id, cancellationToken);
    return removed ? Results.NoContent() : Results.NotFound();
});

app.Run();

static bool IsValid(ProductInput input, out Dictionary<string, string[]> errors)
{
    errors = new Dictionary<string, string[]>();

    if (string.IsNullOrWhiteSpace(input.Name))
    {
        errors["name"] = ["Name is required."];
    }

    if (input.Quantity < 0)
    {
        errors["quantity"] = ["Quantity cannot be negative."];
    }

    if (input.Price < 0)
    {
        errors["price"] = ["Price cannot be negative."];
    }

    return errors.Count == 0;
}