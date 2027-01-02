using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models.Request;
using OrdersAPI.Models.Response;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Controllers
{
    [Route("api/v1/orders")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        //Dependency Injection
        public OrdersController(IOrderService orderService,IMapper mapper)
        {
            this._orderService = orderService;
            _mapper = mapper;
        }
 

        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = _orderService.GetOrders();

            var response = _mapper.Map<List<OrderResponseV1>>(orders);

            var finalResponse = new ApiResponse<IEnumerable<OrderResponseV1>>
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
                if(id == -1)
            {
                throw new Exception("Simulated failure");
            }
                var order = _orderService.GetOrder(id);

                var response = _mapper.Map<OrderResponseV1>(order);

                var finalResponse =new ApiResponse<OrderResponseV1>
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

                var response = new OrderResponseV1
                {
                    Id = order.Id,
                    TotalPrice = order.TotalPrice
                };

                var finalResponse = new ApiResponse<OrderResponseV1>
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
