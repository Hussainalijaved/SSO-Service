using System.Net.Http.Headers;

namespace MasterAPI.Handlers
{
    public class AuthTokenHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccess;

        public AuthTokenHandler(IHttpContextAccessor httpContextAccess)
        {
            _httpContextAccess = httpContextAccess;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _httpContextAccess.HttpContext?
            .Request.Headers["Authorization"]
            .FirstOrDefault();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization =
                    AuthenticationHeaderValue.Parse(token);
            }

            return await base.SendAsync(request, cancellationToken);

        }
    }
}
