namespace Squidnet.Web.Infrastructure;

/// <summary>Adds HTTP security headers to all responses.</summary>
public static class SecurityHeaders
{
    /// <summary>
    /// Adds the security headers. The content security policy permits only files from this site,
    /// thus do not use inline scripts or inline styles in the pages.
    /// </summary>
    public static IApplicationBuilder UseSecurityHeaders(this WebApplication app)
    {
        // The hot reload function of the development tools uses a web socket.
        var connectSources = app.Environment.IsDevelopment() ? "'self' ws: wss: http://localhost:*" : "'self'";
        var policy = $"default-src 'self'; connect-src {connectSources}; img-src 'self' data:; object-src 'none'; " +
                     "base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

        return app.Use((context, next) =>
        {
            var headers = context.Response.Headers;
            headers.ContentSecurityPolicy = policy;
            headers.XContentTypeOptions = "nosniff";
            headers["Referrer-Policy"] = "same-origin";
            return next(context);
        });
    }
}
