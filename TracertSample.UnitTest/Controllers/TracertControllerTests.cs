using System.Net;
using System.Net.NetworkInformation;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using NSubstitute;

using TracertSample.Controllers;
using TracertSample.Models;
using TracertSample.Services;

namespace TracertSample.UnitTest.Controllers;

public class TracertControllerTests
{
	private static readonly IPAddress Target = IPAddress.Parse("10.0.0.9");

	private static TracertController CreateController() => new()
	{
		ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
	};

	private static IDnsResolver CreateResolver(params IPAddress[] addresses)
	{
		var resolver = Substitute.For<IDnsResolver>();
		resolver.GetHostAddressesAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(addresses);
		resolver.GetHostNameAsync(Arg.Any<IPAddress>(), Arg.Any<CancellationToken>()).Returns((string?)null);
		return resolver;
	}

	private static async Task<List<TracertEntry>> ToListAsync(IAsyncEnumerable<TracertEntry> source)
	{
		var list = new List<TracertEntry>();
		await foreach (var item in source)
		{
			list.Add(item);
		}
		return list;
	}

	[Fact]
	public async Task GetTracertAsync_StopsWhenDestinationReplies()
	{
		var resolver = CreateResolver(Target);
		resolver.GetHostNameAsync(IPAddress.Parse("192.168.1.1"), Arg.Any<CancellationToken>()).Returns("router.local");
		var pingSender = Substitute.For<ITracePingSender>();
		pingSender.SendAsync(Target, 1, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
			.Returns(new TraceHopReply(IPAddress.Parse("192.168.1.1"), IPStatus.TtlExpired));
		pingSender.SendAsync(Target, 2, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
			.Returns(new TraceHopReply(null, IPStatus.TimedOut));
		pingSender.SendAsync(Target, 3, Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
			.Returns(new TraceHopReply(Target, IPStatus.Success));

		var hops = await ToListAsync(CreateController().GetTracertAsync(resolver, pingSender, "example.com", maxHops: 30));

		Assert.Equal([1, 2, 3], hops.Select(h => h.HopID));
		Assert.Equal(["192.168.1.1", "N/A", "10.0.0.9"], hops.Select(h => h.Address));
		Assert.Equal(["router.local", string.Empty, string.Empty], hops.Select(h => h.Hostname));
		Assert.Equal([IPStatus.TtlExpired, IPStatus.TimedOut, IPStatus.Success], hops.Select(h => h.ReplyStatus));
	}

	[Fact]
	public async Task GetTracertAsync_StopsAtMaxHops()
	{
		var resolver = CreateResolver(Target);
		var pingSender = Substitute.For<ITracePingSender>();
		pingSender.SendAsync(Arg.Any<IPAddress>(), Arg.Any<int>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
			.Returns(new TraceHopReply(null, IPStatus.TimedOut));

		var hops = await ToListAsync(CreateController().GetTracertAsync(resolver, pingSender, "example.com", maxHops: 4));

		Assert.Equal([1, 2, 3, 4], hops.Select(h => h.HopID));
		await pingSender.Received(4).SendAsync(Target, Arg.Any<int>(), TimeSpan.FromSeconds(5), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetTracertAsync_WhenDomainCannotBeResolved_ThrowsArgumentException()
	{
		var resolver = CreateResolver();
		var pingSender = Substitute.For<ITracePingSender>();

		var exception = await Assert.ThrowsAsync<ArgumentException>(
			() => ToListAsync(CreateController().GetTracertAsync(resolver, pingSender, "missing.example")));

		Assert.Equal("missing.example is not a valid IP address.", exception.Message);
	}
}
