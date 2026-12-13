using System.Net;
using System.Net.Http.Headers;

namespace HabitManager.Shared.Services;

public sealed class BearerTokenHandler : DelegatingHandler  // saģenerēja MI, lai automātiski pievienotu tokenu pie katra pieprasījuma serverim
{
    private readonly IAuthService _authService;
    public event Func<Task>? OnUnauthorizedAsync;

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

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await _authService.LogoutAsync();  // notīrām tokenu

            if (OnUnauthorizedAsync is not null)
                await OnUnauthorizedAsync.Invoke();  // informējam UI, lai pāradresētu lietotāju uz pieteikšanās lapu
        }

        return response;
    }
}