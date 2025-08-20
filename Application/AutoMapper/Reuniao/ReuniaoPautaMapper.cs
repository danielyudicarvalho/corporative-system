using System.Collections.Generic;
using System.Web.Mvc;

namespace Application.AutoMapper.Reuniao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using System.Linq;
    using ViewModel.Reuniao.Pauta.Configurador;
    using ViewModel.Reuniao.Pauta.Configurador.Visualizar;
    using ViewModel.Reuniao.Pauta.Inserir;
    using ViewModel.Reuniao.Pauta.Visualizar;

    public partial class ReuniaoMapper
    {
        public void ReuniaoPautaMapper()
        {
            CreateMap<ReuniaoConfiguradorPauta, InserirOuEditarReuniaoConfiguradorPautaViewModel>()
                .ForMember(x => x.DeveHaverVotacao, y => y.MapFrom(z => z.DeveHaverVotacao ? EBoleano.SIM : EBoleano.NÃO));
            CreateMap<ReuniaoConfiguradorPauta, VisualizarReuniaoConfiguradorPautaViewModel>()
                .ForMember(x => x.ItensFilhos, y => y.MapFrom(z => z.ItensFilhosAtivos));
            CreateMap<ReuniaoPauta, VisualizarReuniaoPautaViewModel>()
                .ForMember(x => x.Itens, y => y.MapFrom(z => z.Itens.Where(i => !i.ReuniaoPautaItemPaiID.HasValue)))
                .ForMember(x => x.PodeGerarConvocacao, y => y.MapFrom(z => z.PodeGerarConvocacao()))
                .ForMember(x => x.PodeAdicionarConvocado, y => y.MapFrom(z => z.PodeAdicionarConvocado()))
                .ForMember(x => x.PossuiReuniao, y => y.MapFrom(z => z.PossuiReuniaoValida()))
                .ForMember(x => x.PodeIniciarReuniao, y => y.MapFrom(z => z.PodeIniciarReuniao()));
            CreateMap<ReuniaoPautaItem, VisualizarReuniaoPautaItemViewModel>()
                .ForMember(x => x.NomeInteressado, y => y.MapFrom(z => z.ObterNomeInteressado()))
                .ForMember(x => x.PautaEstaAtiva, y => y.MapFrom(z => z.Pauta.SituacaoValorID == ESituacaoReuniaoPauta.ATIVA))
                .ForMember(x => x.PodeGerarCargaProcessoAI, y => y.MapFrom(z => z.PodeGerarCargaProcessoAI()))
                .ForMember(x => x.PodeGerarCargaProcessoAtendimento, y => y.MapFrom(z => z.PodeGerarCargaProcessoAtendimento()))
                .ForMember(x => x.PossuiProcessosAutoInfracaoOuAtendimentoVinculados, y => y.MapFrom(z => z.PossuiProcessosAutoInfracaoOuAtendimentoVinculados()))
                .ForMember(x => x.ItensFilhos, y => y.MapFrom(z => z.ItensFilhos.Where(i => !i.EhProcessoAIOuAtendimento())))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.EhProcessoAIOuAtendimento() || z.ProcessoAdministrativo != null || z.ProcessoAdmDocumento != null);
                    y.MapFrom(z => z.ProcessoAtendimento != null ? z.ProcessoAtendimento.Solicitacao.NumeroProtocoloFormatado : z.ProcessoAdministrativo != null ? z.ProcessoAdministrativo.NumeroProtocoloFormatado : z.JulgamentoProcessoAutoInfracao != null ? z.JulgamentoProcessoAutoInfracao.ProcessoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado : z.ProcessoAdmDocumento.Processo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.ProcessoAutoInfracaoID, y =>
                {
                    y.PreCondition(z => z.JulgamentoProcessoAutoInfracao != null);
                    y.MapFrom(z => z.JulgamentoProcessoAutoInfracao.ProcessoAutoInfracaoID);
                })
                .ForMember(x => x.DocumentoArquivoID, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento?.SumarioAnexoID != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.SumarioAnexo.ArquivoID);
                })
                .ForMember(x => x.DocumentoProcessoAdministrativoID, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.ProcessoAdministrativoID);
                });

            CreateMap<InserirPautaItemViewModel, ReuniaoPautaItem>();
            CreateMap<ReuniaoPautaItem, InserirPautaItemViewModel>()
                .ForMember(x => x.ProcessosAtendimento, y =>
                {
                    y.PreCondition(z => z.ProcessoAtendimento != null);
                    y.MapFrom(z => new List<SelectListItem> { new  SelectListItem { Text = $"{z.ProcessoAtendimento.ObterNumeroProtocoloFormatado()} - {z.ProcessoAtendimento.ObterCpfCnpjNomeSolicitante()}", Value = z.ProcessoAtendimentoID.ToString() }});
                })
                .ForMember(x => x.ProcessosAdm, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => new List<SelectListItem> { new SelectListItem { Text = z.ProcessoAdministrativo.ObterProtocoloEInteressado(), Value = z.ProcessoAdministrativoID.ToString() }});
                })

                .ForMember(x => x.DocumentosProcessoAdm, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento != null);
                    y.MapFrom(z => new List<SelectListItem> { new SelectListItem { Text = z.ProcessoAdmDocumento.ObterIdentificacaoParaVisualizacao(), Value = z.ProcessoAdmDocumentoID.ToString()}});
                })

                .ForMember(x => x.PossuiProcessosAutoInfracaoOuAtendimentoVinculados, y => y.MapFrom(z => z.PossuiProcessosAutoInfracaoOuAtendimentoVinculados()))
                .ForMember(x => x.EhProcessoAIOuAtendimento, y => y.MapFrom(z => z.EhProcessoAIOuAtendimento()));
            CreateMap<ReuniaoPauta, VisualizarReuniaoPautaCanceladaViewModel>();
        }
    }
}