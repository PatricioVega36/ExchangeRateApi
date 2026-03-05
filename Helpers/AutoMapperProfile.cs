using AutoMapper;
using ExchangeRateAPI.Models;
using ExchangeRateAPI.DTOs.Request;
using ExchangeRateAPI.DTOs.Response;

namespace ExchangeRateAPI.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ExchangeRate mappings
            CreateMap<ExchangeRateCreateDto, ExchangeRate>();
            CreateMap<ExchangeRate, ExchangeRateDto>();
            CreateMap<ExchangeRateUpdateDto, ExchangeRate>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}