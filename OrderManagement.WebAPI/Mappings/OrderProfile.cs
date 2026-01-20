using AutoMapper;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.WebAPI.Models;

namespace OrderManagement.WebAPI.Mappings
{
    /// <summary>
    /// AutoMapper profile for configuring mappings between Order-related models and DTOs.
    /// </summary>
    public class OrderProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the OrderProfile class and configures the mapping rules.
        /// </summary>
        public OrderProfile()
        {
            CreateMap<CreateOrderRequest, CreateOrderDto>().ReverseMap();

        }
    }
}
