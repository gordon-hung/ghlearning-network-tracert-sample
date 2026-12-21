using System.Net;
using System.Net.Sockets;

namespace TracertSample.Services;

/// <summary>
/// <see cref="IDnsResolver"/> implementation backed by <see cref="Dns"/>.
/// </summary>
public sealed class HostDnsResolver : IDnsResolver
{
	/// <inheritdoc />
	public Task<IPAddress[]> GetHostAddressesAsync(string host, CancellationToken cancellationToken)
		=> Dns.GetHostAddressesAsync(host, cancellationToken);

	/// <inheritdoc />
	public async Task<string?> GetHostNameAsync(IPAddress address, CancellationToken cancellationToken)
	{
		try
		{
			return (await Dns.GetHostEntryAsync(address.ToString(), cancellationToken).ConfigureAwait(false)).HostName;
		}
		catch (SocketException)
		{
			// No host available for that address.
			return null;
		}
	}
}
