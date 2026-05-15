using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;

namespace Shopping.Web.Infrastructure;

public class TokenHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // 1. Pull the JWT token from the authentication cookie
        var token = await httpContextAccessor.HttpContext.GetTokenAsync("access_token");

        // 2. If token exists, add the Authorization header
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        // 3. CRITICAL: This must be OUTSIDE the if block
        // This ensures the request is sent to the API whether there is a token or not
        return await base.SendAsync(request, cancellationToken);
    }
}