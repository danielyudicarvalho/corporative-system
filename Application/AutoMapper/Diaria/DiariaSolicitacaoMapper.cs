namespace Application.AutoMapper.Diaria
{
    using Application.ViewModel.Diaria.Financeiro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using Domain.Logic.Entities.Diaria.Reembolso;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Cadastro.Arquivo.Anexo.Sumario;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Diaria.Manutencao;
    using ViewModel.Diaria.Manutencao.Solicitacao.Demonstrativo;
    using ViewModel.Diaria.Solicitacao;
    using ViewModel.Diaria.Solicitacao.AguardandoPagamento.Manutencao;
    using ViewModel.Diaria.Solicitacao.Aprovacao;
    using ViewModel.Diaria.Solicitacao.Aprovacao.Manutencao;
    using ViewModel.Diaria.Solicitacao.Autorizacao;
    using ViewModel.Diaria.Solicitacao.DisponibilidadeOrcam;
    using ViewModel.Diaria.Solicitacao.DisponibilidadeOrcam.Manutencao;
    using ViewModel.Diaria.Solicitacao.Passo;
    using ViewModel.Diaria.Solicitacao.Passo.DemonstrativoDespesa;
    using ViewModel.Diaria.Solicitacao.Passo.Roteiro;
    using ViewModel.Diaria.Solicitacao.Visualizar;

    public partial class DiariaMapper
    {
        private void SolicitacaoMapper()
        {
            CreateMap<DiariaSolicitacao, ResultadoConsultaDiariaSolicitacaoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.NumeroProtocoloFormatadoSubstituida, y =>
                {
                    y.PreCondition(z => z.SolicitacaoPai?.Protocolo != null);
                    y.MapFrom(z => z.SolicitacaoPai.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.NumeroProtocoloFormatadoSubstituta, y =>
                {
                    y.PreCondition(z => z.ObterUltimaSolicitacaoSubstituta()?.Protocolo != null);
                    y.MapFrom(z => z.ObterUltimaSolicitacaoSubstituta().Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.AnoReferenciaPrimeiraDataInicioRoteiro, y =>
                {
                    y.PreCondition(z => z.RoteirosAtivos.Any());
                    y.MapFrom(z => z.RoteirosAtivos.Min(x => x.DataHoraFim).Year);
                })
                .ForMember(x => x.DataFinalUltimoRoteiro, y =>
                {
                    y.PreCondition(z => z.RoteirosAtivos.Any());
                    y.MapFrom(z => z.RoteirosAtivos.OrderBy(r => r.Numero).Last().DataHoraFim);
                })
                .ForMember(x => x.DataSolicitacaoDevolucaoValor, y =>
                {
                    y.PreCondition(z => z.DevolucaoValorValida != null);
                    y.MapFrom(z => z.DevolucaoValorValida.DataCadastro);
                })
                .ForMember(x => x.SituacaoCotacaoValorID, y =>
                {
                    y.PreCondition(z => z.DiariaCotacaoValida != null);
                    y.MapFrom(z => z.DiariaCotacaoValida.SituacaoValorID);
                })
                .ForMember(x => x.SituacaoDevolucaoValorValorID, y =>
                {
                    y.PreCondition(z => z.DevolucaoValorValida != null);
                    y.MapFrom(z => z.DevolucaoValorValida.SituacaoValorID);
                })
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => z.PessoaFisica != null ? $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}" : string.Empty))
                .ForMember(x => x.PodeSerAlterada, y => y.MapFrom(z => z.PodeSerAlterada()))
                .ForMember(x => x.PodeSerSubstituidaParaCorrecao, y => y.MapFrom(z => z.PodeSerSubstituidaParaCorrecao()))
                .ForMember(x => x.SituacaoPermiteCopia, y => y.MapFrom(z => z.SituacaoPermiteCopia()))
                .ForMember(x => x.PossuiBloqueioAtivoDeDevolucaoValor, y => y.MapFrom(z => z.PossuiBloqueioAtivo(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores)))
                .ForMember(x => x.PossuiBloqueioAtivoDePrestacaoConta, y => y.MapFrom(z => z.PossuiBloqueioAtivo(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas)));
            CreateMap<DiariaSolicitacao, DiariaSolicitacaoMenuViewModel>()
                .ForMember(x => x.PassosJaCadastrados, y => y.MapFrom(z => z.Historicos.Where(h => h.DiariaSolicitacaoHistoricoID > 0).Select(h => h.AcaoValorID).Distinct()));
            CreateMap<DiariaSolicitacao, Passo1DadosBeneficiarioViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatadoPai, y =>
                {
                    y.PreCondition(z => z.SolicitacaoPai?.Protocolo != null);
                    y.MapFrom(z => z.SolicitacaoPai.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.PessoaFisica, y =>
                {
                    y.PreCondition(z => z.PessoaFisica != null);
                    y.MapFrom(z => $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}");
                })
                .ForMember(x => x.Beneficiarios, y =>
                {
                    y.PreCondition(z => z.PessoaFisica != null);
                    y.MapFrom(z => new List<PessoaFisicaViewModel> { Mapper.Map<PessoaFisicaViewModel>(z.PessoaFisica) });
                });
            CreateMap<Passo1DadosBeneficiarioViewModel, DiariaSolicitacao>()
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => (PessoaFisica)null));
            CreateMap<DiariaSolicitacao, Passo3RoteiroViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatadoPai, y =>
                {
                    y.PreCondition(z => z.SolicitacaoPai?.Protocolo != null);
                    y.MapFrom(z => z.SolicitacaoPai.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.PessoaFisica, y =>
                {
                    y.PreCondition(z => z.PessoaFisica != null);
                    y.MapFrom(z => $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}");
                })
                .ForMember(x => x.DataInicioEventoReuniao, y =>
                {
                    y.PreCondition(z => z.DataInicioEvento.HasValue || z.AgendaReuniao != null);
                    y.MapFrom(z => z.AgendaReuniao != null ? z.AgendaReuniao.DataHoraInicio : z.DataInicioEvento);
                })
                .ForMember(x => x.Roteiros, y => y.MapFrom(z => z.RoteirosValidos));
            CreateMap<DiariaSolicitacaoRoteiro, AdicionarDiariaSolicitacaoRoteiroViewModel>()
                .ForMember(x => x.DataInicio, y => y.MapFrom(z => z.DataHoraInicio.Date))
                .ForMember(x => x.HoraInicio, y => y.MapFrom(z => z.DataHoraInicio.TimeOfDay))
                .ForMember(x => x.DataFim, y => y.MapFrom(z => z.DataHoraFim.Date))
                .ForMember(x => x.HoraFim, y => y.MapFrom(z => z.DataHoraFim.TimeOfDay))
                .ForMember(x => x.DataPrevisaoVoo, y =>
                {
                    y.PreCondition(z => z.DataPrevisaoVoo.HasValue);
                    y.MapFrom(z => z.DataPrevisaoVoo.Value.Date);
                })
                .ForMember(x => x.HoraPrevisaoVoo, y =>
                {
                    y.PreCondition(z => z.DataPrevisaoVoo.HasValue);
                    y.MapFrom(z => z.DataPrevisaoVoo.Value.TimeOfDay);
                })
                .ForMember(x => x.UFOrigemID, y =>
                {
                    y.PreCondition(z => z.MunicipioOrigem != null);
                    y.MapFrom(z => (EUF)z.MunicipioOrigem.UnidadeFederativaID);
                })
                .ForMember(x => x.UFDestinoID, y =>
                {
                    y.PreCondition(z => z.MunicipioDestino != null);
                    y.MapFrom(z => (EUF)z.MunicipioDestino.UnidadeFederativaID);
                })
                .ForMember(x => x.Distancia, y =>
                {
                    y.PreCondition(z => z.DeslocamentoTerrestre != null);
                    y.MapFrom(z => $"{z.DeslocamentoTerrestre.Quilometro} KM");
                });
            CreateMap<AdicionarDiariaSolicitacaoRoteiroViewModel, DiariaSolicitacaoRoteiro>()
                .ForMember(x => x.DataPrevisaoVoo, y => y.MapFrom(z => z.DataHoraPrevisaoVoo))
                .ForMember(x => x.MunicipioOrigem, y => y.MapFrom(z => (Municipio)null))
                .ForMember(x => x.MunicipioDestino, y => y.MapFrom(z => (Municipio)null));
            CreateMap<Passo3RoteiroViewModel, DiariaSolicitacao>()
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => (PessoaFisica)null));
            CreateMap<Passo2TipoParticipacaoViewModel, DiariaSolicitacao>()
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => (PessoaFisica)null));
            CreateMap<DiariaSolicitacao, Passo2TipoParticipacaoViewModel>()
                .ForMember(x => x.DataInicio, y => y.MapFrom(z => z.DataInicioEvento))
                .ForMember(x => x.HoraInicio, y =>
                {
                    y.PreCondition(x => x.DataInicioEvento.HasValue);
                    y.MapFrom(z => z.DataInicioEvento.Value.TimeOfDay);
                })
                .ForMember(x => x.DataFim, y => y.MapFrom(z => z.DataFimEvento))
                .ForMember(x => x.HoraFim, y =>
                {
                    y.PreCondition(x => x.DataFimEvento.HasValue);
                    y.MapFrom(z => z.DataFimEvento.Value.TimeOfDay);
                })
                .ForMember(x => x.PessoaFisica, y =>
                {
                    y.PreCondition(z => z.PessoaFisica != null);
                    y.MapFrom(z => $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}");
                })
                .ForMember(x => x.NumeroProtocoloFormatadoPai, y =>
                {
                    y.PreCondition(z => z.SolicitacaoPai?.Protocolo != null);
                    y.MapFrom(z => z.SolicitacaoPai.Protocolo.ProtocoloFormatado);
                });
            CreateMap<DiariaSolicitacao, Passo4ComplementoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatadoPai, y =>
                {
                    y.PreCondition(z => z.SolicitacaoPai?.Protocolo != null);
                    y.MapFrom(z => z.SolicitacaoPai.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.PessoaFisica, y =>
                {
                    y.PreCondition(z => z.PessoaFisica != null);
                    y.MapFrom(z => $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}");
                })
                .ForMember(x => x.DataInicioEventoReuniao, y =>
                {
                    y.PreCondition(z => z.DataInicioEvento.HasValue || z.AgendaReuniao != null);
                    y.MapFrom(z => z.AgendaReuniao != null ? z.AgendaReuniao.DataHoraInicio : z.DataInicioEvento);
                })
                .ForMember(x => x.Anexos, y =>
                {
                    y.PreCondition(z => z.Anexos.Any());
                    y.MapFrom(z => z.Anexos.Where(a => !a.Cancelado).Select(s => s.Anexo));
                })
                .ForMember(x => x.DeveInformarJustificativaComplemento, y => y.MapFrom(z => z.DeveInformarJustificativaComplemento()));
            CreateMap<Passo4ComplementoViewModel, DiariaSolicitacao>()
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => (PessoaFisica)null));
            CreateMap<DiariaSolicitacaoRoteiroCalculo, Passo6DemonstrativoDespesaRoteiroCalculoViewModel>()
                .ForMember(x => x.EspeciePagamentoValorID, y =>
                {
                    y.PreCondition(z => z.EspeciePagamento != null);
                    y.MapFrom(z => z.EspeciePagamento.EspecieValorID);
                });
            CreateMap<DiariaSolicitacaoRoteiro, Passo6DemonstrativoDespesaRoteiroViewModel>()
                .ForMember(x => x.Distancia, y =>
                {
                    y.PreCondition(z => z.DeslocamentoTerrestre != null);
                    y.MapFrom(z => $"{z.DeslocamentoTerrestre.Quilometro} KM");
                });
            CreateMap<DiariaSolicitacao, Passo6DemonstrativoDespesaViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatadoPai, y =>
                {
                    y.PreCondition(z => z.SolicitacaoPai?.Protocolo != null);
                    y.MapFrom(z => z.SolicitacaoPai.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.PessoaFisica, y =>
                {
                    y.PreCondition(z => z.PessoaFisica != null);
                    y.MapFrom(z => $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}");
                })
                .ForMember(x => x.DataInicioEventoReuniao, y =>
                {
                    y.PreCondition(z => z.DataInicioEvento.HasValue || z.AgendaReuniao != null);
                    y.MapFrom(z => z.AgendaReuniao != null ? z.AgendaReuniao.DataHoraInicio : z.DataInicioEvento);
                })
                .ForMember(x => x.Roteiros, y => y.MapFrom(z => z.RoteirosAtivos));
            CreateMap<Passo5AlcadaAprovacaoViewModel, DiariaSolicitacao>()
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => (PessoaFisica)null));
            CreateMap<DiariaSolicitacao, Passo5AlcadaAprovacaoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatadoPai, y =>
                {
                    y.PreCondition(z => z.SolicitacaoPai?.Protocolo != null);
                    y.MapFrom(z => z.SolicitacaoPai.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.PessoaFisica, y =>
                {
                    y.PreCondition(z => z.PessoaFisica != null);
                    y.MapFrom(z => $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}");
                })
                .ForMember(x => x.DataInicioEventoReuniao, y =>
                {
                    y.PreCondition(z => z.DataInicioEvento.HasValue || z.AgendaReuniao != null);
                    y.MapFrom(z => z.AgendaReuniao != null ? z.AgendaReuniao.DataHoraInicio : z.DataInicioEvento);
                });
            CreateMap<DiariaSolicitacao, ResultadoConsultaDiariaAprovacaoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Protocolo != null ? z.Protocolo.ProtocoloFormatado : string.Empty))
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => z.PessoaFisica != null ? $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}" : string.Empty))
                .ForMember(x => x.Cargo, y =>
                {
                    y.PreCondition(z => z.AlcadaAprovacao != null && z.AlcadaAprovacao.AprovadoresAtivos.Any(a => a.Ordem == z.OrdemAprovadorAtual));
                    y.MapFrom(z => z.AlcadaAprovacao.AprovadoresAtivos.First(a => a.Ordem == z.OrdemAprovadorAtual).Cargo);
                });
            CreateMap<RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel, DiariaSolicitacaoAprovacao>();
            CreateMap<DiariaSolicitacao, ResultadoConsultaDisponibilidadeOrcamDiariaViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Protocolo != null ? z.Protocolo.ProtocoloFormatado : string.Empty))
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => z.PessoaFisica != null ? $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}" : string.Empty));
            CreateMap<DiariaSolicitacao, EnviarDisponibilidadeOrcamDiariaViewModel>()
                .ForMember(x => x.Anexos, y => y.Ignore())
                .ForMember(x => x.NumeroProtocoloFormatado, y => y.MapFrom(z => z.Protocolo != null ? z.Protocolo.ProtocoloFormatado : string.Empty))
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => z.PessoaFisica != null ? $"{z.PessoaFisica.Cpf.FormatarCPF()} - {z.PessoaFisica.Nome}" : string.Empty));
            CreateMap<EnviarDisponibilidadeOrcamDiariaViewModel, DiariaSolicitacao>()
                .ForMember(x => x.PessoaFisica, y => y.MapFrom(z => (PessoaFisica)null));
            CreateMap<DiariaSolicitacaoHistorico, VisualizarDiariaSolicitacaoHistoricoViewModel>()
                .ForMember(x => x.AgendaReuniao, y =>
                {
                    y.PreCondition(x => x.AgendaReuniaoID.HasValue && x.AgendaReuniao != null);
                    y.MapFrom(z => z.AgendaReuniao.ObterDescricao());
                })
                .ForMember(x => x.HistoricoPodeSerDetalhado, y => y.MapFrom(z => z.HistoricoPodeSerDetalhado()));
            CreateMap<DiariaSolicitacaoRoteiro, VisualizarDiariaSolicitacaoRoteiroViewModel>();
            CreateMap<DiariaSolicitacaoRoteiroCalculo, VisualizarDiariaSolicitacaoRoteiroCalculoViewModel>()
                .ForMember(x => x.EspeciePagamentoValorID, y =>
                {
                    y.PreCondition(z => z.EspeciePagamento != null);
                    y.MapFrom(z => z.EspeciePagamento.EspecieValorID);
                });
            CreateMap<DiariaSolicitacaoAprovacao, VisualizarDiariaSolicitacaoAprovacaoViewModel>();
            CreateMap<DiariaDevolucaoValorItem, VisualizarDiariaDevolucaoValorItemViewModel>()
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                {
                    y.PreCondition(z => z.SumarioAnexo != null);
                    y.MapFrom(z => z.SumarioAnexo.ArquivoID);
                });
            CreateMap<DiariaDevolucaoValor, VisualizarDiariaDevolucaoValorViewModel>();
            CreateMap<DiariaPrestacaoContaItem, VisualizarDiariaPrestacaoContaItemViewModel>()
                .ForMember(x => x.AnexoRelatorioPrestacao, y =>
                {
                    y.PreCondition(x => x.AnexosRoteiro.Any());
                    y.MapFrom(z => new VisualizarAnexoViewModel { Anexos = Mapper.Map<List<SumarioAnexoViewModel>>(z.AnexosRoteiro.ToList()) });
                })
                .ForMember(x => x.MeioTransporteValorID, y =>
                {
                    y.PreCondition(z => z.Roteiro != null);
                    y.MapFrom(z => z.Roteiro.MeioTransporteValorID);
                });
            CreateMap<DiariaPrestacaoConta, VisualizarDiariaPrestacaoContaViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(x => x.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.AnexoRelatorioPrestacao, y =>
                {
                    y.PreCondition(x => x.AnexosRelatorioPrestacao.Any());
                    y.MapFrom(z => new VisualizarAnexoViewModel { Anexos = Mapper.Map<List<SumarioAnexoViewModel>>(z.AnexosRelatorioPrestacao.ToList()) });
                });
            CreateMap<DiariaReembolsoHistorico, VisualizarDiariaReembolsoHistoricoViewModel>();
            CreateMap<DiariaReembolso, VisualizarDiariaReembolsoViewModel>()
                .ForMember(x => x.Id, y =>
                {
                    y.PreCondition(x => x.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.Id);
                })
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(x => x.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                {
                    y.PreCondition(x => x.Anexo != null);
                    y.MapFrom(z => z.Anexo.ArquivoID);
                })
                .ForMember(x => x.SumarioAnexoPagamentoArquivoID, y =>
                {
                    y.PreCondition(x => x.AnexoPagamento != null);
                    y.MapFrom(z => z.AnexoPagamento.ArquivoID);
                })
                .ForMember(x => x.PodeAnalisar, y => y.MapFrom(z => z.PodeAnalisar()))
                .ForMember(x => x.PodeInformarPagamento, y => y.MapFrom(z => z.PodeInformarPagamento()));
            CreateMap<DiariaSolicitacaoAnexo, VisualizarDiariaSolicitacaoAnexoViewModel>();
            CreateMap<DiariaSolicitacaoBloqueio, VisualizarDiariaSolicitacaoBloqueioViewModel>();
            CreateMap<DiariaSolicitacao, VisualizarDiariaSolicitacaoViewModel>()
                .ForMember(x => x.ContaBancaria, y => y.MapFrom(z => z.PessoaFisica.ObterUltimaContaBancariaAtiva()))
                .ForMember(x => x.ChavePix, y => y.MapFrom(z => z.PessoaFisica.ObterUltimaChavePixAtiva()))
                .ForMember(x => x.DiariaSolicitacaoSubstitutaID, y => y.MapFrom(z => z.ObterDiariaSolicitacaoIDSubstituta()))
                .ForMember(x => x.DiariaSolicitacaoSubstitutaGuid, y => y.MapFrom(z => z.ObterDiariaSolicitacaoGuidSubstituta()))
                .ForMember(x => x.DiariaSolicitacaoPaiGuid, y => y.MapFrom(z => z.ObterDiariaSolicitacaoGuidPai()))
                .ForMember(x => x.SituacaoPermiteCopia, y => y.MapFrom(z => z.SituacaoPermiteCopia()))
                .ForMember(x => x.DeveAnalisarDevolucaoDeValores, y => y.MapFrom(z => z.DeveAnalisarDevolucaoDeValores()))
                .ForMember(x => x.Anexo, y =>
                {
                    y.PreCondition(x => x.AnexosAtivos.Any());
                    y.MapFrom(z => new VisualizarAnexoViewModel { Anexos = Mapper.Map<List<SumarioAnexoViewModel>>(z.AnexosAtivos.Select(s => s.SumarioAnexo).ToList()) });
                })
                .ForMember(x => x.ProtocoloFormatado, y =>
                {
                    y.PreCondition(x => x.ProtocoloID.HasValue && x.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.AgendaReuniao, y =>
                {
                    y.PreCondition(x => x.AgendaReuniaoID.HasValue && x.AgendaReuniao != null);
                    y.MapFrom(z => z.AgendaReuniao.ObterDescricao());
                })
                .ForMember(x => x.ValorTotalPagar, y => y.MapFrom(z => z.ObterValorTotalPagar()))
                .ForMember(x => x.PodeSerAlterada, y => y.MapFrom(z => z.PodeSerAlterada()))
                .ForMember(x => x.PodePrestarContas, y => y.MapFrom(z => z.PodePrestarContas()))
                .ForMember(x => x.PodeAnalisarPrestacaoConta, y => y.MapFrom(z => z.PodeAnalisarPrestacaoConta()))
                .ForMember(x => x.PodeAlterarSituacao, y => y.MapFrom(z => z.PodeAlterarSituacao()))
                .ForMember(x => x.PodeSolicitarDevolucaoValores, y => y.MapFrom(z => z.PodeSolicitarDevolucaoValores()))
                .ForMember(x => x.PodeCancelarDevolucaoValores, y => y.MapFrom(z => z.PodeCancelarDevolucaoValores()))
                .ForMember(x => x.PodeRealizarDevolucaoValores, y => y.MapFrom(z => z.PodeRealizarDevolucaoValores()))
                .ForMember(x => x.PodeDesbloquearBeneficiarioPorDevolucaoValor, y => y.MapFrom(z => z.PodeDesbloquearBeneficiarioPorDevolucaoValor()))
                .ForMember(x => x.PodeSolicitarReembolso, y => y.MapFrom(z => z.PodeSolicitarReembolso()))
                .ForMember(x => x.PodeInformarPagamento, y => y.MapFrom(z => z.PodeInformarPagamento()))
                .ForMember(x => x.PodeCancelarSolicitacao, y => y.MapFrom(z => z.PodeCancelarSolictacaoDiaria()));
            CreateMap<EnviarDisponibilidadeOrcamDiariaViewModel, DiariaSolicitacaoDisponibilidadeOrcamentaria>()
                .ForMember(x => x.SolicitacaoAnexo, y =>
                {
                    y.PreCondition(z => z.Anexos.Any());
                    y.MapFrom(z => new DiariaSolicitacaoAnexo(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária, z.TipoAssinaturaValorID ?? 0, z.UsuarioDeveAssinarID ?? 0));
                })
                .ForMember(x => x.PossuiDisponibilidade, y => y.MapFrom(z => z.PossuiDisponibilidade == EBoleano.SIM));
            CreateMap<DiariaSolicitacao, ResultadoConsultaAutorizacaoDiariaSolicitacaoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(x => x.ProtocoloID.HasValue && x.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                });
            CreateMap<ResultadoConsultaAutorizacaoDiariaSolicitacaoViewModel, DiariaSolicitacao>()
                .ForMember(x => x.RoteirosAtivos, y => y.Ignore());
            CreateMap<AutorizarIndeferirDiariaSolicitacaoViewModel, DiariaSolicitacao>();
            CreateMap<DiariaSolicitacao, ResultadoConsultaDiariaAguardandoPagamentoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(x => x.ProtocoloID.HasValue && x.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.DataPrimeiroTrecho, y => y.MapFrom(z => z.RoteirosAtivos.Min(r => r.DataHoraInicio)));
            CreateMap<AlterarSituacaoDiariaViewModel, DiariaSolicitacao>()
                .ForMember(x => x.Id, y => y.MapFrom(z => z.Codigo));
            CreateMap<DiariaReembolso, ResultadoConsultaAutorizacaoDiariaReembolsoViewModel>()
                .ForMember(x => x.Codigo, y =>
                {
                    y.PreCondition(x => x.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.Id);
                })
                .ForMember(x => x.PessoaFisica, y =>
                {
                    y.PreCondition(x => x.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.PessoaFisica);
                })
                .ForMember(x => x.TipoBeneficiarioValorID, y =>
                {
                    y.PreCondition(x => x.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.TipoBeneficiarioValorID);
                })
                .ForMember(x => x.TipoParticipacaoValorID, y =>
                {
                    y.PreCondition(x => x.Solicitacao != null);
                    y.MapFrom(z => z.Solicitacao.TipoParticipacaoValorID);
                })
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(x => x.Protocolo != null);
                    y.MapFrom(z => z.Protocolo.ProtocoloFormatado);
                })
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                {
                    y.PreCondition(x => x.Anexo != null);
                    y.MapFrom(z => z.Anexo.ArquivoID);
                });
            CreateMap<ResultadoConsultaAutorizacaoDiariaReembolsoViewModel, DiariaReembolso>();
            CreateMap<PessoaFisica, ResultadoConsultaDemonstrativoDiariaSolicitacaoViewModel>()
                .ForMember(x => x.Diarias, y => y.MapFrom(z => z.Diarias.Where(d => d.DataPagamento.HasValue)));

            CreateMap<InformarPagamentoDiariaViewModel, DiariaSolicitacao>();
        }
    }
}