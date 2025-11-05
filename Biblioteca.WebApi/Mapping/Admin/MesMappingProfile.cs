using AutoMapper;
using Biblioteca.Application.Dtos.Admin.Mes;
using Biblioteca.Entities;

namespace Biblioteca.WebApi.Mapping.Admin
{
    public class MesMappingProfile : Profile
    {
        public MesMappingProfile()
        {
            CreateMap<Mes, MesResponseDto>();
            CreateMap<MesRequestDto, Mes>().ConstructUsing(dto => new Mes(dto.Nombre)); ;
        }
    }
}
