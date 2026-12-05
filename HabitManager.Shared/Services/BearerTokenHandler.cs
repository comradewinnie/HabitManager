using System.Net.Http.Headers;

namespace HabitManager.Shared.Http;

public sealed class BearerTokenHandler : DelegatingHandler  // saģenerēja MI, lai automātiski pievienotu tokenu pie katra pieprasījuma serverim
{
    private readonly IAuthService _authService;

    public BearerTokenHandler(IAuthService authService)
    {
        _authService = authService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Headers.Authorization is null)
        {
            var token = await _authService.GetTokenAsync();
            if (!string.IsNullOrWhiteSpace(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}