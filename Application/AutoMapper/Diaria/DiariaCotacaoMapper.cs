namespace Application.AutoMapper.Diaria
{
    using Domain.Logic.Entities.Diaria.Cotacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Cadastro.Arquivo.Anexo.Sumario;
    using ViewModel.Diaria.Cotacao;
    using ViewModel.Diaria.Cotacao.Analisar;
    using ViewModel.Diaria.Cotacao.Situacao;

    public partial class DiariaMapper
    {
        private void CotacaoMapper()
        {
            CreateMap<DiariaCotacaoHistorico, VisualizarDiariaCotacaoHistoricoViewModel>()
                .ForMember(x => x.HistoricoPodeSerDetalhado, y => y.MapFrom(z => z.HistoricoPodeSerDetalhado()));
            CreateMap<DiariaCotacaoPassagem, VisualizarDiariaCotacaoPassagemViewModel>()
                .ForMember(x => x.Passagem, y =>
                {
                    y.PreCondition(z => z.Passagem != null);
                    y.MapFrom(z => z.Passagem.ArquivoID);
                });
            CreateMap<DiariaCotacao, VisualizarDiariaCotacaoViewModel>()
                .ForMember(x => x.PessoaFisica, y =>
                {
                    y.PreCondition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.PessoaFisica);
                })
                .ForMember(x => x.Id, y =>
                {
                    y.PreCondition(z => z.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.Id);
                })
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Solicitacao?.Protocolo != null);
                    y.MapFrom(z => z.Solicitacao.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.Anexo, y =>
                {
                    y.PreCondition(x => x.Anexos.Any());
                    y.MapFrom(z => new VisualizarAnexoViewModel { Anexos = Mapper.Map<List<SumarioAnexoViewModel>>(z.Anexos) });
                })
                .ForMember(x => x.Roteiros, y =>
                {
                    y.PreCondition(x => x.Solicitacao != null && x.Solicitacao.RoteirosPassagensAtivos.Any());
                    y.MapFrom(z => z.Solicitacao.RoteirosPassagensAtivos);
                })
                .ForMember(x => x.PodeAlterarSituacao, y => y.MapFrom(z => z.PodeAlterarSituacao()))
                .ForMember(x => x.PodeEscolherPassagem, y => y.MapFrom(z => z.PodeEscolherPassagem()))
                .ForMember(x => x.PodeAnalisarPassagem, y => y.MapFrom(z => z.PodeAnalisarPassagem()))
                .ForMember(x => x.PodeAutorizarEmissaoPassagem, y => y.MapFrom(z => z.PodeAutorizarEmissaoPassagem()));
            CreateMap<DiariaSolicitacao, NovaCotacaoDiariaViewModel>()
                .ForMember(x => x.Anexos, vw => vw.Ignore())
                .ForMember(x => x.Descricao, vw => vw.Ignore())
                .ForMember(x => x.ProtocoloFormatado, y =>
                {
                    y.PreCondition(x => x.ProtocoloID.HasValue && x.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                });
            CreateMap<DiariaSolicitacao, EscolherPassagemViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.Cotacao, y => y.MapFrom(z => z.DiariaCotacaoValida))
                .ForMember(x => x.Justificativa, y => y.Ignore());
            CreateMap<EscolherPassagemViewModel, DiariaCotacao>()
                .ForMember(x => x.Opcao, y =>
                {
                    y.PreCondition(z => !z.RetornarParaCotacao);
                    y.MapFrom(z => z.Opcao);
                })
                .ForMember(x => x.Justificativa, y =>
                {
                    y.PreCondition(z => z.RetornarParaCotacao);
                    y.MapFrom(z => z.Justificativa);
                });
            CreateMap<DiariaSolicitacaoRoteiro, AnalisarPassagemRoteiroViewModel>()
                .ForMember(x => x.NumeroRoteiro, y => y.MapFrom(z => z.Numero))
                .ForMember(x => x.DataHoraInicioRoteiro, y => y.MapFrom(z => z.DataHoraInicio))
                .ForMember(x => x.DataPrevisaoVooRoteiro, y => y.MapFrom(z => z.DataPrevisaoVoo))
                .ForMember(x => x.Roteiro, y => y.MapFrom(z => z.ToString()));
            CreateMap<DiariaSolicitacao, AnalisarPassagemViewModel>()
                .ForMember(x => x.Codigo, y => y.MapFrom(z => z.Id))
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.Passagens, y =>
                {
                    y.PreCondition(x => x.RoteirosPassagensAtivos.Any());
                    y.MapFrom(z => z.RoteirosPassagensAtivos);
                })
                .ForMember(x => x.Opcao, y =>
                {
                    y.PreCondition(x => x.DiariaCotacaoValida != null);
                    y.MapFrom(z => z.DiariaCotacaoValida.Opcao);
                });
            CreateMap<AnalisarPassagemRoteiroViewModel, DiariaCotacaoPassagem>()
                .ForMember(x => x.ValorPassagem, y => y.MapFrom(z => Convert.ToDecimal(z.ValorPassagem)));
            CreateMap<AnalisarPassagemViewModel, DiariaCotacao>();
            CreateMap<RejeitarEmissaoPassagemDiariaViewModel, DiariaCotacao>();
            CreateMap<DiariaCotacaoPassagem, AlterarSituacaoCotacaoPassagemDiariaViewModel>()
                .ForMember(x => x.MeioTransporteValorID, y =>
                {
                    y.PreCondition(z => z.Roteiro != null);
                    y.MapFrom(z => z.Roteiro.MeioTransporteValorID);
                });
            CreateMap<AlterarSituacaoCotacaoPassagemDiariaViewModel, DiariaCotacaoPassagem>()
                .ForMember(x => x.Roteiro, vw => vw.Ignore());
            CreateMap<DiariaSolicitacao, AlterarSituacaoCotacaoDiariaViewModel>()
                .ForMember(x => x.ProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.PassagensAtivas, y =>
                {
                    y.PreCondition(x => x.DiariaCotacaoValida != null && x.DiariaCotacaoValida.PassagensAtivas.Any());
                    y.MapFrom(z => z.DiariaCotacaoValida.PassagensAtivas);
                });
            CreateMap<AlterarSituacaoCotacaoDiariaViewModel, DiariaCotacao>()
                .ForMember(x => x.Passagens, y =>
                {
                    y.PreCondition(x => x.PassagensAtivas.Any());
                    y.MapFrom(z => z.PassagensAtivas);
                });
        }
    }
}