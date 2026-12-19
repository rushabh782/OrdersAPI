using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models;
using OrdersAPI.Models.DTOs;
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
 
        //private static List<Order> _orders = new List<Order>();

        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = _orderService.GetOrders();
            var response = orders.Select(order => new OrderResponse
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice
            });

            return Ok(response);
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

                if(order == null)
                {
                    return NotFound();
                }
                return Ok(order);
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

                return CreatedAtAction(nameof(GetOrder), new { id = response.Id }, order);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
                        
        }
    }
}
