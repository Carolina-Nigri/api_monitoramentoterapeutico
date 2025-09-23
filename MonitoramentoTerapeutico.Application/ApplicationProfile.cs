using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Domain.Models;

namespace MonitoramentoTerapeutico.Application
{
    public class ApplicationProfile : Profile
    {
        public ApplicationProfile()
        {
            CreateMap<UsuarioDto, Usuario>(MemberList.Destination).ReverseMap();
            CreateMap<PacienteDto, Paciente>(MemberList.Destination).ReverseMap();
            CreateMap<NivelDificuldadeDto, NivelDificuldade>(MemberList.Destination).ReverseMap();
            CreateMap<MetaTerapeuticaDto, MetaTerapeutica>(MemberList.Destination).ReverseMap();
            CreateMap<MetricaDesempenhoDto, MetricaDesempenho>(MemberList.Destination).ReverseMap();
            CreateMap<HabilidadeAvaliadaDto, HabilidadeAvaliada>(MemberList.Destination).ReverseMap();
            CreateMap<SessaoInterativaDto, SessaoInterativa>(MemberList.Destination).ReverseMap();
        }   
    }
}
