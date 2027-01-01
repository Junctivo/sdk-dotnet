namespace Junctivo.Sdk;

/// <summary>Shared constants for the Junctivo conformance SDK.</summary>
public static class JunctivoConformance
{
    /// <summary>Named <see cref="System.Net.Http.HttpClient"/> the batcher and config
    /// poller resolve. Registered by <c>AddJunctivoConformance</c>; tests substitute the
    /// primary handler by this name.</summary>
    public const string HttpClientName = "junctivo-conformance";

    /// <summary>Relative path of the ingest edge (POST).</summary>
    public const string IngestPath = "/v1/ingest";

    /// <summary>Relative path of the SDK config endpoint (GET).</summary>
    public const string ConfigPath = "/v1/sdk/config";
}
