using AutoMapper;
using SistemaControl.Domain.Entities;
using SistemaControl.Web.Models.Dto;

namespace SistemaControl.Web.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Mapeo bidireccional entre Material y MaterialDto
        CreateMap<Material, MaterialDto>().ReverseMap();

        // Mapeo bidireccional entre Obra y ObraDto
        CreateMap<Obra, ObraDto>().ReverseMap();

        // Mapeo para Salida
        CreateMap<Salida, SalidaDto>()
            .ForMember(dest => dest.NombreObra, opt => opt.MapFrom(src => src.Obra.NombreProyecto));

        CreateMap<SalidaCreateDto, Salida>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Fecha, opt => opt.Ignore())
            .ForMember(dest => dest.Total, opt => opt.Ignore())
            .ForMember(dest => dest.Obra, opt => opt.Ignore());

        // Mapeo para DetalleSalida
        CreateMap<DetalleSalida, DetalleSalidaDto>()
            .ForMember(dest => dest.NombreMaterial, opt => opt.MapFrom(src => src.Material.Nombre));

        CreateMap<DetalleSalidaCreateDto, DetalleSalida>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.SalidaId, opt => opt.Ignore())
            .ForMember(dest => dest.Salida, opt => opt.Ignore())
            .ForMember(dest => dest.Material, opt => opt.Ignore())
            .ForMember(dest => dest.PrecioUnitario, opt => opt.Ignore());

        // Mapeos para Proveedor y Entrada
        CreateMap<Proveedor, ProveedorDto>().ReverseMap();

        CreateMap<Entrada, EntradaDto>()
            .ForMember(dest => dest.NombreProveedor, opt => opt.MapFrom(src => src.Proveedor.RazonSocial))
            .ForMember(dest => dest.TipoDocumento, opt => opt.MapFrom(src => src.TipoDocumento.ToString()))
            .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()));

        CreateMap<EntradaCreateDto, Entrada>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Fecha, opt => opt.Ignore())
            .ForMember(dest => dest.Total, opt => opt.Ignore())
            .ForMember(dest => dest.Estado, opt => opt.Ignore())
            .ForMember(dest => dest.Proveedor, opt => opt.Ignore());

        CreateMap<DetalleEntrada, DetalleEntradaDto>()
            .ForMember(dest => dest.NombreMaterial, opt => opt.MapFrom(src => src.Material.Nombre));

        CreateMap<DetalleEntradaCreateDto, DetalleEntrada>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.EntradaId, opt => opt.Ignore())
            .ForMember(dest => dest.Entrada, opt => opt.Ignore())
            .ForMember(dest => dest.Material, opt => opt.Ignore());
    }
}
