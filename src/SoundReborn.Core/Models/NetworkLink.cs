using System.Xml.Linq;

namespace SoundReborn.Core.Models;

/// <summary>Comment l'enceinte est reliée au réseau.</summary>
public enum NetworkLinkKind
{
    /// <summary>Pas su : rien n'est affiché.</summary>
    Unknown,

    WiFi,

    /// <summary>Un câble réseau.</summary>
    Wired,
}

/// <summary>
/// La liaison réseau d'une enceinte, lue sur son firmware (port 8090), comme le
/// fait l'application STR sur ordinateur :
///
/// - <c>/networkInfo</c> d'abord. Une enceinte « wpa » (SoundTouch 10, certaines
///   20 et 30) y donne son interface Wi-Fi connectée et la classe du signal ; un
///   câble branché apparaît comme une interface Ethernet à côté de la radio.
/// - Une enceinte à coprocesseur (SoundTouch 20 récente, 30, Portable) n'y montre
///   qu'une interface Ethernet sans signal : sa puce Wi-Fi se présente comme un
///   câble. Pour elle seule, <c>/netStats</c> dit « Wireless » ou « Wired » et
///   donne le signal en un mot.
///
/// Le firmware ne donne pas de dBm, seulement quatre classes : excellent, bon,
/// moyen, faible. Ce qui n'est pas clair reste « inconnu ».
/// </summary>
public sealed class NetworkLink
{
    public static NetworkLink Unknown { get; } = new();

    public NetworkLinkKind Kind { get; init; }

    /// <summary>4 excellent, 3 bon, 2 moyen, 1 faible ; 0 quand le signal n'est pas connu.</summary>
    public int Level { get; init; }

    /// <summary>
    /// <c>/networkInfo</c> n'a montré qu'une interface Ethernet, sans radio à côté :
    /// c'est peut-être la puce Wi-Fi d'une enceinte à coprocesseur. <c>/netStats</c> tranche.
    /// </summary>
    public bool NeedsNetStats { get; init; }

    /// <summary>L'adresse de l'interface connectée, pour retrouver la même dans <c>/netStats</c>.</summary>
    public string? Ip { get; init; }

    public bool IsWiFi => Kind == NetworkLinkKind.WiFi && Level > 0;

    public bool IsWired => Kind == NetworkLinkKind.Wired;

    /// <summary>« EXCELLENT_SIGNAL » ou « Excellent » → 4 ; « POOR_SIGNAL » ou « Poor » → 1 ; autre → 0.</summary>
    public static int LevelOf(string? signal)
    {
        var word = (signal ?? "").Trim().ToUpperInvariant().Replace("_SIGNAL", "", StringComparison.Ordinal);

        return word switch
        {
            "EXCELLENT" => 4,
            "GOOD" => 3,
            "MARGINAL" => 2,
            "POOR" => 1,
            _ => 0,
        };
    }

    /// <summary>Lit la réponse de <c>/networkInfo</c>.</summary>
    public static NetworkLink FromNetworkInfo(XElement root)
    {
        var interfaces = root.Descendants("interface").ToList();

        var wifi = interfaces.FirstOrDefault(i =>
            Is(Value(i, "type"), "WIFI_INTERFACE") && IsConnected(Value(i, "state")));

        if (wifi is not null)
        {
            return new NetworkLink
            {
                Kind = NetworkLinkKind.WiFi,
                Level = LevelOf(Value(wifi, "signal")),
                Ip = Value(wifi, "ipAddress"),
            };
        }

        var ethernet = interfaces.FirstOrDefault(i =>
            Is(Value(i, "state"), "NETWORK_ETHERNET_CONNECTED") && !string.IsNullOrWhiteSpace(Value(i, "ipAddress")));

        if (ethernet is null)
        {
            return Unknown;
        }

        // Une radio Wi-Fi listée à côté de l'Ethernet connecté : c'est un vrai câble.
        if (interfaces.Any(i => Is(Value(i, "type"), "WIFI_INTERFACE")))
        {
            return new NetworkLink { Kind = NetworkLinkKind.Wired, Ip = Value(ethernet, "ipAddress") };
        }

        return new NetworkLink { NeedsNetStats = true, Ip = Value(ethernet, "ipAddress") };
    }

    /// <summary>
    /// Lit la réponse de <c>/netStats</c> : l'interface qui porte l'adresse
    /// <paramref name="ip"/>, sinon la première en marche.
    /// </summary>
    public static NetworkLink FromNetStats(XElement root, string? ip)
    {
        var interfaces = root.Descendants("interface").ToList();

        var chosen = interfaces.FirstOrDefault(i => !string.IsNullOrWhiteSpace(ip) &&
                         i.Descendants("ipv4address").Any(a => string.Equals(a.Value.Trim(), ip, StringComparison.OrdinalIgnoreCase)))
                     ?? interfaces.FirstOrDefault(i => Is(Value(i, "running"), "true"))
                     ?? interfaces.FirstOrDefault();

        if (chosen is null)
        {
            return Unknown;
        }

        return (Value(chosen, "kind") ?? "").Trim().ToLowerInvariant() switch
        {
            "wireless" or "wifi" or "wi-fi" or "wlan" => new NetworkLink
            {
                Kind = NetworkLinkKind.WiFi,
                Level = LevelOf(Value(chosen, "rssi")),
                Ip = ip,
            },
            "wired" or "ethernet" => new NetworkLink { Kind = NetworkLinkKind.Wired, Ip = ip },
            _ => Unknown,
        };
    }

    /// <summary>« NETWORK_WIFI_CONNECTED » : connecté ; « …_DISCONNECTED » ou vide : non.</summary>
    private static bool IsConnected(string? state)
    {
        var value = (state ?? "").Trim().ToUpperInvariant();
        return value.EndsWith("_CONNECTED", StringComparison.Ordinal) && !value.Contains("DISCONNECTED", StringComparison.Ordinal);
    }

    private static bool Is(string? value, string expected)
        => string.Equals(value?.Trim(), expected, StringComparison.OrdinalIgnoreCase);

    /// <summary>Un attribut, ou à défaut un élément enfant du même nom.</summary>
    private static string? Value(XElement element, string name)
        => element.Attribute(name)?.Value ?? element.Element(name)?.Value;
}
