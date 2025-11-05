using AutoMapper;
using Biblioteca.Application.Dtos.Socio;
using Biblioteca.Entities;

namespace Biblioteca.WebApi.Mapping
{
    public class SocioMappingProfile: Profile
    {
        public SocioMappingProfile()
        {
            CreateMap<Socio, SocioResponseDto>().
                ForMember(dest => dest.FechaNacimiento, ori => ori.MapFrom(src => src.FechaNacimiento.ToShortDateString()));
            CreateMap<SocioRequestDto, Socio>().ConstructUsing(dto => new Socio(dto.Nombre, dto.Apellido, dto.Email));
        }
    }
}
