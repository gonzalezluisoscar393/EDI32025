using AutoMapper;
using Biblioteca.Application.Dtos.Admin.CuotaPorSocio;
using Biblioteca.Entities;

namespace Biblioteca.WebApi.Mapping.Admin
{
    public class CuotasPorSocioMappingProfile : Profile
    {
        public CuotasPorSocioMappingProfile()
        {
            CreateMap<CuotaPorSocio, CuotaPorSocioResponseDto>().
                ForMember(dest => dest.Socio, ori => ori.MapFrom(src => src.Socio.GetCompleteName()));
            CreateMap<CuotaPorSocioRequestDto, CuotaPorSocio>();
        }
    }
}
