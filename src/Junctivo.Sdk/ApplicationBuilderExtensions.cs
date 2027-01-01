using Junctivo.Sdk;

namespace Microsoft.AspNetCore.Builder;

/// <summary>Middleware installation for the Junctivo conformance SDK.</summary>
public static class JunctivoConformanceApplicationBuilderExtensions
{
    /// <summary>
    /// Installs <see cref="JunctivoConformanceMiddleware"/>. Place it early in the pipeline
    /// (before endpoint execution) so it observes the full request/response. Requires
    /// <c>services.AddJunctivoConformance(...)</c>.
    /// </summary>
    public static IApplicationBuilder UseJunctivoConformance(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.UseMiddleware<JunctivoConformanceMiddleware>();
    }
}
