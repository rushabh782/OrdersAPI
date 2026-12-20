using AutoMapper;
using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Request;
using OrdersAPI.Models.Response;

namespace OrdersAPI.Mappings
{
    public class OrderMappingProfile : Profile
    {
        public OrderMappingProfile()
        {
            CreateMap<OrderItemDto, OrderItem>();
            CreateMap<Order,OrderResponse>();
        }
    }
}
