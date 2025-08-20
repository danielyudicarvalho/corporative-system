namespace Application.AutoMapper.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Commons.Util;
    using ViewModel.DividaAtiva.Visualizar;
    public partial class DividaAtivaMapper
    {
        public void MapearVisualizacao()
        {
            CreateMap<DividaAtivaCertidao, VisualizarDividaAtivaCertidaoViewModel>()
                .ForMember(x => x.Cobranca, y => y.MapFrom(z => z.Cobrancas.FirstOrDefault()))
                .ForMember(x => x.Valor, y => y.MapFrom(z => z.ObterValor()))
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento?.SumarioAnexo?.ArquivoID != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.SumarioAnexo.ArquivoID);
                })
                .ForMember(x => x.DataAssinatura, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento?.DataAssinatura != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.DataAssinatura);
                });
            CreateMap<DividaAtivaAI, VisualizarDividaAtivaAIViewModel>()
                .ForMember(x => x.QtdDiasAposTermoinicialnicioJuros, y => y.MapFrom(z => z.ObterQtdDiasAposTermoinicialnicioJuros()))
                .ForMember(x => x.NomeIrregularidadeFiscalizada, y => y.MapFrom(z => z.IrregularidadeFiscalizada != null ? z.IrregularidadeFiscalizada.Nome : string.Empty))
                .ForMember(x => x.NomeInfracaoIrregularidadeFiscalizada, y => y.MapFrom(z => z.IrregularidadeFiscalizada != null && z.IrregularidadeFiscalizada.Infracao != null ? z.IrregularidadeFiscalizada.Infracao.Nome : string.Empty))
                .ForMember(x => x.NomePenalidadeIrregularidadeFiscalizada, y => y.MapFrom(z => z.IrregularidadeFiscalizada != null && z.IrregularidadeFiscalizada.Penalidade != null ? z.IrregularidadeFiscalizada.Penalidade.Nome : string.Empty))
                .ForMember(x => x.NomeInstanciaJulgadora, y => y.MapFrom(z => z.ProcessoAIInstanciaJulgadora != null ? z.ProcessoAIInstanciaJulgadora.SiglaComDescricao : string.Empty));
            CreateMap<DividaAtivaAnuidade, VisualizarDividaAtivaAnuidadeViewModel>()
                .ForMember(x => x.TotalParcelasPagas, y =>
                {
                    y.PreCondition(z => z.AnuidadeProfissional != null || z.AnuidadeEmpresa != null);
                    y.MapFrom(z => z.AnuidadeProfissional != null ? z.AnuidadeProfissional.ParcelasValidas.Count(p => p.ParcelaEstaPaga) : z.AnuidadeEmpresa.ParcelasAtivas.Count(p => p.ParcelaEstaPaga));
                })
                .ForMember(x => x.TotalParcelasEmAberto, y =>
                {
                    y.PreCondition(z => z.ParcelasAtivas.Any() || z.AnuidadeProfissional != null || z.AnuidadeEmpresa != null);
                    y.MapFrom(z => z.ParcelasAtivas.Any() ? z.ParcelasAtivas.Count() : z.AnuidadeProfissional != null ? z.AnuidadeProfissional.TotalParcelas : z.AnuidadeEmpresa.TotalParcelas);
                });
            CreateMap<DividaAtivaAtualizacaoPasso, VisualizarDividaAtivaAtualizacaoPassoViewModel>()
                .ForMember(x => x.NomeUsuario, y =>
                {
                    y.PreCondition(z => z.Usuario != null);
                    y.MapFrom(u => u.Usuario.Nome);
                });

            CreateMap<DividaAtivaNotificacaoInscricao, VisualizarDividaAtivaNotificacaoInscricaoViewModel>()
                .ForMember(x => x.Numero, y => y.MapFrom(z => z.ObterNumero()))

                 .ForMember(x => x.SituacaoPostagemValorID, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmPostagem != null);
                    y.MapFrom(z => z.ProcessoAdmPostagem.SituacaoPostagemValorID);
                })

                .ForMember(x => x.NumeroAR, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmPostagem?.UltimoControlePostagem != null);
                    y.MapFrom(z => z.ProcessoAdmPostagem.UltimoControlePostagem.NumeroAR);
                })
                .ForMember(x => x.DataPostagemAR, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmPostagem?.UltimoControlePostagem != null);
                    y.MapFrom(z => z.ProcessoAdmPostagem.UltimoControlePostagem.DataPostagem);
                })
                .ForMember(x => x.DataRecebimentoAR, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmPostagem?.UltimoControlePostagem != null);
                    y.MapFrom(z => z.ProcessoAdmPostagem.UltimoControlePostagem.DataRecebimento);
                })
                .ForMember(x => x.DataDevolucao, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmPostagem?.UltimoControlePostagem != null);
                    y.MapFrom(z => z.ProcessoAdmPostagem.UltimoControlePostagem.DataDevolucao);
                })
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento?.SumarioAnexo?.ArquivoID != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.SumarioAnexo.ArquivoID);
                });

            CreateMap<DividaAtivaTermoInscricao, VisualizarDividaAtivaTermoInscricaoViewModel>()
                .ForMember(x => x.Numero, y => y.MapFrom(z => z.ObterNumero()))
                .ForMember(x => x.Situacao, y => y.MapFrom(z => z.Cobranca.SituacaoValorID.Descricao()))
                .ForMember(x => x.DividaAtivaID, y => y.MapFrom(z => z.Cobranca.Dividas.First().DividaAtivaID))
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento?.SumarioAnexo?.ArquivoID != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.SumarioAnexo.ArquivoID);
                });


            CreateMap<DividaAtivaCADIN, VisualizarDividaAtivaCADINViewModel>();
            CreateMap<DividaAtivaCartaCobranca, VisualizarDividaAtivaCartaCobrancaViewModel>()
                .ForMember(x => x.NumeroAR, y => y.MapFrom(z => z.ProcessoAdmPostagemID.HasValue && z.ProcessoAdmPostagem.UltimoControlePostagem != null ? z.ProcessoAdmPostagem.UltimoControlePostagem.NumeroAR : z.NumeroAR))
                .ForMember(x => x.DataPostagemAR, y => y.MapFrom(z => z.ProcessoAdmPostagemID.HasValue && z.ProcessoAdmPostagem.UltimoControlePostagem != null ? z.ProcessoAdmPostagem.UltimoControlePostagem.DataPostagem : z.DataPostagemAR))
                .ForMember(x => x.DataRecebimentoAR, y => y.MapFrom(z => z.ProcessoAdmPostagemID.HasValue && z.ProcessoAdmPostagem.UltimoControlePostagem != null ? z.ProcessoAdmPostagem.UltimoControlePostagem.DataRecebimento : z.DataRecebimentoAR))
                .ForMember(x => x.SumarioAnexoArquivoID, y =>
                {
                    y.PreCondition(z => z.ProcessoAdmDocumento?.SumarioAnexo?.ArquivoID != null);
                    y.MapFrom(z => z.ProcessoAdmDocumento.SumarioAnexo.ArquivoID);
                });
            CreateMap<DividaAtivaCobranca, VisualizarDividaAtivaCobrancaViewModel>()
                .ForMember(x => x.DividasAtivas, y =>
                {
                    y.PreCondition(z => z.Dividas.Any());
                    y.MapFrom(z => z.Dividas.Select(d => d.DividaAtivaID));
                });
            CreateMap<DividaAtivaCobrancaExecucaoFiscal, VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel>()
                .ForMember(x => x.DescricaoOrgaoJulgador, y =>
                {
                    y.PreCondition(z => z.OrgaoJulgador != null);
                    y.MapFrom(u => u.OrgaoJulgador.Descricao);
                })
                .ForMember(x => x.Cobranca, y => y.MapFrom(u => u.DividaAtivaCobranca));
            CreateMap<DividaAtivaCobrancaControlePagamento, VisualizarDividaAtivaCobrancaControlePagamentoViewModel>()
                .ForMember(x => x.NomeUsuarioAtualizacao, y => y.MapFrom(z => z.UsuarioAtualizacao != null ? z.UsuarioAtualizacao.Nome : string.Empty))
                .ForMember(x => x.TipoCobrancaValorID, y => y.MapFrom(z => z.Cobranca != null ? z.Cobranca.TipoCobrancaValorID : 0));
            CreateMap<DividaAtivaCobrancaPagamento, VisualizarDividaAtivaCobrancaPagamentoViewModel>()
                .ForMember(x => x.BoletoID, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => g.BoletoID.HasValue && !g.EhEmolumentoCartorio));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.First(g => g.BoletoID.HasValue && !g.EhEmolumentoCartorio).BoletoID);
                })
                .ForMember(x => x.NossoNumero, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null && !g.EhEmolumentoCartorio));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.First(g => g.Boleto != null && !g.EhEmolumentoCartorio).Boleto.NossoNumero);
                })
                .ForMember(x => x.Valor, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => !g.EhEmolumentoCartorio));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => !g.EhEmolumentoCartorio).Sum(g => g.ValorParaGeracaoBoleto()));
                })
                .ForMember(x => x.SituacaoBoletoValorID, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null && !g.EhEmolumentoCartorio));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.First(g => g.Boleto != null && !g.EhEmolumentoCartorio).Boleto.SituacaoValorID);
                })
                .ForMember(x => x.ValorHonorariosSucumbencia, y =>
                {
                    y.PreCondition(z => z.TituloHonorariosSucumbencia != null && z.TituloHonorariosSucumbencia.GuiasAtivas.Any());
                    y.MapFrom(z => z.TituloHonorariosSucumbencia.GuiasAtivas.Sum(g => g.ValorParaGeracaoBoleto()));
                })
                .ForMember(x => x.BoletoEmolumentoCartorioID, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => g.BoletoID.HasValue && g.EhEmolumentoCartorio));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.First(g => g.BoletoID.HasValue && g.EhEmolumentoCartorio).BoletoID);
                })
                .ForMember(x => x.NossoNumeroEmolumentoCartorio, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null && g.EhEmolumentoCartorio));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.First(g => g.Boleto != null && g.EhEmolumentoCartorio).Boleto.NossoNumero);
                })
                .ForMember(x => x.ValorEmolumentoCartorio, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => g.EhEmolumentoCartorio));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.Where(g => g.EhEmolumentoCartorio).Sum(g => g.ValorParaGeracaoBoleto()));
                })
                .ForMember(x => x.SituacaoBoletoEmolumentoCartorioValorID, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null && g.EhEmolumentoCartorio));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.First(g => g.Boleto != null && g.EhEmolumentoCartorio).Boleto.SituacaoValorID);
                })
                .ForMember(x => x.PagadorFormatado, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.First(g => g.Boleto != null).Boleto.PagadorFormatado);
                })
                .ForMember(x => x.DataVencimento, y =>
                {
                    y.PreCondition(z => z.Titulo != null && z.Titulo.GuiasAtivas.Any(g => g.Boleto != null));
                    y.MapFrom(z => z.Titulo.GuiasAtivas.First(g => g.Boleto != null).Boleto.DataVencimento);
                })

                .ForMember(x => x.DataPagamento, y =>
                {
                    y.MapFrom(z => z.ObterDataPagamentoAVista());
                })

                .ForMember(x => x.PossuiBoletoVencido, y => y.MapFrom(z => z.PossuiBoletoVencido()))
                .ForMember(x => x.PodeImprimirBoleto, y => y.MapFrom(z => z.PodeImprimirBoleto()))
                .ForMember(x => x.PodeImprimirBoletoEmolumentoCartorio, y => y.MapFrom(z => z.PodeImprimirBoletoEmolumentoCartorio()));
            CreateMap<DividaAtivaMemoriaCalculo, VisualizarDividaAtivaMemoriaCalculoViewModel>();
            CreateMap<DividaAtiva, VisualizarDividaAtivaTermoConfissaoProcessoViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(z => z.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.DividaAtivaCobrancaExecucaoFiscalID, y => y.MapFrom(z => z.DividaAtivaCobrancaValida != null && z.DividaAtivaCobrancaValida.ExecucaoFiscal != null ? z.DividaAtivaCobrancaValida.ExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID : (int?)null));
            CreateMap<DividaAtivaTermoConfissao, VisualizarDividaAtivaTermoConfissaoViewModel>()
                .ForMember(x => x.Historicos, y => y.MapFrom(z => Mapper.Map<List<VisualizarDividaAtivaTermoConfissaoHistoricoViewModel>>(z.Historicos)))
                .ForMember(x => x.Processos, y =>
                {
                    y.PreCondition(z => z.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca?.FaseValorID == EFaseDividaAtiva.Administrativa)));
                    y.MapFrom(z => Mapper.Map<List<VisualizarDividaAtivaTermoConfissaoProcessoViewModel>>(z.Pagamentos.Last().ControlesDePagamentos.Where(c => c.Cobranca.FaseValorID == EFaseDividaAtiva.Administrativa).Select(c => c.Cobranca.Dividas.First())));
                })                
                .ForMember(x => x.BoletoHonorarios, y =>
                {
                    y.PreCondition(z => z.Pagamentos.Last().TituloHonorariosSucumbencia != null);
                    y.MapFrom(z => z.Pagamentos.Last().TituloHonorariosSucumbencia.ObterBoletoBoletoDaPrimeiraParcela());
                })
                .ForMember(x => x.ExecucaoFiscal, y =>
                {
                    y.PreCondition(z => z.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca?.ExecucaoFiscal != null)));
                    y.MapFrom(z => z.Pagamentos.Last().ControlesDePagamentos.First().Cobranca.ExecucaoFiscal);
                })
                .ForMember(x => x.SituacaoPagamentoValorID, y =>
                {
                    y.PreCondition(z => z.PagamentosAtivos.Any() && z.PagamentosAtivos.First().ControlesDePagamentosAtivos.Any() && z.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca?.SituacaoPagamentoValorID != null);
                    y.MapFrom(z => z.PagamentosAtivos.First().ControlesDePagamentosAtivos.First().Cobranca.SituacaoPagamentoValorID);
                })
                .ForMember(x => x.NomeColaborador, y => y.MapFrom(z => z.Colaborador != null ? z.Colaborador.PessoaFisica.Nome : string.Empty))
                .ForMember(x => x.NomePrimeiraTestemunha, y => y.MapFrom(z => z.PrimeiraTestemunha != null ? z.PrimeiraTestemunha.Nome : string.Empty))
                .ForMember(x => x.NomeSegundaTestemunha, y => y.MapFrom(z => z.SegundaTestemunha != null ? z.SegundaTestemunha.Nome : string.Empty))
                .ForMember(x => x.NomeProcuradoEmpresa, y => y.MapFrom(z => z.RepresentanteLegal != null ? z.RepresentanteLegal.Nome : string.Empty))
                .ForMember(x => x.PodeSolicitarAssinatura, y => y.MapFrom(z => z.PodeSolicitarAssinatura()))
                .ForMember(x => x.PodeCancelar, y => y.MapFrom(z => z.PodeCancelar()))
                .ForMember(x => x.PodeGerarBoletoUnico, y => y.MapFrom(z => z.PodeGerarBoletoUnico()))
                .ForMember(x => x.PodeRescindir, y => y.MapFrom(z => z.PodeRescindir()));
            CreateMap<DividaAtivaTermoConfissaoParcela, VisualizarDividaAtivaTermoConfissaoParcelaViewModel>()
                .ForMember(x => x.PodeImprimirBoleto, y => y.MapFrom(z => z.PodeImprimirBoleto()))
                .ForMember(x => x.PodeGerarBoleto, y => y.MapFrom(z => z.PermiteGerarBoletoPorGuias()))
                .ForMember(x => x.PodeGerarBoletoIndependenteDaParcelaAnterior, y => y.MapFrom(z => z.PermiteGerarBoletoPorGuiasIndependenteDaParcelaAnterior()));
            CreateMap<DividaAtivaHistorico, VisualizarDividaAtivaHistoricoViewModel>()
                .ForMember(x => x.HistoricoPodeSerDetalhado, y => y.MapFrom(z => z.HistoricoPodeSerDetalhado()))
                .ForMember(x => x.DescricaoProcessoMotivo, y => y.MapFrom(z => z.ProcessoMotivo != null ? z.ProcessoMotivo.Descricao : string.Empty));
            CreateMap<DividaAtiva, VisualizarDividaAtivaViewModel>()
                .ForMember(x => x.NumeroProtocoloFormatado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null);
                    y.MapFrom(u => u.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.CpfCnpjInteressado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null && z.ProcessoAdministrativo.InteressadosAtivos.Any());
                    y.MapFrom(u => u.ProcessoAdministrativo.InteressadosAtivos.First().CpfCnpj);
                })
                .ForMember(x => x.NomeInteressado, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null && z.ProcessoAdministrativo.InteressadosAtivos.Any());
                    y.MapFrom(u => u.ProcessoAdministrativo.InteressadosAtivos.First().Nome);
                })
                 .ForMember(x => x.EhEmpresaOuProfissionalDoSistemaConfeaCrea, y =>
                 {
                     y.PreCondition(z => z.ProcessoAdministrativo != null && z.ProcessoAdministrativo.InteressadosAtivos.Any() && z.ProcessoAdministrativo.InteressadosAtivos.First().Pessoa != null);
                     y.MapFrom(u => u.ProcessoAdministrativo.InteressadosAtivos.First().Pessoa.EhEmpresaOuProfissionalDoSistemaConfeaCrea());
                 })
                  .ForMember(x => x.PessoaID, y =>
                  {
                      y.PreCondition(z => z.ProcessoAdministrativo != null && z.ProcessoAdministrativo.InteressadosAtivos.Any());
                      y.MapFrom(u => u.ProcessoAdministrativo.InteressadosAtivos.First().PessoaID);
                  })


                .ForMember(x => x.TitulosProfissional, y =>
                {
                    y.PreCondition(z => z.ProcessoAdministrativo != null && z.ProcessoAdministrativo.InteressadosAtivos.Any() && z.ProcessoAdministrativo.InteressadosAtivos.First().EhProfissionalSistema);
                    y.MapFrom(u => ((ProfissionalSistema)u.ProcessoAdministrativo.InteressadosAtivos.First().Pessoa).EstaInativoPeloMotivo(EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO) ? ((ProfissionalSistema)u.ProcessoAdministrativo.InteressadosAtivos.First().Pessoa).Titulos.Where(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.FINALIZADO) : ((ProfissionalSistema)u.ProcessoAdministrativo.InteressadosAtivos.First().Pessoa).TitulosAtivos);
                })
                .ForMember(x => x.CobrancasAtivas, y => y.MapFrom(z => z.CobrancasAtivas.Where(x => x.ExecucaoFiscal == null)))
                .ForMember(x => x.DividaAtivaCobrancaExecucaoFiscalID, y =>
                {
                    y.PreCondition(t => t.FaseValorID == EFaseDividaAtiva.Executiva);
                    y.MapFrom(z => z.CobrancasAtivas.First(x => x.ExecucaoFiscal != null).DividaAtivaCobrancaID);
                })
                .ForMember(x => x.PodeAtualizarSituacao, y => y.MapFrom(z => z.PodeAtualizarSituacao()))
                .ForMember(x => x.PodeGerarCartaCobranca, y => y.MapFrom(z => z.PodeGerarCartaCobranca()))
                .ForMember(x => x.PodeCancelarCartaCobranca, y => y.MapFrom(z => z.PodeCancelarCartaCobranca()))
                .ForMember(x => x.PodeInformarAnexoCartaCobranca, y => y.MapFrom(z => z.PodePodeInformarProcessoAdmDocumentoECriarVinculoDePostagemNaCartaDeCobranca()))
                .ForMember(x => x.PodeGerarNotificacaoInscricao, y => y.MapFrom(z => z.PodeGerarNotificacaoInscricao()))
                .ForMember(x => x.PodeCancelarNotificacaoInscricao, y => y.MapFrom(z => z.PodeCancelarNotificacaoInscricao()))
                .ForMember(x => x.PodeInformarAnexoNotificacaoInscricao, y => y.MapFrom(z => z.PodePodeInformarProcessoAdmDocumentoECriarVinculoDePostagemNaNotificacaoInscricao()))
                .ForMember(x => x.PodeGerarTermoInscricao, y => y.MapFrom(z => z.PodeGerarTermoInscricao()))
                .ForMember(x => x.PodeCancelarTermoInscricao, y => y.MapFrom(z => z.PodeCancelarTermoInscricao()))
                .ForMember(x => x.PodeCancelarProtesto, y => y.MapFrom(z => z.PodeCancelarProtesto()))
                .ForMember(x => x.PodeInformarAnexoTermoInscricao, y => y.MapFrom(z => z.PodePodeInformarProcessoAdmDocumentoNoTermoDeInscricao()))
                .ForMember(x => x.PodeGerarCDA, y => y.MapFrom(z => z.PodeGerarCDA()))
                .ForMember(x => x.PodeInformarAnexoCDA, y => y.MapFrom(z => z.PodeInformarAnexoCDA()))
                .ForMember(x => x.PodeCancelarCDA, y => y.MapFrom(z => z.PodeCancelarCDA()))
                .ForMember(x => x.PodeEnviarProcessoParaProtesto, y => y.MapFrom(z => z.PodeEnviarParaProtesto()))
                .ForMember(x => x.PodeInformarDataPagamentoCartorio, y => y.MapFrom(z => z.PodeInformarDataPagamentoCartorio()))
                .ForMember(x => x.PodeGerarBoletoCobrancaAdm, y => y.MapFrom(z => z.PodeGerarBoletoCobrancaAdm()))
                .ForMember(x => x.PodeGerar2ViaBoletoCobrancaAdm, y => y.MapFrom(z => z.PodeGerar2ViaBoletoCobrancaAdm()))
                .ForMember(x => x.PodeEnviarProcessoParaCADIN, y => y.MapFrom(z => z.PodeEnviarProcessoParaCADIN()))
                .ForMember(x => x.PodeInformarDataProtesto, y => y.MapFrom(z => z.PodeInformarCartorioEDataProtesto()))
                .ForMember(x => x.PodeAlterarDataTermoInicial, y => y.MapFrom(z => z.PodeAlterarDataTermoInicial()))
                .ForMember(x => x.PodeDarAndamentoNaReanaliseRealizada, y => y.MapFrom(z => z.PodeDarAndamentoNaReanaliseRealizada()))
                .ForMember(x => x.PodeCancelarPagamento, y => y.MapFrom(z => z.DividaAtivaCobrancaValida != null && z.DividaAtivaCobrancaValida.PodeCancelarPagamento()))
                .ForMember(x => x.PodeAtualizarInformacoesCADIN, y => y.MapFrom(z => z.PodeAtualizarInformacoesCADIN()));
            CreateMap<DividaAtivaTermoConfissaoHistorico, VisualizarDividaAtivaTermoConfissaoHistoricoViewModel>()
                .ForMember(x => x.NomeUsuarioCadastro,
                    y => y.MapFrom(z => z.UsuarioCadastro != null ? z.UsuarioCadastro.Nome : string.Empty))
                .ForMember(x => x.NomeColaborador,
                    y => y.MapFrom(z => z.Colaborador != null ? z.Colaborador.PessoaFisica.Nome : string.Empty))
                .ForMember(x => x.NomePrimeiraTestemunha,
                    y => y.MapFrom(z => z.PrimeiraTestemunha != null ? z.PrimeiraTestemunha.Nome : string.Empty))
                .ForMember(x => x.NomeSegundaTestemunha,
                    y => y.MapFrom(z => z.SegundaTestemunha != null ? z.SegundaTestemunha.Nome : string.Empty));
            //.ForMember(x => x.NomeProcuradoEmpresa, y => y.MapFrom(z => z.RepresentanteLegal != null ? z.RepresentanteLegal.Nome : string.Empty));
            CreateMap<DividaAtivaCobrancaMemoriaCalculo, VisualizarDividaAtivaCobrancaMemoriaCalculoViewModel>()
                .ForMember(x => x.CalculoMemoriaCalculo, y => y.MapFrom(z => z.MemoriaCalculo != null ? z.MemoriaCalculo.Calculo : string.Empty))
                .ForMember(x => x.ValorOriginalMemoriaCalculo, y => y.MapFrom(z => z.MemoriaCalculo != null ? z.MemoriaCalculo.ValorOriginal : (decimal?)null))
                .ForMember(x => x.ValorAtualizadoMemoriaCalculo, y => y.MapFrom(z => z.MemoriaCalculo != null ? z.MemoriaCalculo.ValorAtualizado : (decimal?)null))
                .ForMember(x => x.ExercicioDividaAtivaAnuidade, y => y.MapFrom(z => z.Anuidade != null ? z.Anuidade.Exercicio : (int?)null))
                .ForMember(x => x.DataTermoInicial, y => y.MapFrom(z => z.ObterDataTermoInicial()))
                .ForMember(x => x.DataPrescricao, y => y.MapFrom(z => z.ObterDataPrescricao()))
                .ForMember(x => x.DataPrescricaoDividaAtivaAnuidade, y => y.MapFrom(z => z.Anuidade != null ? z.Anuidade.DataPrescricao : (DateTime?)null))
                .ForMember(x => x.DataTermoInicialDividaAtivaAnuidade, y => y.MapFrom(z => z.Anuidade != null ? z.Anuidade.DataTermoInicial : (DateTime?)null))
                .ForMember(x => x.DataTermoInicialDividaAtivaAutoInfracao, y => y.MapFrom(z => z.AutoInfracao != null ? z.AutoInfracao.DataTermoInicial : (DateTime?)null));
            CreateMap<DividaAtivaPagamentoMemoriaCalculo, VisualizarDividaAtivaPagamentoMemoriaCalculoViewModel>();
            CreateMap<DividaAtivaTCRescindido, VisualizarDividaAtivaTCRescindidoViewModel>();
            CreateMap<DividaAtivaParcelaRescindida, VisualizarDividaAtivaParcelaRescindidaViewModel>();
            CreateMap<DividaAtivaCADINHistorico, VisualizarDividaAtivaCADINHistoricoViewModel>()
                .ForMember(x => x.HistoricoPodeSerDetalhado, y => y.MapFrom(z => z.HistoricoPodeSerDetalhado()));
        }
    }
}