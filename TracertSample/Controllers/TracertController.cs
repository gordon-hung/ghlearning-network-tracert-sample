using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;

using Microsoft.AspNetCore.Mvc;

using TracertSample.Models;
using TracertSample.Services;

namespace TracertSample.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TracertController : ControllerBase
{
	/// <summary>
	/// Gets the tracert asynchronous.
	/// </summary>
	/// <param name="dnsResolver">The DNS resolver.</param>
	/// <param name="pingSender">The ping sender.</param>
	/// <param name="domain">The domain.</param>
	/// <param name="maxHops">The maximum hops.</param>
	/// <returns></returns>
	/// <exception cref="System.ArgumentException"></exception>
	[HttpGet("{domain}")]
	public async IAsyncEnumerable<TracertEntry> GetTracertAsync(
		[FromServices] IDnsResolver dnsResolver,
		[FromServices] ITracePingSender pingSender,
		string domain = "google.com",
		[FromQuery] int maxHops = 30)
	{
		var addresses = await dnsResolver.GetHostAddressesAsync(domain, HttpContext.RequestAborted).ConfigureAwait(false);
		var ipAddress = (addresses.FirstOrDefault()?.ToString())
			?? throw new ArgumentException(string.Format("{0} is not a valid IP address.", domain));

		// Ensure that the argument address is valid.
		if (!IPAddress.TryParse(ipAddress, out IPAddress? address))
			throw new ArgumentException(string.Format("{0} is not a valid IP address.", ipAddress));

		var ttl = 1;
		Stopwatch pingReplyTime = new Stopwatch();
		TraceHopReply reply;
		do
		{
			pingReplyTime.Start();
			reply = await pingSender.SendAsync(address, ttl, timeout: TimeSpan.FromSeconds(5), cancellationToken: HttpContext.RequestAborted).ConfigureAwait(false);
			pingReplyTime.Stop();

			string hostname = string.Empty;
			if (reply.Address != null && reply.Address.ToString() != IPAddress.Any.ToString() && reply.Address.ToString() != IPAddress.IPv6Any.ToString())
			{
				// Retrieve the hostname for the replied address.
				hostname = await dnsResolver.GetHostNameAsync(reply.Address, HttpContext.RequestAborted).ConfigureAwait(false) ?? string.Empty;
			}

			// Return out TracertEntry object with all the information about the hop.
			yield return new TracertEntry()
			{
				HopID = ttl,
				Address = reply.Address == null ? "N/A" : reply.Address.ToString(),
				Hostname = hostname,
				ReplyTime = pingReplyTime.ElapsedMilliseconds,
				ReplyStatus = reply.Status
			};

			ttl++;
			pingReplyTime.Reset();
		}
		while (reply.Status != IPStatus.Success && ttl <= maxHops);
	}
}
