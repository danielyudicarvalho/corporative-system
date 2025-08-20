namespace Application.AutoMapper.Reuniao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Agenda;
    using System.Linq;
    using ViewModel.Reuniao.Agenda;
    using ViewModel.Reuniao.Agenda.Manutencao;
    using ViewModel.Reuniao.Agenda.Visualizar;
    public partial class ReuniaoMapper
    {

        public void ReuniaoAgendaMapper()
        {
            CreateMap<AgendaReuniao, AgendaReuniaoViewModel>()
                .ForMember(x => x.DataInicio, y => y.MapFrom(z => z.DataHoraInicio))
                .ForMember(x => x.HoraInicio, y => y.MapFrom(z => z.DataHoraInicio.TimeOfDay))
                .ForMember(x => x.DataFim, y => y.MapFrom(z => z.DataHoraPrevisaoFim))
                .ForMember(x => x.HoraFim, y => y.MapFrom(z => z.DataHoraPrevisaoFim.TimeOfDay));
            CreateMap<AgendaReuniaoViewModel, AgendaReuniao>()
                .ForMember(x => x.Area, m => m.Ignore());
            CreateMap<AgendaReuniao, ResultadoConsultaAgendaReuniaoViewModel>();
            CreateMap<AgendaReuniaoHistorico, AgendaReuniaoHistoricoViewModel>();
            CreateMap<AgendaReuniao, VisualizarAgendaReuniaoViewModel>()
                .ForMember(x => x.PautasCanceladas, y =>
                {
                    y.PreCondition(z => z.PautasComSituacao(ESituacaoReuniaoPauta.CANCELADA).Any());
                    y.MapFrom(z => z.PautasComSituacao(ESituacaoReuniaoPauta.CANCELADA));
                })
                .ForMember(x => x.PodeGerarPauta, t => t.MapFrom(x => x.PodeGerarPauta()))
                .ForMember(x => x.ReuniaoPautaIDAtiva, t => t.MapFrom(x => x.ObterReuniaoPautaIDAtiva()));
        }
    }
}