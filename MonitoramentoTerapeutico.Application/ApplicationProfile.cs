using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Utilities;

namespace MonitoramentoTerapeutico.Application
{
    public class ApplicationProfile : Profile
    {
        public ApplicationProfile()
        {
            CreateMap<ProtocoloIntervencaoDto, ProtocoloIntervencao>(MemberList.Destination).ReverseMap();
            CreateMap<CategoriaDto, Categoria>(MemberList.Destination).ReverseMap();
            CreateMap<HabilidadeDto, Habilidade>(MemberList.Destination).ReverseMap();
            CreateMap<UsuarioDto, Usuario>(MemberList.Destination).ReverseMap();
            CreateMap<PacienteDto, Paciente>(MemberList.Destination)
                .ForMember(dest => dest.DataNascimento, opt =>
                    opt.MapFrom(src => DateUtils.FormatarDataNascimento(src.DataNascimento)))
                .ReverseMap();
            CreateMap<NivelDificuldadeDto, NivelDificuldade>(MemberList.Destination).ReverseMap();
            CreateMap<MetaTerapeuticaDto, MetaTerapeutica>(MemberList.Destination).ReverseMap();
            CreateMap<MetricaDesempenhoDto, MetricaDesempenho>(MemberList.Destination).ReverseMap();
            CreateMap<HabilidadeAvaliadaDto, HabilidadeAvaliada>(MemberList.Destination).ReverseMap();
            CreateMap<SessaoInterativaDto, SessaoInterativa>(MemberList.Destination).ReverseMap();
            CreateMap<OrganizacaoClienteDto, OrganizacaoCliente>(MemberList.Destination).ReverseMap();
        }   
    }
}
