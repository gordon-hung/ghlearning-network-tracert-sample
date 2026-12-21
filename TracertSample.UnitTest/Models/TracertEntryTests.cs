using System.Net.NetworkInformation;

using TracertSample.Models;

namespace TracertSample.UnitTest.Models;

public class TracertEntryTests
{
	[Fact]
	public void ToString_WithHostname_ShowsHostnameAndAddress()
	{
		var entry = new TracertEntry { HopID = 2, Address = "10.0.0.1", Hostname = "router", ReplyTime = 12, ReplyStatus = IPStatus.TtlExpired };

		Assert.Equal("2 | router[10.0.0.1] | 12 ms", entry.ToString());
	}

	[Fact]
	public void ToString_WithoutHostname_ShowsAddressOnly()
	{
		var entry = new TracertEntry { HopID = 1, Address = "10.0.0.1", Hostname = string.Empty, ReplyTime = 3, ReplyStatus = IPStatus.Success };

		Assert.Equal("1 | 10.0.0.1 | 3 ms", entry.ToString());
	}

	[Fact]
	public void ToString_WhenTimedOut_ShowsTimeoutText()
	{
		var entry = new TracertEntry { HopID = 5, Address = "N/A", Hostname = string.Empty, ReplyTime = 5000, ReplyStatus = IPStatus.TimedOut };

		Assert.Equal("5 | N/A | Request Timed Out.", entry.ToString());
	}
}
