namespace OrdersAPI.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
       public RequestLoggingMiddleware(RequestDelegate requestDelegate) {
            _next = requestDelegate;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                //some logic - Request
                Console.WriteLine($"Request: {context.Request.Path}");

                //call the next middleware
                await _next(context);

                //some logic - Response
                Console.WriteLine($"Response : {context.Response.StatusCode}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error : {ex.Message}");
                context.Response.StatusCode = 500;

                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Something went wrong"
                });
            }
        }
    }
}
