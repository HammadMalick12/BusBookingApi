using Application.DTOS.Responses;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Booking, BookingResponseDto>()
                .ForMember(dest => dest.TripType,
                    opt => opt.MapFrom(src => src.TripType.ToString()));
        }
    }

}
