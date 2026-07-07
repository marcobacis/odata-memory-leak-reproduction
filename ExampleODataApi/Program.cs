using ExampleODataApi;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.ModelBuilder;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddOData(options =>
{
    var modelBuilder = new ODataConventionModelBuilder();
    modelBuilder.EntitySet<ProductDto>("Products");

    options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(50)
        .AddRouteComponents("odata", modelBuilder.GetEdmModel());
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();

await app.RunAsync();