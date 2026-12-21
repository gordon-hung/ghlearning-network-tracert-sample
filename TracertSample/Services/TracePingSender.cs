using System.Net;
using System.Net.NetworkInformation;

namespace TracertSample.Services;

/// <summary>
/// <see cref="ITracePingSender"/> implementation backed by <see cref="Ping"/>.
/// </summary>
public sealed class TracePingSender(Ping ping) : ITracePingSender
{
	/// <inheritdoc />
	public async Task<TraceHopReply> SendAsync(IPAddress address, int ttl, TimeSpan timeout, CancellationToken cancellationToken)
	{
		var reply = await ping.SendPingAsync(
			address,
			timeout: timeout,
			buffer: null,
			options: new PingOptions(ttl, dontFragment: true),
			cancellationToken: cancellationToken)
			.ConfigureAwait(false);

		return new TraceHopReply(reply.Address, reply.Status);
	}
}
