namespace Application.AutoMapper
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Poco;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto;
    using global::AutoMapper;
    using System;
    using System.Linq;
    using ViewModel.Anuidade.Imprimir;
    using ViewModel.Financeiro.Boleto;
    using ViewModel.Financeiro.Boleto.BancoBrasil;
    using ViewModel.Financeiro.Boleto.ConsultaPublica;
    using ViewModel.Financeiro.Boleto.WbsBancos;
    using ViewModel.Financeiro.BoletoManual;
    public partial class FinanceiroMapper
    {
        private void BoletoMapper()
        {
            CreateMap<Boleto, ResultadoConsultaBoletoViewModel>()
                .ForMember(x => x.NossoNumero, y => y.MapFrom(z => z.NossoNumeroImpressao));
            CreateMap<TransmissaoBoletoBancoViewModel, ConsultaBoletoTransmissao>()
                .ForMember(x => x.BancoID, y =>
                {
                    y.PreCondition(z => z.EBanco.HasValue);
                    y.MapFrom(z => z.EBanco);
                });


            CreateMap<Boleto, BoletoWbsBancoViewModel>()
                .ForMember(x => x.CodigoCedente, y => y.MapFrom(z => z.Convenio.Codigo))
                .ForMember(x => x.CpfCnpjPagador, y => y.MapFrom(z => z.PagadorPessoa.CpfCnpj))
                .ForMember(x => x.NossoNumero, y => y.MapFrom(z => z.NossoNumeroImpressao))
                .ForMember(x => x.NomePagador, y => y.MapFrom(z => z.PagadorPessoa.Nome))
                .ForMember(x => x.NomeBeneficiario, y => y.MapFrom(z => z.BeneficiarioContaBancaria.Pessoa.Nome))
                .ForMember(x => x.CnpjBeneficiario, y => y.MapFrom(z => z.BeneficiarioContaBancaria.Pessoa.CpfCnpj))
                .ForMember(x => x.EnderecoCorrespondencia, y => y.MapFrom(z => z.PagadorPessoa.EnderecosValidos.First(e => e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA)));
            CreateMap<Envelope, BoletoRetornoCaixa>()
                .ForMember(x => x.CodigoTransmissaoBoletoCaixa, y => y.MapFrom(z => (ECodigoTransmissaoBoletoCaixa)z.Body.SERVICO_SAIDA.DADOS.CONTROLE_NEGOCIAL.COD_RETORNO))
                .ForMember(x => x.Mensagem, y => y.MapFrom(z => z.Body.SERVICO_SAIDA.DADOS.CONTROLE_NEGOCIAL.MSG_RETORNO ?? z.Body.SERVICO_SAIDA.DADOS.CONTROLE_NEGOCIAL.MENSAGENS.RETORNO));
            CreateMap<Boleto, BoletoViewModel>()
                .ForMember(x => x.NossoNumero, y => y.MapFrom(z => z.NossoNumeroImpressao))
                .ForMember(x => x.PermiteImpressao, y => y.MapFrom(z => z.PermiteImpressaoBoleto()))
                .ForMember(x => x.PodeCancelar, y => y.MapFrom(z => z.PodeCancelar()))
                .ForMember(x => x.PodeGerarBoletoResidual, y => y.MapFrom(z => z.PodeGerarBoletoResidual()))
                .ForMember(x => x.PodeCancelarBoletoResidual, y => y.MapFrom(z => z.PodeCancelarBoletoResidual()))
                .ForMember(x => x.PodeEmitirSegundaVia, y => y.MapFrom(z => z.PodeEmitirSegundaVia()))
                .ForMember(x => x.PodeEmitirSegundaViaParcelamentoDeAnuidade, y => y.MapFrom(z => z.PodeEmitirSegundaViaParcelamentoDeAnuidade()))
                .ForMember(x => x.NumeroParcela, mp =>
                {
                    mp.PreCondition(x => x.Guias.Any());
                    mp.MapFrom(x => x.Guias.First().NumeroParcela);
                });
            CreateMap<Boleto, VisualizarBoletoViewModel>()
                .ForMember(x => x.TituloID, y =>
                {
                    y.PreCondition(z => z.Guias.Any());
                    y.MapFrom(z => z.Guias.First().TituloID);
                })
                .ForMember(x => x.IdentificacaoARTOuProtocolo, y =>
                {
                    y.PreCondition(z => z.Guias.Any(g => g.Titulo.Arts.Any() || g.Titulo.Solicitacoes.Any()));
                    y.MapFrom(z => z.Guias.Any(g => g.Titulo.Solicitacoes.Any()) ? $"{ETipoProtocoloConsultaBoleto.Solicitação_PF__PJ.Descricao()}: {string.Join(";", z.Guias.First().Titulo.Solicitacoes.Select(s => s.Protocolo.ProtocoloFormatado))}" : $"ART: {string.Join(";", z.Guias.First().Titulo.Arts.Select(a => z.PodeExibirNumeroDaARTNaManutencao() ? a.Numero : $"Id. Pagamento {a.ArtID}"))}");
                })
                .ForMember(x => x.NumeroParcelaComTotalParcelas, y =>
                {
                    y.PreCondition(z => z.Guias.Any(g => g.Titulo != null));
                    y.MapFrom(z => $"{z.Guias.First().NumeroParcela}/{z.Guias.First().Titulo.TotalParcelas}");
                })
                .ForMember(x => x.NumeroRemessa, y =>
                {
                    y.PreCondition(z => z.Remessa != null);
                    y.MapFrom(z => z.NossoNumeroImpressao);
                })
                .ForMember(x => x.DataPagamento, y =>
                {
                    y.PreCondition(z => z.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).HasValue || z.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE).HasValue);
                    y.MapFrom(z => z.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).HasValue ? z.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) : z.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE));
                })
                .ForMember(x => x.ValorPago, y =>
                {
                    y.PreCondition(z => z.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).HasValue || z.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE).HasValue);
                    y.MapFrom(z => z.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).HasValue ? z.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) : z.ObterValorPago(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE));
                })
                .ForMember(x => x.PodeEmitirSegundaViaParcelamentoDeAnuidade, y => y.MapFrom(z => z.PodeEmitirSegundaViaParcelamentoDeAnuidade()))
                .ForMember(x => x.CriteriosCobrancas, y =>
                {
                    y.MapFrom(z => z.GuiasComSituacao(ESituacaoGuia.ATIVO).Any() ?
                        z.GuiasComSituacao(ESituacaoGuia.ATIVO).GroupBy(g => g.CriterioCobrancaID).Select(g => g.First().CriterioCobranca.TipoCriterioCobranca.Descricao).Distinct() :
                        z.Guias.GroupBy(g => g.CriterioCobrancaID).Select(g => g.First().CriterioCobranca.TipoCriterioCobranca.Descricao).Distinct());
                })
                .ForMember(x => x.NumeroProtocoloFormatadoConfissaoDivida, y =>
                {
                    y.PreCondition(z => z.ParcelasProcessoAiConfissao.Any());
                    y.MapFrom(z => z.ParcelasProcessoAiConfissao.First().ConfissaoDivida.ProcessoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado);
                })
                .ForMember(x => x.JulgamentosProcessoAI, y =>
                {
                    y.PreCondition(z => z.Guias.Any(g => g.Titulo.JulgamentosProcessoAI.Any()));
                    y.MapFrom(z => z.Guias.First(g => g.Titulo.JulgamentosProcessoAI.Any()).Titulo.JulgamentosProcessoAI.Select(ai => ai.ProcessoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado));
                })
                .ForMember(x => x.AutosInfracao, y =>
                {
                    y.PreCondition(z => z.Guias.Any(g => g.Titulo.AutosInfracao.Any()));
                    y.MapFrom(z => z.Guias.First(g => g.Titulo.AutosInfracao.Any()).Titulo.AutosInfracao.Select(ai => ai.Protocolo.ProtocoloFormatado));
                })
                .ForMember(x => x.NovoNossoNumero, y =>
                {
                    y.PreCondition(z => z.Guias.Any(g => g.BoletoSubstitutoID.HasValue));
                    y.MapFrom(z => z.Guias.First(g => g.BoletoSubstitutoID.HasValue).BoletoSubstituto.NossoNumeroImpressao);
                })
                .ForMember(x => x.PodeCancelarBaixaPorRetornoOnLine, y => y.MapFrom(z => z.PodeCancelarBaixaPorRetornoOnLine()))
                .ForMember(x => x.UsuarioCadastro, y => y.MapFrom(z => z.ObterUsuarioCadastro()))
                .ForMember(x => x.NossoNumero, y => y.MapFrom(z => z.NossoNumeroImpressao))
                .ForMember(x => x.PermiteImpressao, y => y.MapFrom(z => z.PermiteImpressaoBoleto()))
                .ForMember(x => x.EstaVencido, y => y.MapFrom(z => z.EstaVencido()))
                .ForMember(x => x.PodeCancelar, y => y.MapFrom(z => z.PodeCancelar()))
                .ForMember(x => x.PodeGerarBoletoResidual, y => y.MapFrom(z => z.PodeGerarBoletoResidual()))
                .ForMember(x => x.PodeCancelarBoletoResidual, y => y.MapFrom(z => z.PodeCancelarBoletoResidual()))
                .ForMember(x => x.PodeEmitirSegundaVia, y => y.MapFrom(z => z.PodeEmitirSegundaVia()))
                .ForMember(x => x.PodeSerBaixadoPorRetornoBancario, y => y.MapFrom(z => z.PodeSerBaixadoPorRetornoBancario()))
                .ForMember(x => x.NumeroParcela, mp =>
                {
                    mp.PreCondition(x => x.Guias.Any());
                    mp.MapFrom(x => x.Guias.First().NumeroParcela);
                })
                .ForMember(x => x.BancoID, mp =>
                {
                    mp.PreCondition(x => x.BeneficiarioContaBancaria != null);
                    mp.MapFrom(x => x.BeneficiarioContaBancaria.BancoID);
                });
            CreateMap<BoletoViewModel, Boleto>();
            CreateMap<BoletoManualViewModel, BoletoManual>();
            CreateMap<ConsultaBoletoManualViewModel, ConsultaBoletoManual>();
            CreateMap<ConsultaBoletoBaixadoViewModel, ConsultaBoletoBaixadoPoco>();
            CreateMap<ConsultaBoletoBaixadoPoco, ConsultaBoletoBaixadoViewModel>();
            CreateMap<Boleto, ResultadoConsultaPublicaBoletoViewModel>()
                .ForMember(x => x.PermiteImpressao, y => y.MapFrom(z => z.PermiteImpressaoBoleto()))
                .ForMember(x => x.NumeroParcelaComTotalParcelas, y =>
                {
                    y.PreCondition(z => z.Guias.Any(g => g.Titulo != null));
                    y.MapFrom(z => $"{z.Guias.First().NumeroParcela}/{z.Guias.First().Titulo.TotalParcelas}");
                });
            CreateMap<Boleto, BoletoImpressaoAnuidadeViewModel>()
                .ForMember(x => x.NumeroParcela, mp =>
                {
                    mp.PreCondition(x => x.Guias.Any());
                    mp.MapFrom(x => x.Guias.First().NumeroParcela);
                })
                .ForMember(x => x.PermiteImpressao, y => y.MapFrom(z => z.PermiteImpressaoBoletoAnuidade()))
                .ForMember(x => x.PodeGerarBoletoResidual, y => y.MapFrom(z => z.PodeGerarBoletoResidualAnuidade()))
                .ForMember(x => x.PodeCancelarBoletoResidual, y => y.MapFrom(z => z.PodeCancelarBoletoResidual()))
                .ForMember(x => x.PodeEmitirSegundaVia, y => y.MapFrom(z => z.PodeEmitirSegundaViaAnuidade()))
                .ForMember(x => x.PodeEmitirSegundaViaParcelamentoDeAnuidade, y => y.MapFrom(z => z.PodeEmitirSegundaViaParcelamentoDeAnuidade()));
            CreateMap<Boleto, BoletoNet.Boleto>()
                .ForMember(x => x.Cedente, y =>
                {
                    y.PreCondition(z => z.BeneficiarioContaBancaria?.Pessoa != null);
                    y.MapFrom(z => new BoletoNet.Cedente(new BoletoNet.ContaBancaria
                    {
                        OperacaConta = "OPE",
                        Agencia = !string.IsNullOrWhiteSpace(z.BeneficiarioContaBancaria.AgenciaNumero) ? z.BeneficiarioContaBancaria.AgenciaNumero.Trim() : null,
                        DigitoAgencia = !string.IsNullOrWhiteSpace(z.BeneficiarioContaBancaria.AgenciaDigito) ? z.BeneficiarioContaBancaria.AgenciaDigito.Trim() : null,
                        Conta = !string.IsNullOrWhiteSpace(z.BeneficiarioContaBancaria.ContaNumero) ? z.BeneficiarioContaBancaria.ContaNumero.Trim() : null,
                        DigitoConta = !string.IsNullOrWhiteSpace(z.BeneficiarioContaBancaria.ContaDigito) ? z.BeneficiarioContaBancaria.ContaDigito.Trim() : null,
                    })
                    {
                        CPFCNPJ = z.BeneficiarioContaBancaria.Pessoa.CpfCnpj.FormatarIeCpfCnpj(),
                        Nome = z.BeneficiarioContaBancaria.Pessoa is PessoaJuridica ? ((PessoaJuridica)z.BeneficiarioContaBancaria.Pessoa).RazaoSocial : z.BeneficiarioContaBancaria.Pessoa.Nome,
                        Codigo = z.Convenio.Codigo.ToString(),
                        Convenio = z.Convenio.Codigo
                    });
                })
                .ForMember(x => x.DataProcessamento, y => y.MapFrom(z => z.Guias.First().DataCadastro))
                .ForMember(x => x.ValorBoleto, y => y.MapFrom(z => z.Valor))
                .ForMember(x => x.Carteira, y => y.MapFrom(z => z.CarteiraCobrancaValorID.ToString()))
                .ForMember(x => x.NumeroDocumento, y => y.MapFrom(z => z.BoletoID))
                .ForMember(x => x.NumeroParcela, y =>
                {
                    y.PreCondition(z => z.GuiasComSituacao(ESituacaoGuia.ATIVO).Any());
                    y.MapFrom(z => z.GuiasComSituacao(ESituacaoGuia.ATIVO).First().NumeroParcela);
                })
                .ForMember(x => x.Banco, y => y.MapFrom(z => new BoletoNet.Banco(z.BeneficiarioContaBancaria.Banco.Codigo.StrToInt32())))
                .ForMember(x => x.LocalPagamento, y => y.MapFrom(z => "PREFERENCIALMENTE NAS CASAS LOTÉRICAS ATÉ O VALOR LIMITE"))
                .ForMember(x => x.Sacado, y =>
                {
                    y.PreCondition(z => z.PagadorPessoa != null);
                    y.MapFrom(z => new BoletoNet.Sacado(z.PagadorPessoa.CpfCnpj.FormatarIeCpfCnpj(), z.PagadorPessoa.Nome.ToUpper(), Mapper.Map<BoletoNet.Endereco>(z.PagadorPessoa.ObterEnderecoCorrespondencia())));
                })
                .ForMember(x => x.Remessa, y => y.MapFrom(z => new BoletoNet.Remessa { TipoDocumento = z.CarteiraCobrancaValorID == ECarteiraCobranca.RG ? "1" : "2", CodigoOcorrencia = string.Empty }));
            CreateMap<Boleto, BoletoNet.BoletoBancario>()
                .ForMember(x => x.CodigoBanco, y =>
                {
                    y.PreCondition(z => z.BeneficiarioContaBancaria?.Banco != null);
                    y.MapFrom(z => Convert.ToInt16(z.BeneficiarioContaBancaria.Banco.Codigo));
                })
                .ForMember(x => x.Boleto, y => y.MapFrom(z => z));
            CreateMap<BoletoBancoBrasilLista, ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel>();

            CreateMap<Boleto, ResultadoBoletoEmAbertoViewModel>();
        }
    }
}