
using ODataMemoryLeak;

var ct = new CancellationTokenSource().Token;

for (var i = 0; i < 100000; i++)
{
    var client = new Client(new Uri("http://localhost:5279/odata/"));
    await client.GetProducts(ct);

    if (i % 500 == 0)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Console.WriteLine($"Iteration {i} done. GC memory: {GC.GetTotalMemory(false) / 1024} KB");
    }
}

Console.WriteLine("Do the dump now!");

Thread.Sleep(100000);