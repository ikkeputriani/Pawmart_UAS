using System.Globalization;
using System.Security.Claims;

namespace PawMart.Api.Security;

public sealed class ApiAuthorizationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ApiSessionStore sessions)
    {
        if (!context.Request.Path.StartsWithSegments("/api")
            || HttpMethods.IsOptions(context.Request.Method)
            || (HttpMethods.IsPost(context.Request.Method)
                && string.Equals(context.Request.Path.Value, "/api/Auth/login", StringComparison.OrdinalIgnoreCase)))
        {
            await next(context);
            return;
        }

        const string bearerPrefix = "Bearer ";
        var authorization = context.Request.Headers.Authorization.ToString();
        if (!authorization.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase)
            || !sessions.TryGet(authorization[bearerPrefix.Length..].Trim(), out var session))
        {
            await WriteError(context, StatusCodes.Status401Unauthorized, "Sesi tidak valid atau sudah berakhir.");
            return;
        }

        context.User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, session.UserId.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Role, session.Role),
        ], "PawMartBearer"));

        var pathSegments = context.Request.Path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries) ?? [];
        var resource = pathSegments.Length > 1 ? pathSegments[1] : string.Empty;
        var isAdmin = string.Equals(session.Role, "Admin", StringComparison.OrdinalIgnoreCase);
        if (!isAdmin && string.Equals(resource, "Users", StringComparison.OrdinalIgnoreCase))
        {
            await WriteError(context, StatusCodes.Status403Forbidden, "Akses data pengguna hanya untuk Admin.");
            return;
        }

        var isWriteRequest = !HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method);
        if (!isAdmin
            && isWriteRequest
            && !string.Equals(resource, "TransaksiPenjualan", StringComparison.OrdinalIgnoreCase))
        {
            await WriteError(context, StatusCodes.Status403Forbidden, "Kasir hanya dapat mengubah data transaksi penjualan.");
            return;
        }

        await next(context);
    }

    private static Task WriteError(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(new { message });
    }
}
