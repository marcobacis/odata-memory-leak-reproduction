using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace ExampleODataApi;

    public class ProductsController : ODataController
    {
        private const int DefaultPageSize = 100;
        private const int MaxPageSize = 100;

        private const int FakeTotalCount = 1000;

        [HttpGet]
        public IActionResult Get(ODataQueryOptions<ProductDto> queryOptions)
        {
            int top = queryOptions.Top?.Value ?? DefaultPageSize;
            top = Math.Clamp(top, 1, MaxPageSize);

            int skip = queryOptions.Skip?.Value ?? 0;
            skip = Math.Max(skip, 0);

            var items = GenerateFakeProducts(skip, top);

            int nextSkip = skip + top;

            Uri? nextLink = nextSkip < FakeTotalCount
                ? BuildNextLink(Request, top, nextSkip)
                : null;

            var page = new PageResult<ProductDto>(
                items,
                nextLink,
                count: FakeTotalCount);

            return Ok(page);
        }

        [EnableQuery]
        [HttpGet]
        public IActionResult Get(int key)
        {
            var product = GenerateFakeProducts(0, FakeTotalCount)
                .FirstOrDefault(p => p.Id == key);

            if (product is null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        private static List<ProductDto> GenerateFakeProducts(int skip, int top)
        {
            var categories = new[] { "Electronics", "Books", "Toys", "Home", "Garden" };
            var baseDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

            var result = new List<ProductDto>(top);

            for (int i = 0; i < top; i++)
            {
                int id = skip + i + 1;

                result.Add(new ProductDto
                {
                    Id = id,
                    Name = $"Fake Product {id}",
                    Category = categories[id % categories.Length],
                    Price = 9.99m + (id % 20),
                    CreatedAt = baseDate.AddDays(id)
                });
            }

            return result;
        }

        private static Uri BuildNextLink(HttpRequest request, int top, int skip)
        {
            var baseUri = $"{request.Scheme}://{request.Host}{request.PathBase}{request.Path}";

            var queryParams = new List<string>
            {
                $"$top={top}",
                $"$skip={skip}"
            };

            foreach (var kvp in request.Query)
            {
                if (kvp.Key is "$top" or "$skip")
                {
                    continue;
                }

                queryParams.Add($"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value.ToString())}");
            }

            var queryString = string.Join("&", queryParams);
            return new Uri($"{baseUri}?{queryString}");
        }
    }
