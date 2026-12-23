public sealed record Product(int Id, string Name, int Quantity, decimal Price);

public sealed record ProductInput(string Name, int Quantity, decimal Price);
