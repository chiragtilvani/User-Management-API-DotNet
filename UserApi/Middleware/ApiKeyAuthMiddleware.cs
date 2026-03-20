namespace UserApi.Middleware
{
    public class ApiKeyAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private const string API_KEY_HEADER = "X-Api-Key";

        public ApiKeyAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Read the expected API key from configuration
            var configuration = context.RequestServices.GetRequiredService<IConfiguration>();
            var expectedApiKey = configuration["ApiSettings:ApiKey"];

            // Check if the request has the API key header
            if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var requestApiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "API Key is missing. Provide it via the 'X-Api-Key' header." });
                return;
            }

            // Validate the API key
            if (!string.Equals(requestApiKey, expectedApiKey))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new { message = "Invalid API Key." });
                return;
            }

            // Key is valid — continue to the next middleware/controller
            await _next(context);
        }
    }
}
