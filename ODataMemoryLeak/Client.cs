using Microsoft.OData.Client;

namespace ODataMemoryLeak;

public sealed class Client : DataServiceContext
{
    private DataServiceQuery<ProductDto> Products => CreateQuery<ProductDto>("Products"); 
    
    public Client(Uri serviceRoot) : base(serviceRoot)
    {
        Format.UseJson();
        MergeOption = MergeOption.NoTracking;
    }
        
    public async Task<List<ProductDto>> GetProducts(CancellationToken cancellationToken)
    {
        return (await Products.GetAllPagesAsync(cancellationToken)).ToList();
    }
}
