using System.Net;

namespace TracertSample.Services;

/// <summary>
/// Resolves host names and addresses. Wraps <see cref="Dns"/> so the controller can be unit tested.
/// </summary>
public interface IDnsResolver
{
	/// <summary>
	/// Gets the IP addresses of <paramref name="host"/>.
	/// </summary>
	Task<IPAddress[]> GetHostAddressesAsync(string host, CancellationToken cancellationToken);

	/// <summary>
	/// Gets the host name of <paramref name="address"/>, or <see langword="null"/> when it cannot be resolved.
	/// </summary>
	Task<string?> GetHostNameAsync(IPAddress address, CancellationToken cancellationToken);
}
