namespace Application.AutoMapper
{
    using ViewModel.Eleicao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::AutoMapper;
    using Commons.Util;
    using Domain.Logic.Entities.Eleicao;
    using Domain.Logic.Entities.Poco.Eleicao;
    using ViewModel.Eleicao.Calendario;
    public class EleicaoMapper : Profile
    {
        public EleicaoMapper()
        {
            CreateMap<ConsultaLocalVotacaoViewModel, ConsultaLocalVotacao>()
                .ForMember(t => t.Cpf, y =>
                {
                    y.PreCondition(z => !string.IsNullOrEmpty(z.Cpf));
                    y.MapFrom(z => z.Cpf.RemoveMascara());
                });

            CreateMap<CadernoVotacao, ConsultaLocalVotacaoViewModel>();

            CreateMap<CadernoVotacao, VisualizarCadernoVotacaoViewModel>();

            CreateMap<LocalVotacao, LocalVotacaoViewModel>();
            CreateMap<CalendarioEleitoral, CalendarioEleitoralViewModel>();

            CreateMap<ProfissionalSistema, RealizarOpcaoLocalVotacaoViewModel>()
                .ForMember(t => t.NumeroRegistro, vm => vm.MapFrom(x => x.NumeroRegistroFormatado()));

            CreateMap<OpcaoLocalVotacao,OpcaoLocalVotacaoViewModel>()
                .ForMember(t => t.NomeLocal, vm => vm.MapFrom(x => x.LocalVotacao.Municipio.ToString()))
                .ForMember(t => t.ProtocoloFormatado, vm => vm.MapFrom(x => x.Protocolo.ProtocoloFormatado));
            
            CreateMap<OpcaoLocalVotacao, VisualizarOpcaoLocalVotacaoViewModel>()
                .ForMember(t => t.DataInicio, vm => vm.MapFrom(x => x.LocalVotacao.Calendario.DataInicio))
                .ForMember(t => t.DataFim, vm => vm.MapFrom(x => x.LocalVotacao.Calendario.DataFim))
                .ForMember(t => t.TipoCalendarioEleitoralValorID, vm => vm.MapFrom(x => x.LocalVotacao.Calendario.TipoCalendarioEleitoralValorID))
                .ForMember(t => t.CalendarioDescricao, vm => vm.MapFrom(x => x.LocalVotacao.Calendario.Descricao))
                .ForMember(t => t.NomeLocal, vm => vm.MapFrom(x => x.LocalVotacao.Municipio.ToString()));

        }
    }
}