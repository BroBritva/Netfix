namespace Netfix.Core.Services;

public static class ProxySupport
{
    private static readonly Dictionary<string, string> ProxyArguments = new()
    {
        { "chrome", "--proxy-server=socks5://127.0.0.1:9050" },
        { "brave", "--proxy-server=socks5://127.0.0.1:9050" },
        { "vivaldi", "--proxy-server=socks5://127.0.0.1:9050" },
        { "edge", "--proxy-server=socks5://127.0.0.1:9050" },
        { "telegram", "--proxy=socks5://127.0.0.1:9050" }
    };

    public static bool SupportsProxy(string exeName) =>
        ProxyArguments.ContainsKey(exeName.ToLowerInvariant());

    public static string? GetProxyArgument(string exeName)
    {
        var key = exeName.ToLowerInvariant();
        return ProxyArguments.TryGetValue(key, out var arg) ? arg : null;
    }
}
