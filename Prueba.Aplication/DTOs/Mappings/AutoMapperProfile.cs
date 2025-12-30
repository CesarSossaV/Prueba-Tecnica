using AutoMapper;
using Prueba.Aplication.DTOs.Producto;
using ProductoEntity = Prueba.Domain.Entities.Producto;

namespace Prueba.Aplication.DTOs.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Mapeos de Producto
            CreateMap<ProductoEntity, ProductoDto>();
            CreateMap<ProductoCreateDto, ProductoEntity>();
            CreateMap<ProductoUpdateDto, ProductoEntity>();
        }
    }
}