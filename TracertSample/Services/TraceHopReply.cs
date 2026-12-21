using System.Net;
using System.Net.NetworkInformation;

namespace TracertSample.Services;

/// <summary>
/// The reply to one ICMP echo request sent with a limited time-to-live.
/// </summary>
/// <param name="Address">The address of the host that replied, when available.</param>
/// <param name="Status">The status of the request.</param>
public sealed record TraceHopReply(IPAddress? Address, IPStatus Status);
