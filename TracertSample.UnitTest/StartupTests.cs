using System.Net;
using System.Net.NetworkInformation;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TracertSample.Services;

namespace TracertSample.UnitTest;

public class StartupTests
{
	[Fact]
	public async Task Healthz_ReturnsHealthy()
	{
		await using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		Assert.Equal("Healthy", await client.GetStringAsync("/healthz"));
	}

	[Fact]
	public async Task Swagger_DescribesTheEndpoint()
	{
		await using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		var document = await client.GetStringAsync("/swagger/v1/swagger.json");

		Assert.Contains("/api/Tracert/{domain}", document, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public async Task Tracert_UsesTheRegisteredServicesAndWritesEnumsAsText()
	{
		var target = IPAddress.Parse("192.0.2.1");
		var resolver = Substitute.For<IDnsResolver>();
		resolver.GetHostAddressesAsync("example.test", Arg.Any<CancellationToken>()).Returns([target]);
		resolver.GetHostNameAsync(target, Arg.Any<CancellationToken>()).Returns("example.test");
		var sender = Substitute.For<ITracePingSender>();
		sender.SendAsync(target, 1, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
			.Returns(new TraceHopReply(target, IPStatus.Success));
		await using var factory = new IsolatedAppFactory(services => services
			.AddSingleton(resolver)
			.AddSingleton(sender));
		using var client = factory.CreateClient();

		using var document = JsonDocument.Parse(await client.GetStringAsync("/api/tracert/example.test"));

		var hop = Assert.Single(document.RootElement.EnumerateArray());
		Assert.Equal("192.0.2.1", hop.GetProperty("address").GetString());
		Assert.Equal("Success", hop.GetProperty("replyStatus").GetString());
	}

	[Fact]
	public async Task Services_ResolveToTheRealImplementations()
	{
		await using var factory = new IsolatedAppFactory();
		using var scope = factory.Services.CreateScope();

		Assert.IsType<TracePingSender>(scope.ServiceProvider.GetRequiredService<ITracePingSender>());
		Assert.IsType<HostDnsResolver>(scope.ServiceProvider.GetRequiredService<IDnsResolver>());
	}
}
