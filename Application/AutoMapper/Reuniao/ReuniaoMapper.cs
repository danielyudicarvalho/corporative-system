using Domain.Logic.Entities.Poco.Reuniao;

namespace Application.AutoMapper.Reuniao
{
    using Application.ViewModel.Reuniao.Incubencia.Decisao;
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using global::AutoMapper;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Application.ViewModel.Reuniao.Votacao.Manutencao;
    public partial class ReuniaoMapper : Profile
    {
        public ReuniaoMapper()
        {
            CreateMap<Reuniao, ResultadoConsultaReuniaoViewModel>()
                .ForMember(x => x.FinalidadeValorID, y => y.MapFrom(z => z.Pauta.Agenda.FinalidadeValorID))
                .ForMember(x => x.TipoReuniaoValorID, y => y.MapFrom(z => z.Pauta.Agenda.TipoReuniaoValorID))
                .ForMember(x => x.Numero, y => y.MapFrom(z => z.Pauta.Agenda.Numero))
                .ForMember(x => x.Exercicio, y => y.MapFrom(z => z.Pauta.Agenda.Exercicio))
                .ForMember(x => x.DataHoraInicio, y =>
                {
                    y.PreCondition(z => z.Situacoes.Any(x => x.SituacaoValorID == ESituacaoReuniao.INICIADA));
                    y.MapFrom(z => z.Situacoes.Last(x => x.SituacaoValorID == ESituacaoReuniao.INICIADA).DataCadastro);
                })
                .ForMember(x => x.DataHoraFim, y =>
                {
                    y.PreCondition(z => z.Situacoes.Any(x => x.SituacaoValorID == ESituacaoReuniao.ENCERRADA));
                    y.MapFrom(z => z.Situacoes.Last(x => x.SituacaoValorID == ESituacaoReuniao.ENCERRADA).DataCadastro);
                })
                .ForMember(x => x.Area, y => y.MapFrom(z => z.Pauta.Agenda.Area))
                .ForMember(x => x.AreaID, y => y.MapFrom(z => z.Pauta.Agenda.AreaID));

            CreateMap<ReuniaoDecisaoItem, VisualizarDecisaoReuniaoViewModel>()
                .ForMember(x=>x.Resumo, y=>
            {
                y.PreCondition(z => z.Item?.Item?.Resumo != null);
                y.MapFrom(z => z.Item.Item.Resumo);
            });
            CreateMap<Reuniao, FinalizarDecisaoReuniaoViewModel>().ForMember(x => x.Agenda, y =>
            {
                y.PreCondition(z => z.Pauta?.Agenda != null);
                y.MapFrom(z => z.Pauta.Agenda);
            });

            CreateMap<EditarDecisaoReuniaoViewModel, ReuniaoDecisaoItem>();
            CreateMap<ReuniaoDecisaoItem,EditarDecisaoReuniaoViewModel>()
                .ForMember(x => x.TipoProcesso, y => y.MapFrom(z => z.ObterTipoProcesso()));

            CreateMap<GerarPdfDecisoesPoco, GerarPdfDecisoesViewModel>();

            ReuniaoAgendaMapper();
            ReuniaoConvocacaoMapper();
            ReuniaoPautaMapper();
            ReuniaoVotacaoMapper();
        }
    }
}