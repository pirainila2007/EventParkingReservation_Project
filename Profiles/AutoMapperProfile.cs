using AutoMapper;
using EventParkingReservation.Models;
using EventParkingReservation.DTOs.Customer;


namespace EventParkingReservation.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            // Customer Mapping

            CreateMap<CreateCustomerDto, Customer>()
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.PhoneNumber,
                    opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.PasswordHash,
                    opt => opt.Ignore());


            CreateMap<UpdateCustomerDto, Customer>()
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.PhoneNumber,
                    opt => opt.MapFrom(src => src.Phone));


            CreateMap<Customer, CustomerResponseDto>();

        }
    }
}
