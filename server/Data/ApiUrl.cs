using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;

namespace DocumentExplorer.Data
{
    /// <summary>
    /// Base URL for API calls the server makes to itself (HttpClient in Razor pages).
    /// Behind a proxy (Cloudflare Containers) the public URL isn't reachable from inside the container,
    /// so set InternalBaseUrl (e.g. http://localhost:8080/document-explorer/blazor/). Without it, the
    /// public base URI is used, as before. Browser-side URLs (FileManager Ajax settings) must keep using
    /// NavigationManager.BaseUri.
    /// </summary>
    public class ApiUrl
    {
        private readonly NavigationManager navigationManager;
        private readonly string? internalBaseUrl;

        public ApiUrl(NavigationManager navigationManager, IConfiguration configuration)
        {
            this.navigationManager = navigationManager;
            this.internalBaseUrl = configuration["InternalBaseUrl"];
        }

        public string Base => string.IsNullOrEmpty(internalBaseUrl) ? navigationManager.BaseUri : internalBaseUrl;
    }
}
