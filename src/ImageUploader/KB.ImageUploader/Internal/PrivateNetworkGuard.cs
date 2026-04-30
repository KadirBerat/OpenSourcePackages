using System.Net;
using System.Net.Sockets;
using KB.ImageUploader.Abstractions.Exceptions;

namespace KB.ImageUploader.Internal;

internal static class PrivateNetworkGuard
{
    public static async Task ThrowIfPrivateAddressAsync(Uri uri, CancellationToken cancellationToken = default)
    {
        var addresses = await Dns.GetHostAddressesAsync(uri.Host, cancellationToken);

        if (addresses.Length == 0)
            throw new ImageUploadException("Image URL host could not be resolved.");

        foreach (var address in addresses)
        {
            if (IsPrivateOrLocalAddress(address))
                throw new ImageUploadException("Private, local, loopback, or link-local image URLs are not allowed.");
        }
    }

    private static bool IsPrivateOrLocalAddress(IPAddress address)
    {
        if (IPAddress.IsLoopback(address))
            return true;

        if (address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any))
            return true;

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            if (address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.IsIPv6Multicast)
                return true;

            var bytes = address.GetAddressBytes();
            if ((bytes[0] & 0xFE) == 0xFC)
                return true;

            if (address.IsIPv4MappedToIPv6)
                address = address.MapToIPv4();
            else
                return false;
        }

        var b = address.GetAddressBytes();

        return b[0] switch
        {
            10 => true,
            127 => true,
            169 when b[1] == 254 => true,
            172 when b[1] >= 16 && b[1] <= 31 => true,
            192 when b[1] == 168 => true,
            _ => false
        };
    }
}
