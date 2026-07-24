using Microsoft.AspNetCore.Http;
namespace ServiceProxies.Handlers
{
    public  class JwtForwardingHandler: DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public JwtForwardingHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var authorizationHeader =
                _httpContextAccessor.HttpContext?
                    .Request.Headers["Authorization"]
                    .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(authorizationHeader))
            {
                request.Headers.Remove("Authorization");

                request.Headers.TryAddWithoutValidation(
                    "Authorization",
                    authorizationHeader);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
