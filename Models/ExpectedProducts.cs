namespace DummyJson.ApiTests.Models;

public sealed class ExpectedProducts
{
    public ExpectedProduct Iphone13Pro { get; set; } = new();
    public ExpectedProduct FifteenthProduct { get; set; } = new();
}

public sealed class ExpectedProduct
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
}