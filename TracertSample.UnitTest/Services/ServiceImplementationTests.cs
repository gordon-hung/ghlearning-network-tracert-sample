using System.Net;
using System.Net.NetworkInformation;

using TracertSample.Services;

namespace TracertSample.UnitTest.Services;

public class ServiceImplementationTests
{
	[Fact]
	public async Task DnsResolver_ResolvesLocalhost()
	{
		var addresses = await new HostDnsResolver().GetHostAddressesAsync("localhost", CancellationToken.None);

		Assert.Contains(addresses, IPAddress.IsLoopback);
	}

	[Fact]
	public async Task DnsResolver_ResolvesLoopbackHostName()
	{
		var hostName = await new HostDnsResolver().GetHostNameAsync(IPAddress.Loopback, CancellationToken.None);

		Assert.False(string.IsNullOrEmpty(hostName));
	}

	[Fact]
	public async Task TracePingSender_ToLoopback_ReturnsSuccess()
	{
		using var ping = new Ping();

		var reply = await new TracePingSender(ping).SendAsync(IPAddress.Loopback, ttl: 64, TimeSpan.FromSeconds(5), CancellationToken.None);

		Assert.Equal(IPStatus.Success, reply.Status);
	}
}
