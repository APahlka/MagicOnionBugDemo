
using Grpc.Net.Client;
using MagicOnion.Client;
using MagicOnionBugDemo.Shared;

// Connect to the server using gRPC channel.
var channel = GrpcChannel.ForAddress("https://localhost:5001");

// Create a proxy to call the server transparently.
var client = MagicOnionClient.Create<IAddService>(channel);

// Call the server-side method using the proxy.
for (int i = 0; i < 1000; i++)
{
    var result = await client.AddAsync(null);
    Console.WriteLine($"{i} - Result: {result}");
    await Task.Delay(100);
}
