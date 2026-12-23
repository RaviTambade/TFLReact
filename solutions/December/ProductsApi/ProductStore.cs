using System.Text.Json;

public sealed class ProductStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public ProductStore(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "products.json");
    }

    public async Task<List<Product>> GetAllAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return await ReadAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var products = await ReadAsync(cancellationToken);
            return products.Find(product => product.Id == id);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Product> CreateAsync(ProductInput input, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var products = await ReadAsync(cancellationToken);
            var id = products.Count == 0 ? 1 : products.Max(product => product.Id) + 1;
            var product = new Product(id, input.Name.Trim(), input.Quantity, input.Price);

            products.Add(product);
            await WriteAsync(products, cancellationToken);
            return product;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Product?> UpdateAsync(int id, ProductInput input, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var products = await ReadAsync(cancellationToken);
            var index = products.FindIndex(product => product.Id == id);
            if (index == -1)
            {
                return null;
            }

            var updatedProduct = new Product(id, input.Name.Trim(), input.Quantity, input.Price);
            products[index] = updatedProduct;
            await WriteAsync(products, cancellationToken);
            return updatedProduct;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var products = await ReadAsync(cancellationToken);
            var removed = products.RemoveAll(product => product.Id == id) > 0;
            if (removed)
            {
                await WriteAsync(products, cancellationToken);
            }

            return removed;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<Product>> ReadAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<Product>>(stream, JsonOptions, cancellationToken)
            ?? [];
    }

    private async Task WriteAsync(List<Product> products, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(products, JsonOptions);
        await File.WriteAllTextAsync(_filePath, json, cancellationToken);
    }
}
