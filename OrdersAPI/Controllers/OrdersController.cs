using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models.Request;
using OrdersAPI.Models.Response;
using OrdersAPI.Services;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        //Dependency Injection
        public OrdersController(IOrderService orderService)
        {
            this._orderService = orderService;
        }
 

        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = _orderService.GetOrders();
            var response = orders.Select(order => new OrderResponse
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice
            });

            var finalResponse = new ApiResponse<IEnumerable<OrderResponse>>
            {
                Data = response,
                Message = "Orders retrieved successfully"
            };

            return Ok(finalResponse);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder([FromRoute] int id)
        {
            try
            {
                var order = _orderService.GetOrder(id);

                var response = new OrderResponse
                {
                    Id = order.Id,
                    TotalPrice = order.TotalPrice
                };

                var finalResponse =new ApiResponse<OrderResponse>
                {
                    Data = response,
                    Message = "Order retrieved successfully"
                };

                if(order == null)
                {
                    return NotFound();
                }
                return Ok(finalResponse);
            } 
            catch (ArgumentException ex) 
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery]string status)
        {
            return Ok(status);
        }


        [HttpPost]
        public IActionResult CreateOrder([FromBody]CreateOrderRequest request)
        {
            try
            {
                var order = _orderService.CreateOrder(request);

                var response = new OrderResponse
                {
                    Id = order.Id,
                    TotalPrice = order.TotalPrice
                };

                var finalResponse = new ApiResponse<OrderResponse>
                {
                    Data = response,
                    Message = "Order created successfully"
                };

                return Ok(finalResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
                        
        }
    }
}
