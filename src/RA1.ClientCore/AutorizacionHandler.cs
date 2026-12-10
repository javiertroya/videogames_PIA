
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace RA1.ClientCore
{
    /// <summary>
    /// Añade el token JWT a las peticiones HTTP.
    /// </summary>
    public class AutorizacionHandler : DelegatingHandler
    {
        private readonly AlmacenToken _almacenToken;

        public AutorizacionHandler(AlmacenToken almacenToken)
        {
            _almacenToken = almacenToken;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            string? token = _almacenToken.Token;

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
