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
            //some logic - Request
            Console.WriteLine("Before Request");

            //call the next middleware
            await _next(context);

            //some logic - Response
            Console.WriteLine("After Response");
        }
    }
}
