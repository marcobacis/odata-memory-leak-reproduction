# odata-memory-leak-reproduction
Repo to reproduce .net odata client library memory leak on long-running jobs


## How to reproduce

Run the `ExampleODataApi` project first, then the `ODataMemoryLeak` program.
Monitor the memory usage of the `ODataMemoryLeak` program and see it rise without ever going down (even forcing GC collection).

## How to fix

In the `ODataMemoryLeak` project, `Program.cs` file, wrap the call to the OData client like this

```csharp
using (var linkedCt = CancellationTokenSource.CreateLinkedTokenSource(ct))
{
    var client = new Client(new Uri("http://localhost:5279/odata/"));
    await client.GetProducts(linkedCt.Token);
}
```

this will free the cancellation token registered callbacks on every invokation, and avoid the leak.