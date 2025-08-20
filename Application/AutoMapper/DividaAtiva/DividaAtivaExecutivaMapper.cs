namespace Application.AutoMapper.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    using System.Linq;
    using ViewModel.DividaAtiva.Executiva;
    using ViewModel.DividaAtiva.Executiva.Acompanhamento;
    using ViewModel.DividaAtiva.Executiva.Manutencao;
    using ViewModel.DividaAtiva.Executiva.MemoriaCalculoPagamento;
    using ViewModel.DividaAtiva.Executiva.Peticionamento;
    using ViewModel.DividaAtiva.Executiva.Visualizar;
    using Application.ViewModel.DividaAtiva.Visualizar.Interessado;
    public partial class DividaAtivaMapper
    {
        public void MapearFaseExecutiva()
        {
            CreateMap<DividaAtivaCobrancaExecucaoFiscal, ResultadoConsultaCobrancaDividaAtivaExecutivaViewModel>()
                .ForMember(p => p.TipoProcessoValorID, o =>
                {
                    o.PreCondition(x => x.DividaAtivaCobranca?.Dividas?.FirstOrDefault() != null);
                    o.MapFrom(x => x.DividaAtivaCobranca.Dividas.First().TipoProcessoValorID);
                })
                .ForMember(p => p.CpfCnpjInteressado, o =>
                {
                    o.PreCondition(x => x.DividaAtivaCobranca?.Dividas?.FirstOrDefault()?.ObterInteressado() != null);
                    o.MapFrom(x => x.DividaAtivaCobranca.Dividas.First().ObterInteressado().CpfCnpj);
                })
                .ForMember(p => p.NomeInteressado, o =>
                {
                    o.PreCondition(x => x.DividaAtivaCobranca?.Dividas.FirstOrDefault()?.ObterInteressado() != null);
                    o.MapFrom(x => x.DividaAtivaCobranca.Dividas.First().ObterInteressado().Nome);
                })
                .ForMember(x => x.SituacaoPagamentoValorID, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobranca?.SituacaoPagamentoValorID != null);
                    y.MapFrom(z => z.DividaAtivaCobranca.SituacaoPagamentoValorID);
                });

            CreateMap<DividaAtivaCobrancaExecucaoFiscal, VisualizarDividaAtivaExecutivaInteressadoViewModel>()

                .ForMember(x => x.BoletoAcaoJudicial, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobranca?.ControlePagamentoValido?.Pagamento.TituloID != null && z.DividaAtivaCobranca?.ControlePagamentoValido?.Pagamento.Titulo != null && z.DividaAtivaCobranca.ControlePagamentoValido?.Pagamento.DividaAtivaTermoConfissao == null);
                    y.MapFrom(z => z.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.ObterBoletoBoletoDaPrimeiraParcela());
                })
                .ForMember(x => x.BoletoHonorarios, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobranca?.ControlePagamentoValido?.Pagamento.TituloHonorariosSucumbenciaID != null);
                    y.MapFrom(z => z.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.ObterBoletoBoletoDaPrimeiraParcela());
                })

                .ForMember(p => p.TipoProcessoValorID, o =>
                {
                    o.PreCondition(x => x.DividaAtivaCobranca?.Dividas?.FirstOrDefault() != null);
                    o.MapFrom(x => x.DividaAtivaCobranca.Dividas.First().TipoProcessoValorID);
                })
                .ForMember(p => p.CpfCnpjInteressado, o =>
                {
                    o.PreCondition(x => x.DividaAtivaCobranca?.Dividas?.FirstOrDefault()?.ObterInteressado() != null);
                    o.MapFrom(x => x.DividaAtivaCobranca.Dividas.First().ObterInteressado().CpfCnpj);
                })
                .ForMember(p => p.NomeInteressado, o =>
                {
                    o.PreCondition(x => x.DividaAtivaCobranca?.Dividas.FirstOrDefault()?.ObterInteressado() != null);
                    o.MapFrom(x => x.DividaAtivaCobranca.Dividas.First().ObterInteressado().Nome);
                })
                .ForMember(x => x.SituacaoPagamentoValorID, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobranca?.SituacaoPagamentoValorID != null);
                    y.MapFrom(z => z.DividaAtivaCobranca.SituacaoPagamentoValorID);
                });


            CreateMap<CadastrarProcessosFisicosCobrancaExecutivaViewModel, DividaAtivaCobrancaExecucaoFiscal>();
            CreateMap<DividaAtiva, ResultadoConsultaDividaAtivaCDAGeradaViewModel>()
                .ForMember(x => x.NumeroProtocolo, vm => vm.MapFrom(u => u.ProcessoAdministrativo.NumeroProtocoloFormatado))
                .ForMember(p => p.CpfCnpjInteressado, o =>
                {
                    o.PreCondition(x => x.ObterInteressado() != null);
                    o.MapFrom(x => x.ObterInteressado().CpfCnpj);
                })
                .ForMember(p => p.NomeInteressado, o =>
                {
                    o.PreCondition(x => x.ObterInteressado() != null);
                    o.MapFrom(x => x.ObterInteressado().Nome);
                })
                .ForMember(p => p.DataEmissao, o =>
                {
                    o.PreCondition(x => x.ObtemUltimaCDAAtiva() != null);
                    o.MapFrom(x => x.ObtemUltimaCDAAtiva().CertidaoDividaAtiva.DataEmissao);
                })
                .ForMember(p => p.Valor, o =>
                {
                    o.PreCondition(x => x.ObtemUltimaCDAAtiva() != null);
                    o.MapFrom(x => x.ObtemUltimaCDAAtiva().Valor);
                })
                .ForMember(x => x.DataVencimentoBoleto, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobrancaValida?.ControlePagamentoValido?.Pagamento?.Titulo.ObterBoletoPorParcela(1) != null);
                    y.MapFrom(z => z.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterBoletoPorParcela(1).DataVencimento);
                })
                .ForMember(x => x.SituacaoPagamentoValorID, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobrancaValida?.SituacaoPagamentoValorID != null);
                    y.MapFrom(z => z.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
                });
            CreateMap<DividaAtivaCobrancaExecucaoFiscalMovimento, VisualizarDividaAtivaCobrancaExecucaoFiscalMovimentoViewModel>()
                .ForMember(x => x.PodeSerDetalhado, t => t.MapFrom(u => u.PodeSerDetalhado()))
                .ForMember(x => x.SumarioAnexoArquivoPeticaoID, y =>
                {
                    y.PreCondition(z => z.DocumentoPeticao?.SumarioAnexo?.ArquivoID != null);
                    y.MapFrom(z => z.DocumentoPeticao.SumarioAnexo.ArquivoID);
                })
                .ForMember(p => p.OrgaoJulgadorDescricao, o =>
                {
                    o.PreCondition(x => x.OrgaoJulgadorID.HasValue);
                    o.MapFrom(x => x.OrgaoJulgador.Descricao);
                });
            CreateMap<DividaAtivaCobrancaExecucaoFiscal, VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel>()
                .ForMember(x => x.BoletoAcaoJudicial, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobranca?.ControlePagamentoValido?.Pagamento.TituloID != null && z.DividaAtivaCobranca?.ControlePagamentoValido?.Pagamento.Titulo != null && z.DividaAtivaCobranca.ControlePagamentoValido?.Pagamento.DividaAtivaTermoConfissao == null);
                    y.MapFrom(z => z.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.ObterBoletoPorParcela(1));
                })
                .ForMember(x => x.BoletoHonorarios, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobranca?.ControlePagamentoValido?.Pagamento.TituloHonorariosSucumbenciaID != null);
                    y.MapFrom(z => z.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia.ObterBoletoPorParcela(1));
                })
                .ForMember(x => x.DividaAtivaID, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobranca != null && z.DividaAtivaCobranca.Dividas.Any());
                    y.MapFrom(z => z.DividaAtivaCobranca.Dividas.Last().DividaAtivaID);
                })
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobranca != null && z.DividaAtivaCobranca.Dividas.Any(d => d.ProcessoAdministrativo != null));
                    y.MapFrom(z => z.DividaAtivaCobranca.Dividas.Last().ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.Dividas, y =>
                {
                    y.PreCondition(z => z.DividaAtivaCobranca != null && z.DividaAtivaCobranca.Dividas.Any());
                    y.MapFrom(z => z.DividaAtivaCobranca.Dividas);
                })
                 .ForMember(p => p.PessoaInteressadoID, o =>
                 {
                     o.PreCondition(x => x.ProcessoAdministrativo != null && x.ProcessoAdministrativo.InteressadosAtivos.Any());
                     o.MapFrom(x => x.ProcessoAdministrativo.InteressadosAtivos.Last().PessoaID);
                 })

                .ForMember(p => p.CpfCnpjInteressado, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo != null && x.ProcessoAdministrativo.InteressadosAtivos.Any());
                    o.MapFrom(x => x.ProcessoAdministrativo.InteressadosAtivos.Last().CpfCnpj);
                })
                .ForMember(p => p.NomeInteressado, o =>
                {
                    o.PreCondition(x => x.ProcessoAdministrativo != null && x.ProcessoAdministrativo.InteressadosAtivos.Any());
                    o.MapFrom(x => x.ProcessoAdministrativo.InteressadosAtivos.Last().Nome);
                })
                .ForMember(p => p.MemoriaCalculoCalculo, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculo != null);
                    o.MapFrom(x => x.MemoriaCalculo.Calculo);
                })
                .ForMember(p => p.MemoriaCalculoValorOriginal, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculo != null);
                    o.MapFrom(x => x.MemoriaCalculo.ValorOriginal);
                })
                .ForMember(p => p.MemoriaCalculoValorAtualizado, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculo != null);
                    o.MapFrom(x => x.MemoriaCalculo.ValorAtualizado);
                })
                .ForMember(p => p.MemoriaCalculoData, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculo != null);
                    o.MapFrom(x => x.MemoriaCalculo.DataCadastro);
                })
                .ForMember(p => p.OrgaoJulgadorDescricao, o =>
                {
                    o.PreCondition(x => x.OrgaoJulgador != null);
                    o.MapFrom(x => x.OrgaoJulgador.Descricao);
                })
                .ForMember(p => p.CDAs, o =>
                {
                    o.PreCondition(x => x.CertidoesDividaAtiva.Any());
                    o.MapFrom(x => x.CertidoesDividaAtiva);
                })
                .ForMember(p => p.Movimentos, o =>
                {
                    o.PreCondition(x => x.Movimentos.Any());
                    o.MapFrom(x => x.Movimentos);
                })
                .ForMember(x => x.PodeGerarMemoriaCalculoPagamento, y => y.MapFrom(z => z.PodeGerarMemoriaCalculoPagamento()))
                .ForMember(x => x.PodeAlterarSituacao, y => y.MapFrom(z => z.PodeAlterarSituacao()))
                .ForMember(x => x.PodeGerarBoleto, y => y.MapFrom(z => z.PodeGerarBoleto()))
                .ForMember(x => x.PodeGerarBoletoHonorariosSucumbencia, y => y.MapFrom(z => z.PodeGerarBoletoHonorariosSucumbencia()))
                .ForMember(x => x.PodeCancelarPagamento, y => y.MapFrom(z => z.DividaAtivaCobranca != null && z.DividaAtivaCobranca.PodeCancelarPagamento()));
            CreateMap<InformarDadosExecucaoFiscalViewModel, DividaAtivaCobrancaExecucaoFiscal>();
            CreateMap<DividaAtivaCobrancaExecucaoFiscal, InformarDadosExecucaoFiscalViewModel>();

            CreateMap<DividaAtivaCobrancaExecucaoFiscal, GerarPeticionamentoDividaAtivaExecutivaViewModel>()
                .ForMember(x => x.Executado, y =>
                {
                    y.PreCondition(x => x.ProcessoAdministrativo.InteressadosAtivos.Any());
                    y.MapFrom(x => x.ProcessoAdministrativo.InteressadosAtivos.Last().Pessoa);
                });
            CreateMap<ExecucaoFiscalAcompanhamentoTipo, ExecucaoFiscalAcompanhamentoTipoViewModel>();
            CreateMap<AcompanhamentoItemExecucaoFiscalViewModel, DividaAtivaExecucaoFiscalAcompanhamentoItem>();
            CreateMap<AcompanhamentoExecucaoFiscalViewModel, DividaAtivaExecucaoFiscalAcompanhamento>();
            CreateMap<CancelarAcompanhamentoExecucaoFiscalViewModel, DividaAtivaExecucaoFiscalAcompanhamento>();
            CreateMap<DividaAtivaExecucaoFiscalAcompanhamentoItem, VisualizarDividaAtivaExecucaoFiscalAcompanhamentoItemViewModel>()
                .ForMember(x => x.TipoMetadadoValorID, y =>
                {
                    y.PreCondition(x => x.Tipo != null);
                    y.MapFrom(x => x.Tipo.TipoMetadadoValorID);
                });
            CreateMap<DividaAtivaExecucaoFiscalAcompanhamento, VisualizarDividaAtivaExecucaoFiscalAcompanhamentoViewModel>();
            CreateMap<DividaAtivaCobrancaExecFiscMemoriaPagItem, VisualizarDividaAtivaCobrancaExecFiscMemoriaPagItemViewModel>()
                .ForMember(p => p.MemoriaCalculoCalculo, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculoAcompanhamento != null);
                    o.MapFrom(x => x.MemoriaCalculoAcompanhamento.Calculo);
                })
                .ForMember(p => p.MemoriaCalculoValorOriginal, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculoAcompanhamento != null);
                    o.MapFrom(x => x.MemoriaCalculoAcompanhamento.ValorOriginal);
                })
                .ForMember(p => p.MemoriaCalculoValorAtualizado, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculoAcompanhamento != null);
                    o.MapFrom(x => x.MemoriaCalculoAcompanhamento.ValorAtualizado);
                })
                .ForMember(p => p.MemoriaCalculoData, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculoAcompanhamento != null);
                    o.MapFrom(x => x.MemoriaCalculoAcompanhamento.DataCadastro);
                })
                .ForMember(p => p.DescricaoMotivo, o =>
                {
                    o.PreCondition(x => x.Motivo != null);
                    o.MapFrom(x => x.Motivo.Descricao);
                })
                .ForMember(p => p.ValorAcompanhamento, o =>
                {
                    o.PreCondition(x => x.Acompanhamento != null);
                    o.MapFrom(x => x.Acompanhamento.Decimal ?? 0);
                })
                .ForMember(p => p.TipoAcompanhamento, o =>
                {
                    o.PreCondition(x => x.Acompanhamento != null);
                    o.MapFrom(x => x.Acompanhamento.Tipo.TipoAcompanhamentoValorID);
                });
            CreateMap<DividaAtivaCobrancaExecFiscMemoriaPag, VisualizarDividaAtivaCobrancaExecFiscMemoriaPagViewModel>()
                .ForMember(p => p.MemoriaCalculoCalculoFinal, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculoFinal != null);
                    o.MapFrom(x => x.MemoriaCalculoFinal.Calculo);
                })
                .ForMember(p => p.MemoriaCalculoValorOriginalFinal, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculoFinal != null);
                    o.MapFrom(x => x.MemoriaCalculoFinal.ValorOriginal);
                })
                .ForMember(p => p.MemoriaCalculoValorAtualizadoFinal, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculoFinal != null);
                    o.MapFrom(x => x.MemoriaCalculoFinal.ValorAtualizado);
                })
                .ForMember(p => p.MemoriaCalculoValorAtualizadoAcao, o =>
                {
                    o.PreCondition(x => x.MemoriaCalculoAcao != null);
                    o.MapFrom(x => x.MemoriaCalculoAcao.ValorAtualizado);
                })
                .ForMember(p => p.Descontos, y => y.MapFrom(x => x.ItensDeDesconto))
                .ForMember(p => p.Acompanhamentos, y => y.MapFrom(x => x.ItensAcompanhamento));
            CreateMap<DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel, DividaAtivaCobrancaExecFiscMemoriaPagItem>();
            CreateMap<DividaAtivaCobrancaExecFiscMemoriaPagItem, DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel>()
                .ForMember(x => x.DescricaoMotivo, y => y.MapFrom(z => z.Motivo != null ? z.Motivo.Descricao : string.Empty));
            CreateMap<DividaAtivaCobrancaExecucaoFiscal, GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel>()
                .ForMember(p => p.MemoriaCalculoValorAtualizadoAcao, o =>
                {
                    o.PreCondition(x => x.UltimaMemoriaCalculoPagamento?.MemoriaCalculoAcao != null);
                    o.MapFrom(x => x.UltimaMemoriaCalculoPagamento.MemoriaCalculoAcao.ValorAtualizado);
                })
                .ForMember(p => p.MemoriaCalculoCalculoFinal, o =>
                {
                    o.PreCondition(x => x.UltimaMemoriaCalculoPagamento?.MemoriaCalculoFinal != null);
                    o.MapFrom(x => x.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.Calculo);
                })
                .ForMember(p => p.MemoriaCalculoValorOriginalFinal, o =>
                {
                    o.PreCondition(x => x.UltimaMemoriaCalculoPagamento?.MemoriaCalculoFinal != null);
                    o.MapFrom(x => x.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.ValorOriginal);
                })
                .ForMember(p => p.MemoriaCalculoValorAtualizadoFinal, o =>
                {
                    o.PreCondition(x => x.UltimaMemoriaCalculoPagamento?.MemoriaCalculoFinal != null);
                    o.MapFrom(x => x.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.ValorAtualizado);
                })
                .ForMember(p => p.MemoriaCalculoDataFinal, o =>
                {
                    o.PreCondition(x => x.UltimaMemoriaCalculoPagamento?.MemoriaCalculoFinal != null);
                    o.MapFrom(x => x.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.DataCadastro);
                })
                .ForMember(p => p.Descontos, o =>
                {
                    o.PreCondition(x => x.UltimaMemoriaCalculoPagamento != null);
                    o.MapFrom(x => x.UltimaMemoriaCalculoPagamento.ItensDeDescontoValido);
                })
                .ForMember(p => p.Acompanhamentos, o =>
                {
                    o.PreCondition(x => x.UltimaMemoriaCalculoPagamento != null);
                    o.MapFrom(x => x.UltimaMemoriaCalculoPagamento.ItensAcompanhamentoValido);
                })
                .ForMember(p => p.DeveInformarHonorario, y => y.MapFrom(x => !x.PossuiPagamentoHonorariosSucumbencia()));
            CreateMap<GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel, DividaAtivaCobrancaExecFiscMemoriaPag>()
                .ForMember(p => p.Itens, y => y.MapFrom(x => x.Descontos));
            CreateMap<InformarQuitacaoExecucaoFiscalViewModel, DividaAtivaCobrancaExecucaoFiscal>();
        }
    }
}