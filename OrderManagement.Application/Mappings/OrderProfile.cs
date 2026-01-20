using AutoMapper;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Mappings
{
    /// <summary>
    /// AutoMapper profile for configuring entity-to-DTO mappings
    /// </summary>
    public class OrderProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the OrderProfile class with mapping configurations
        /// </summary>
        public OrderProfile()
        {
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
