using System.Net;

namespace TracertSample.Services;

/// <summary>
/// Sends ICMP echo requests with a given time-to-live. Wraps <see cref="System.Net.NetworkInformation.Ping"/> so the controller can be unit tested.
/// </summary>
public interface ITracePingSender
{
	/// <summary>
	/// Sends an ICMP echo request to <paramref name="address"/> with the given <paramref name="ttl"/>.
	/// </summary>
	Task<TraceHopReply> SendAsync(IPAddress address, int ttl, TimeSpan timeout, CancellationToken cancellationToken);
}
