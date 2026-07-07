using Microsoft.OData.Client;

namespace ODataMemoryLeak;

public sealed class Client : DataServiceContext
{
    private DataServiceQuery<ProductDto> _products => CreateQuery<ProductDto>("Products"); 
    
    public Client(Uri serviceRoot) : base(serviceRoot)
    {
        Format.UseJson();
        MergeOption = MergeOption.NoTracking;
    }
        
    public async Task<List<ProductDto>> GetProducts(CancellationToken cancellationToken)
    {
        var rng = new Random();
        var ids = string.Join(",", Enumerable.Range(1, 100).Select(x => rng.Next(1, 100).ToString()));
        return (await _products.AddQueryOption("$filter", $"id in ({ids})").GetAllPagesAsync(cancellationToken)).ToList();
    }
}
