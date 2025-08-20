namespace Application.AutoMapper
{
    using BoletoNet;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Entities.Anuidade.Poco;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Poco;
    using global::AutoMapper;
    using System;
    using System.Linq;
    using ViewModel.Anuidade;
    using ViewModel.Anuidade.BaixaAnuidadeOutroCrea;
    using ViewModel.Anuidade.Cobranca.Gerar.Individual;
    using ViewModel.Anuidade.Empresa;
    using ViewModel.Anuidade.Profissional;
    using ViewModel.Financeiro;
    using ViewModel.Financeiro.ContaBancaria;
    using ViewModel.Financeiro.INPC;
    using ViewModel.Financeiro.Pix;
    using ViewModel.Financeiro.Remessa;
    using ViewModel.Financeiro.TitulosReceber;
    using ArquivoRetornoCaixa = Domain.Logic.Entities.Financeiro.ArquivoRetornoCaixa;
    using ContaBancaria = Domain.Logic.Entities.Financeiro.ContaBancaria;
    using Endereco = BoletoNet.Endereco;
    using Remessa = Domain.Logic.Entities.Financeiro.Remessa;

    public partial class FinanceiroMapper : Profile
    {
        public FinanceiroMapper()
        {
            BoletoMapper();
            TituloMapper();


            CreateMap<CriterioCobranca, CriterioCobrancaViewModel>();            

            CreateMap<Domain.Logic.Entities.Cadastro.Endereco, Endereco>()
                .ForMember(x => x.End, y => y.MapFrom(z => !string.IsNullOrWhiteSpace(z.CaixaPostal) ? $"Caixa Postal: {z.CaixaPostal}" : z.Logradouro))
                .ForMember(x => x.Cidade, y => y.MapFrom(z => z.Municipio.Nome))
                .ForMember(x => x.CEP, y => y.MapFrom(z => z.Cep))
                .ForMember(x => x.UF, y => y.MapFrom(z => z.Municipio.UnidadeFederativa.UF));
            CreateMap<BaixaManualViewModel, BaixaManualPoco>();
            CreateMap<ConsultaINPCViewModel, INPC>()
                .ForMember(x => x.SituacaoValorID, mp =>
                {
                    mp.Condition(x => x.SituacaoValorID != null && x.SituacaoValorID != 0);
                    mp.MapFrom(x => x.SituacaoValorID);
                })
                .ForMember(x => x.AnoReferencia, mp =>
                {
                    mp.Condition(x => x.AnoReferencia != null && x.AnoReferencia != 0);
                    mp.MapFrom(x => x.AnoReferencia);
                })
                .ForMember(x => x.MesReferencia, mp =>
                {
                    mp.Condition(x => x.MesReferencia != null && x.MesReferencia != 0);
                    mp.MapFrom(x => x.MesReferencia);
                });
            CreateMap<INPCViewModel, INPC>()
                .ForMember(x => x.AnoReferencia, mp =>
                {
                    mp.Condition(x => x.AnoReferencia != null && x.AnoReferencia != 0);
                    mp.MapFrom(x => x.AnoReferencia);
                })
                .ForMember(x => x.MesReferencia, mp =>
                {
                    mp.Condition(x => x.MesReferencia != null && x.MesReferencia != 0);
                    mp.MapFrom(x => x.MesReferencia);
                });
            CreateMap<ConsultaRemessaViewModel, Remessa>();
            CreateMap<ConsultaAnuidadeViewModel, ConsultaAnuidade>();
            CreateMap<ConsultaAnuidade, ConsultaAnuidadeViewModel>();
            CreateMap<SolicitacaoBaixaAnuidadeParcelaHistoricoViewModel, SolicitacaoBaixaAnuidadeParcelaHistorico>();
            CreateMap<SolicitacaoBaixaAnuidadeParcelaHistorico, SolicitacaoBaixaAnuidadeParcelaHistoricoViewModel>();
            CreateMap<SolicitacaoBaixaAnuidadeParcelaViewModel, SolicitacaoBaixaAnuidadeParcela>();
            CreateMap<SolicitacaoBaixaAnuidadeParcela, SolicitacaoBaixaAnuidadeParcelaViewModel>();
            CreateMap<SolicitacaoBaixaAnuidadeViewModel, SolicitacaoBaixaAnuidade>();
            CreateMap<SolicitacaoBaixaAnuidade, SolicitacaoBaixaAnuidadeViewModel>();
            CreateMap<InserirSolicitacaoBaixaAnuidadeViewModel, SolicitacaoBaixaAnuidade>()
                .ForMember(x => x.Anos, y =>
                {
                    y.Condition(z => z.Anos.Any());
                    y.MapFrom(z => z.Anos.Select(a => new SolicitacaoBaixaAnuidadeAno { Ano = a }).ToList());
                });
            CreateMap<SolicitacaoBaixaAnuidade, InserirSolicitacaoBaixaAnuidadeViewModel>();
            CreateMap<SolicitacaoBaixaAnuidadeAnoViewModel, SolicitacaoBaixaAnuidadeAno>();
            CreateMap<SolicitacaoBaixaAnuidadeAno, SolicitacaoBaixaAnuidadeAnoViewModel>();
            CreateMap<ConsultaSolicitacaoBaixaAnuidadeViewModel, ConsultaSolicitacaoBaixaAnuidadePoco>();
            CreateMap<InformarPagamentoParcelaViewModel, SolicitacaoBaixaAnuidade>();
            CreateMap<AprovarSolicitacaoBaixaAnuidadeViewModel, SolicitacaoBaixaAnuidade>();
            CreateMap<RemessaViewModel, RemessaQuantidade>();
            CreateMap<ParcelaAnuidadePoco, ParcelarAnuidadeViewModel>();
            CreateMap<ParcelarAnuidadeViewModel, ParcelaAnuidadePoco>();
            CreateMap<RenegociarAnuidadeViewModel, RenegociarAnuidadePoco>();
            CreateMap<RenegociarAnuidadePoco, RenegociarAnuidadeViewModel>();
            CreateMap<AnuidadeProfissionalViewModel, AnuidadeProfissional>();
            CreateMap<AnuidadeProfissional, AnuidadeProfissionalViewModel>()
                .ForMember(x => x.QuantidadeExerciciosEmAberto, y => y.MapFrom(z => z.ProfissionalSistema.QuantidadeDeExerciciosEmAberto()))
                .ForMember(x => x.PodeImprimir, y => y.MapFrom(z => z.PodeImprimir()))
                .ForMember(x => x.PermiteGerarBoletoPorGuias, y => y.MapFrom(z => z.PermiteGerarBoletoPorGuias()))
                .ForMember(x => x.Parcelas, y => y.MapFrom(z => z.ParcelasValidas));
            CreateMap<AnuidadeProfissional, GerarCobrancaIndividualAnuidadeProfissionalViewModel>();
            CreateMap<AnuidadeProfissionalParcelaViewModel, AnuidadeProfissionalParcela>();
            CreateMap<AnuidadeProfissionalParcela, AnuidadeProfissionalParcelaViewModel>()
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ObtarValorDevido()))
                .ForMember(x => x.PermiteGerarBoletoPorGuias, y => y.MapFrom(z => z.PermiteGerarBoletoPorGuias()));
            CreateMap<AnuidadeProfissionalParcela, GerarCobrancaIndividualAnuidadeParcelaProfissionalViewModel>()
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ObtarValorDevido()));
            CreateMap<AnuidadeEmpresaViewModel, AnuidadeEmpresa>();
            CreateMap<AnuidadeEmpresa, AnuidadeEmpresaViewModel>()
                .ForMember(x => x.QuantidadeExerciciosEmAberto, y => y.MapFrom(z => z.EmpresaSistema.QuantidadeDeExerciciosEmAberto()))
                .ForMember(x => x.PodeImprimir, y => y.MapFrom(z => z.PodeImprimir()))
                .ForMember(x => x.PermiteGerarBoletoPorGuias, y => y.MapFrom(z => z.PermiteGerarBoletoPorGuias()))
                .ForMember(x => x.Parcelas, y => y.MapFrom(z => z.ParcelasAtivas));
            CreateMap<AnuidadeEmpresaParcelaViewModel, AnuidadeEmpresaParcela>();
            CreateMap<AnuidadeEmpresaParcela, AnuidadeEmpresaParcelaViewModel>()
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ObtarValorDevido()));
            CreateMap<AnuidadeEmpresa, GerarCobrancaIndividualAnuidadeEmpresaViewModel>();
            CreateMap<AnuidadeEmpresaParcela, GerarCobrancaIndividualAnuidadeParcelaEmpresaViewModel>()
                .ForMember(x => x.ValorDevido, y => y.MapFrom(z => z.ObtarValorDevido()));
            CreateMap<FaixaCriterioCobrancaViewModel, FaixaCriterioCobranca>();
            CreateMap<FaixaCriterioCobranca, FaixaCriterioCobrancaViewModel>();
            CreateMap<TipoCriterioCobrancaViewModel, TipoCriterioCobranca>();
            CreateMap<TipoCriterioCobranca, TipoCriterioCobrancaViewModel>();
            CreateMap<ContaBancaria, ResultadoConsultaContaBancariaViewModel>()
                .ForMember(x => x.NomeBanco, y => y.MapFrom(z => z.Banco.Nome));
            CreateMap<NovaContaBancariaViewModel, ContaBancaria>();
            CreateMap<ChavePix, ResultadoConsultaChavePixViewModel>();
            CreateMap<NovaChavePixViewModel, ChavePix>()
                .ForMember(x => x.Chave, y =>
                {
                    y.PreCondition(z => !string.IsNullOrWhiteSpace(z.Chave));
                    y.MapFrom(z => new[] { ETipoChavePixTela.CPF, ETipoChavePixTela.CNPJ, ETipoChavePixTela.Telefone }.Contains(z.TipoValorID ?? 0) ? z.Chave.RemoveMascara().RemoveEspacoVazio() : z.Chave);
                })
                .ForMember(x => x.TipoValorID, y =>
                {
                    y.PreCondition(z => z.TipoValorID.HasValue);
                    y.MapFrom(z => new[] { ETipoChavePixTela.CPF, ETipoChavePixTela.CNPJ }.Contains(z.TipoValorID ?? 0) ? ETipoChavePix.CPF__CNPJ : (ETipoChavePix)z.TipoValorID);
                });

            CreateMap<DetalheRetornoCNAB240, ArquivoRetornoCaixa>()
                //SegmentoE
                .ForMember(x => x.SegmentoEAgenciaMantenedoraConta, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.AgenciaMantenedoraConta);
                })
                .ForMember(x => x.SegmentoECategoriaLancamento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.CategoriaLancamento.Descricao());
                })
                .ForMember(x => x.SegmentoECodigoBanco, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.CodigoBanco);
                })
                .ForMember(x => x.SegmentoECodigoConvenioBanco, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.CodigoConvenioBanco);
                })
                .ForMember(x => x.SegmentoECodigoHistorico, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.CodigoHistorico);
                })
                .ForMember(x => x.SegmentoEComplementoLancamento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.ComplementoLancamento);
                })
                .ForMember(x => x.SegmentoEDataContabil, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null && x.SegmentoE.DataContabil != DateTime.MinValue);
                    mp.MapFrom(x => x.SegmentoE.DataContabil);
                })
                .ForMember(x => x.SegmentoEDataLancamento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null && x.SegmentoE.DataLancamento != DateTime.MinValue);
                    mp.MapFrom(x => x.SegmentoE.DataLancamento);
                })
                .ForMember(x => x.SegmentoEDigitoVerificadorAgencia, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.DigitoVerificadorAgencia);
                })
                .ForMember(x => x.SegmentoEDigitoVerificadorAgenciaConta, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.DigitoVerificadorAgenciaConta);
                })
                .ForMember(x => x.SegmentoEDigitoVerificadorConta, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.DigitoVerificadorConta);
                })
                .ForMember(x => x.SegmentoEHistoricoLancamento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.HistoricoLancamento);
                })
                .ForMember(x => x.SegmentoEIdentificacaoIsencaoCpmf, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.IdentificacaoIsencaoCpmf.Descricao());
                })
                .ForMember(x => x.SegmentoELoteServico, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.LoteServico);
                })
                .ForMember(x => x.SegmentoENaturezaLancamento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.NaturezaLancamento);
                })
                .ForMember(x => x.SegmentoENomeEmpresa, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.NomeEmpresa);
                })
                .ForMember(x => x.SegmentoENumeroContaCorrente, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.NumeroContaCorrente.ToString());
                })
                .ForMember(x => x.SegmentoENumeroDocumentoComplemento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.NumeroDocumentoComplemento);
                })
                .ForMember(x => x.SegmentoENumeroInscricaoCliente, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.NumeroInscricaoCliente.ToString());
                })
                .ForMember(x => x.SegmentoENumeroRegistro, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.NumeroRegistro);
                })
                .ForMember(x => x.SegmentoESegmento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.Segmento);
                })
                .ForMember(x => x.SegmentoETipoComplementoLancamento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.TipoComplementoLancamento.Descricao());
                })
                .ForMember(x => x.SegmentoETipoInscricaoCliente, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.TipoInscricaoCliente.Descricao());
                })
                .ForMember(x => x.SegmentoETipoLancamento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.TipoLancamento.Descricao());
                })
                .ForMember(x => x.SegmentoETipoRegistro, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.TipoRegistro);
                })
                .ForMember(x => x.SegmentoEUsoExclusivoFebrabanCnab, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.UsoExclusivoFebrabanCnab);
                })
                .ForMember(x => x.SegmentoEUsoExclusivoFebrabanCnab2, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.UsoExclusivoFebrabanCnab2);
                })
                .ForMember(x => x.SegmentoEValorLancamento, mp =>
                {
                    mp.Condition(x => x.SegmentoE != null);
                    mp.MapFrom(x => x.SegmentoE.ValorLancamento);
                })
                //SegmentoT
                .ForMember(x => x.SegmentoTAgencia, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.Agencia);
                })
                .ForMember(x => x.SegmentoTCodigoBanco, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.CodigoBanco);
                })
                .ForMember(x => x.SegmentoTCodigoCarteira, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.CodigoCarteira);
                })
                .ForMember(x => x.SegmentoTCodigoMovimento, mp =>
                {
                    mp.Condition(x => x.SegmentoT?.CodigoMovimento != null);
                    mp.MapFrom(x => x.SegmentoT.CodigoMovimento.Descricao);
                })
                .ForMember(x => x.SegmentoTCodigoRejeicao, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.CodigoRejeicao);
                })
                .ForMember(x => x.SegmentoTConta, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.Conta.ToString());
                })
                .ForMember(x => x.SegmentoTDACAgenciaConta, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.DACAgenciaConta);
                })
                .ForMember(x => x.SegmentoTDataVencimento, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null && x.SegmentoT.DataVencimento != DateTime.MinValue);
                    mp.MapFrom(x => x.SegmentoT.DataVencimento);
                })
                .ForMember(x => x.SegmentoTDigitoAgencia, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.DigitoAgencia);
                })
                .ForMember(x => x.SegmentoTDigitoConta, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.DigitoConta);
                })
                .ForMember(x => x.SegmentoTIdCodigoMovimento, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.idCodigoMovimento);
                })
                .ForMember(x => x.SegmentoTIdentificacaoTituloEmpresa, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.IdentificacaoTituloEmpresa);
                })
                .ForMember(x => x.SegmentoTNomeSacado, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.NomeSacado);
                })
                .ForMember(x => x.SegmentoTNossoNumero, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.NossoNumero);
                })
                .ForMember(x => x.SegmentoTNossoNumeroDigitoModulo11, mp =>
                {
                    mp.PreCondition(x => !string.IsNullOrWhiteSpace(x.SegmentoT?.NossoNumero));
                    mp.MapFrom(x => x.SegmentoT.NossoNumero + Funcoes.DigitoModulo11(Convert.ToInt64(x.SegmentoT.NossoNumero)));
                })
                .ForMember(x => x.SegmentoTNumeroDocumento, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.NumeroDocumento);
                })
                .ForMember(x => x.SegmentoTNumeroInscricao, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.NumeroInscricao);
                })
                .ForMember(x => x.SegmentoTRegistro, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.Registro);
                })
                .ForMember(x => x.SegmentoTTipoInscricao, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.TipoInscricao);
                })
                .ForMember(x => x.SegmentoTUsoFebraban, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.UsoFebraban);
                })
                .ForMember(x => x.SegmentoTValorTarifas, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.ValorTarifas);
                })
                .ForMember(x => x.SegmentoTValorTitulo, mp =>
                {
                    mp.Condition(x => x.SegmentoT != null);
                    mp.MapFrom(x => x.SegmentoT.ValorTitulo);
                })
                //SegmentoU
                .ForMember(x => x.SegmentoUCodigoOcorrencia, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.CodigoOcorrencia);
                })
                .ForMember(x => x.SegmentoUCodigoOcorrenciaSacado, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.CodigoOcorrenciaSacado);
                })
                .ForMember(x => x.SegmentoUDataCredito, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null && x.SegmentoU.DataCredito != DateTime.MinValue);
                    mp.MapFrom(x => x.SegmentoU.DataCredito);
                })
                .ForMember(x => x.SegmentoUDataOcorrencia, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null && x.SegmentoU.DataOcorrencia != DateTime.MinValue);
                    mp.MapFrom(x => x.SegmentoU.DataOcorrencia);
                })
                .ForMember(x => x.SegmentoUDataOcorrenciaSacado, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null && x.SegmentoU.DataOcorrenciaSacado != DateTime.MinValue);
                    mp.MapFrom(x => x.SegmentoU.DataOcorrenciaSacado);
                })
                .ForMember(x => x.SegmentoUJurosMultaEncargos, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.JurosMultaEncargos);
                })
                .ForMember(x => x.SegmentoURegistro, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.Registro);
                })
                .ForMember(x => x.SegmentoUServico_Codigo_Movimento_Retorno, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.Servico_Codigo_Movimento_Retorno);
                })
                .ForMember(x => x.SegmentoUValorAbatimentoConcedido, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.ValorAbatimentoConcedido);
                })
                .ForMember(x => x.SegmentoUValorDescontoConcedido, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.ValorDescontoConcedido);
                })
                .ForMember(x => x.SegmentoUValorIOFRecolhido, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.ValorIOFRecolhido);
                })
                .ForMember(x => x.SegmentoUValorLiquidoASerCreditado, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.ValorLiquidoASerCreditado);
                })
                .ForMember(x => x.SegmentoUValorOcorrenciaSacado, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.ValorOcorrenciaSacado);
                })
                .ForMember(x => x.SegmentoUValorOutrasDespesas, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.ValorOutrasDespesas);
                })
                .ForMember(x => x.SegmentoUValorOutrosCreditos, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.ValorOutrosCreditos);
                })
                .ForMember(x => x.SegmentoUValorPagoPeloSacado, mp =>
                {
                    mp.Condition(x => x.SegmentoU != null);
                    mp.MapFrom(x => x.SegmentoU.ValorPagoPeloSacado);
                })
                //SegmentoW
                .ForMember(x => x.SegmentoWCodigoErro, mp =>
                {
                    mp.Condition(x => x.SegmentoW != null);
                    mp.MapFrom(x => x.SegmentoW.CodigoErro);
                })
                //SegmentoY
                .ForMember(x => x.SegmentoYAgenciaBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.AgenciaBeneficiario);
                })
                .ForMember(x => x.SegmentoYAgenciaMantenedora, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.AgenciaMantenedora);
                })
                .ForMember(x => x.SegmentoYBairroSacador, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.BairroSacador);
                })
                .ForMember(x => x.SegmentoYCEPSacador, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.CEPSacador);
                })
                .ForMember(x => x.SegmentoYCidadeSacador, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.CidadeSacador);
                })
                .ForMember(x => x.SegmentoYCodigoAgenciaBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.CodigoAgenciaBeneficiario);
                })
                .ForMember(x => x.SegmentoYCodigoAgenciaMantenedora, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.CodigoAgenciaMantenedora);
                })
                .ForMember(x => x.SegmentoYCodigoBancoBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.CodigoBancoBeneficiario);
                })
                .ForMember(x => x.SegmentoYCodigoBancoCompensacao, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.CodigoBancoCompensacao);
                })
                .ForMember(x => x.SegmentoYCodigoMovimento, mp =>
                {
                    mp.Condition(x => x.SegmentoY?.CodigoMovimento != null);
                    mp.MapFrom(x => x.SegmentoY.CodigoMovimento.Descricao);
                })
                .ForMember(x => x.SegmentoYCodigoMovimentoID, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.CodigoMovimentoID);
                })
                .ForMember(x => x.SegmentoYContaBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.ContaBeneficiario);
                })
                .ForMember(x => x.SegmentoYContaMantenedora, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.ContaMantenedora);
                })
                .ForMember(x => x.SegmentoYDataCredito, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null && x.SegmentoY.DataCredito != DateTime.MinValue);
                    mp.MapFrom(x => x.SegmentoY.DataCredito);
                })
                .ForMember(x => x.SegmentoYDigitoAgenciaContaBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.DigitoAgenciaContaBeneficiario);
                })
                .ForMember(x => x.SegmentoYDigitoContaBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.DigitoContaBeneficiario);
                })
                .ForMember(x => x.SegmentoYDigitoVerificadorAgenciaBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.DigitoVerificadorAgenciaBeneficiario);
                })
                .ForMember(x => x.SegmentoYDigitoVerificadorAgenciaContaMantenedora, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.DigitoVerificadorAgenciaContaMantenedora);
                })
                .ForMember(x => x.SegmentoYDigitoVerificadorAgenciaMantenedora, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.DigitoVerificadorAgenciaMantenedora);
                })
                .ForMember(x => x.SegmentoYDigitoVerificadorContaMantenedora, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.DigitoVerificadorContaMantenedora);
                })
                .ForMember(x => x.SegmentoYEnderecoSacador, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.EnderecoSacador);
                })
                .ForMember(x => x.SegmentoYIdentificacaoCheque1, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque1);
                })
                .ForMember(x => x.SegmentoYIdentificacaoCheque2, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque2);
                })
                .ForMember(x => x.SegmentoYIdentificacaoCheque3, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque3);
                })
                .ForMember(x => x.SegmentoYIdentificacaoCheque4, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque4);
                })
                .ForMember(x => x.SegmentoYIdentificacaoCheque5, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque5);
                })
                .ForMember(x => x.SegmentoYIdentificacaoCheque6, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque6);
                })
                .ForMember(x => x.SegmentoYIdentificacaoRegistro, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.IdentificacaoRegistro);
                })
                .ForMember(x => x.SegmentoYLoteServico, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.LoteServico);
                })
                .ForMember(x => x.SegmentoYMotivoOcorrido, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.MotivoOcorrido);
                })
                .ForMember(x => x.SegmentoYNomeBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.NomeBeneficiario);
                })
                .ForMember(x => x.SegmentoYNomeSacador, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.NomeSacador);
                })
                .ForMember(x => x.SegmentoYNossoNumero, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.NossoNumero);
                })
                .ForMember(x => x.SegmentoYNumeroContaCorrenteBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.NumeroContaCorrenteBeneficiario.ToString());
                })
                .ForMember(x => x.SegmentoYNumeroContaCorrenteMantenedora, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.NumeroContaCorrenteMantenedora.ToString());
                })
                .ForMember(x => x.SegmentoYNumeroInscricao, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.NumeroInscricao);
                })
                .ForMember(x => x.SegmentoYNumeroRegistro, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.NumeroRegistro);
                })
                .ForMember(x => x.SegmentoYParcela, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.Parcela);
                })
                .ForMember(x => x.SegmentoYQuantidadeDiasCreditoBeneficiario, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.QuantidadeDiasCreditoBeneficiario);
                })
                .ForMember(x => x.SegmentoYRegistro, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.Registro);
                })
                .ForMember(x => x.SegmentoYSegmento, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.Segmento);
                })
                .ForMember(x => x.SegmentoYTipoInscricao, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.TipoInscricao);
                })
                .ForMember(x => x.SegmentoYTipoRegistro, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.TipoRegistro);
                })
                .ForMember(x => x.SegmentoYTipoValorInformado, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.TipoValorInformado.Descricao());
                })
                .ForMember(x => x.SegmentoYUFSacador, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.UFSacador);
                })
                .ForMember(x => x.SegmentoYUsoExclusivoFebrabanCnab, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.UsoExclusivoFebrabanCnab);
                })
                .ForMember(x => x.SegmentoYValorOuPercentual, mp =>
                {
                    mp.Condition(x => x.SegmentoY != null);
                    mp.MapFrom(x => x.SegmentoY.ValorOuPercentual);
                });
            CreateMap<DetalheRetornoCNAB240, ArquivoRetornoCaixaViewModel>()
               //SegmentoE
               .ForMember(x => x.SegmentoEAgenciaMantenedoraConta, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.AgenciaMantenedoraConta);
               })
               .ForMember(x => x.SegmentoECategoriaLancamento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.CategoriaLancamento.Descricao());
               })
               .ForMember(x => x.SegmentoECodigoBanco, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.CodigoBanco);
               })
               .ForMember(x => x.SegmentoECodigoConvenioBanco, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.CodigoConvenioBanco);
               })
               .ForMember(x => x.SegmentoECodigoHistorico, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.CodigoHistorico);
               })
               .ForMember(x => x.SegmentoEComplementoLancamento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.ComplementoLancamento);
               })
               .ForMember(x => x.SegmentoEDataContabil, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null && x.SegmentoE.DataContabil != DateTime.MinValue);
                   mp.MapFrom(x => x.SegmentoE.DataContabil);
               })
               .ForMember(x => x.SegmentoEDataLancamento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null && x.SegmentoE.DataLancamento != DateTime.MinValue);
                   mp.MapFrom(x => x.SegmentoE.DataLancamento);
               })
               .ForMember(x => x.SegmentoEDigitoVerificadorAgencia, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.DigitoVerificadorAgencia);
               })
               .ForMember(x => x.SegmentoEDigitoVerificadorAgenciaConta, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.DigitoVerificadorAgenciaConta);
               })
               .ForMember(x => x.SegmentoEDigitoVerificadorConta, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.DigitoVerificadorConta);
               })
               .ForMember(x => x.SegmentoEHistoricoLancamento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.HistoricoLancamento);
               })
               .ForMember(x => x.SegmentoEIdentificacaoIsencaoCpmf, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.IdentificacaoIsencaoCpmf.Descricao());
               })
               .ForMember(x => x.SegmentoELoteServico, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.LoteServico);
               })
               .ForMember(x => x.SegmentoENaturezaLancamento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.NaturezaLancamento);
               })
               .ForMember(x => x.SegmentoENomeEmpresa, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.NomeEmpresa);
               })
               .ForMember(x => x.SegmentoENumeroContaCorrente, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.NumeroContaCorrente.ToString());
               })
               .ForMember(x => x.SegmentoENumeroDocumentoComplemento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.NumeroDocumentoComplemento);
               })
               .ForMember(x => x.SegmentoENumeroInscricaoCliente, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.NumeroInscricaoCliente.ToString());
               })
               .ForMember(x => x.SegmentoENumeroRegistro, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.NumeroRegistro);
               })
               .ForMember(x => x.SegmentoESegmento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.Segmento);
               })
               .ForMember(x => x.SegmentoETipoComplementoLancamento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.TipoComplementoLancamento.Descricao());
               })
               .ForMember(x => x.SegmentoETipoInscricaoCliente, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.TipoInscricaoCliente.Descricao());
               })
               .ForMember(x => x.SegmentoETipoLancamento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.TipoLancamento.Descricao());
               })
               .ForMember(x => x.SegmentoETipoRegistro, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.TipoRegistro);
               })
               .ForMember(x => x.SegmentoEUsoExclusivoFebrabanCnab, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.UsoExclusivoFebrabanCnab);
               })
               .ForMember(x => x.SegmentoEUsoExclusivoFebrabanCnab2, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.UsoExclusivoFebrabanCnab2);
               })
               .ForMember(x => x.SegmentoEValorLancamento, mp =>
               {
                   mp.Condition(x => x.SegmentoE != null);
                   mp.MapFrom(x => x.SegmentoE.ValorLancamento);
               })
               //SegmentoT
               .ForMember(x => x.SegmentoTAgencia, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.Agencia);
               })
               .ForMember(x => x.SegmentoTCodigoBanco, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.CodigoBanco);
               })
               .ForMember(x => x.SegmentoTCodigoCarteira, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.CodigoCarteira);
               })
               .ForMember(x => x.SegmentoTCodigoMovimento, mp =>
               {
                   mp.Condition(x => x.SegmentoT?.CodigoMovimento != null);
                   mp.MapFrom(x => x.SegmentoT.CodigoMovimento.Descricao);
               })
               .ForMember(x => x.SegmentoTCodigoRejeicao, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.CodigoRejeicao);
               })
               .ForMember(x => x.SegmentoTConta, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.Conta.ToString());
               })
               .ForMember(x => x.SegmentoTDACAgenciaConta, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.DACAgenciaConta);
               })
               .ForMember(x => x.SegmentoTDataVencimento, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null && x.SegmentoT.DataVencimento != DateTime.MinValue);
                   mp.MapFrom(x => x.SegmentoT.DataVencimento);
               })
               .ForMember(x => x.SegmentoTDigitoAgencia, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.DigitoAgencia);
               })
               .ForMember(x => x.SegmentoTDigitoConta, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.DigitoConta);
               })
               .ForMember(x => x.SegmentoTIdCodigoMovimento, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.idCodigoMovimento);
               })
               .ForMember(x => x.SegmentoTIdentificacaoTituloEmpresa, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.IdentificacaoTituloEmpresa);
               })
               .ForMember(x => x.SegmentoTNomeSacado, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.NomeSacado);
               })
               .ForMember(x => x.SegmentoTNossoNumero, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.NossoNumero);
               })
               .ForMember(x => x.SegmentoTNossoNumeroDigitoModulo11, mp =>
               {
                   mp.PreCondition(x => !string.IsNullOrWhiteSpace(x.SegmentoT?.NossoNumero));
                   mp.MapFrom(x => x.SegmentoT.NossoNumero + Funcoes.DigitoModulo11(Convert.ToInt64(x.SegmentoT.NossoNumero)));
               })
               .ForMember(x => x.SegmentoTNumeroDocumento, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.NumeroDocumento);
               })
               .ForMember(x => x.SegmentoTNumeroInscricao, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.NumeroInscricao);
               })
               .ForMember(x => x.SegmentoTRegistro, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.Registro);
               })
               .ForMember(x => x.SegmentoTTipoInscricao, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.TipoInscricao);
               })
               .ForMember(x => x.SegmentoTUsoFebraban, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.UsoFebraban);
               })
               .ForMember(x => x.SegmentoTValorTarifas, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.ValorTarifas);
               })
               .ForMember(x => x.SegmentoTValorTitulo, mp =>
               {
                   mp.Condition(x => x.SegmentoT != null);
                   mp.MapFrom(x => x.SegmentoT.ValorTitulo);
               })
               //SegmentoU
               .ForMember(x => x.SegmentoUCodigoOcorrencia, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.CodigoOcorrencia);
               })
               .ForMember(x => x.SegmentoUCodigoOcorrenciaSacado, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.CodigoOcorrenciaSacado);
               })
               .ForMember(x => x.SegmentoUDataCredito, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null && x.SegmentoU.DataCredito != DateTime.MinValue);
                   mp.MapFrom(x => x.SegmentoU.DataCredito);
               })
               .ForMember(x => x.SegmentoUDataOcorrencia, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null && x.SegmentoU.DataOcorrencia != DateTime.MinValue);
                   mp.MapFrom(x => x.SegmentoU.DataOcorrencia);
               })
               .ForMember(x => x.SegmentoUDataOcorrenciaSacado, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null && x.SegmentoU.DataOcorrenciaSacado != DateTime.MinValue);
                   mp.MapFrom(x => x.SegmentoU.DataOcorrenciaSacado);
               })
               .ForMember(x => x.SegmentoUJurosMultaEncargos, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.JurosMultaEncargos);
               })
               .ForMember(x => x.SegmentoURegistro, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.Registro);
               })
               .ForMember(x => x.SegmentoUServico_Codigo_Movimento_Retorno, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.Servico_Codigo_Movimento_Retorno);
               })
               .ForMember(x => x.SegmentoUValorAbatimentoConcedido, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.ValorAbatimentoConcedido);
               })
               .ForMember(x => x.SegmentoUValorDescontoConcedido, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.ValorDescontoConcedido);
               })
               .ForMember(x => x.SegmentoUValorIOFRecolhido, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.ValorIOFRecolhido);
               })
               .ForMember(x => x.SegmentoUValorLiquidoASerCreditado, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.ValorLiquidoASerCreditado);
               })
               .ForMember(x => x.SegmentoUValorOcorrenciaSacado, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.ValorOcorrenciaSacado);
               })
               .ForMember(x => x.SegmentoUValorOutrasDespesas, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.ValorOutrasDespesas);
               })
               .ForMember(x => x.SegmentoUValorOutrosCreditos, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.ValorOutrosCreditos);
               })
               .ForMember(x => x.SegmentoUValorPagoPeloSacado, mp =>
               {
                   mp.Condition(x => x.SegmentoU != null);
                   mp.MapFrom(x => x.SegmentoU.ValorPagoPeloSacado);
               })
               //SegmentoW
               .ForMember(x => x.SegmentoWCodigoErro, mp =>
               {
                   mp.Condition(x => x.SegmentoW != null);
                   mp.MapFrom(x => x.SegmentoW.CodigoErro);
               })
               //SegmentoY
               .ForMember(x => x.SegmentoYAgenciaBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.AgenciaBeneficiario);
               })
               .ForMember(x => x.SegmentoYAgenciaMantenedora, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.AgenciaMantenedora);
               })
               .ForMember(x => x.SegmentoYBairroSacador, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.BairroSacador);
               })
               .ForMember(x => x.SegmentoYCEPSacador, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.CEPSacador);
               })
               .ForMember(x => x.SegmentoYCidadeSacador, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.CidadeSacador);
               })
               .ForMember(x => x.SegmentoYCodigoAgenciaBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.CodigoAgenciaBeneficiario);
               })
               .ForMember(x => x.SegmentoYCodigoAgenciaMantenedora, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.CodigoAgenciaMantenedora);
               })
               .ForMember(x => x.SegmentoYCodigoBancoBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.CodigoBancoBeneficiario);
               })
               .ForMember(x => x.SegmentoYCodigoBancoCompensacao, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.CodigoBancoCompensacao);
               })
               .ForMember(x => x.SegmentoYCodigoMovimento, mp =>
               {
                   mp.Condition(x => x.SegmentoY?.CodigoMovimento != null);
                   mp.MapFrom(x => x.SegmentoY.CodigoMovimento.Descricao);
               })
               .ForMember(x => x.SegmentoYCodigoMovimentoID, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.CodigoMovimentoID);
               })
               .ForMember(x => x.SegmentoYContaBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.ContaBeneficiario);
               })
               .ForMember(x => x.SegmentoYContaMantenedora, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.ContaMantenedora);
               })
               .ForMember(x => x.SegmentoYDataCredito, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null && x.SegmentoY.DataCredito != DateTime.MinValue);
                   mp.MapFrom(x => x.SegmentoY.DataCredito);
               })
               .ForMember(x => x.SegmentoYDigitoAgenciaContaBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.DigitoAgenciaContaBeneficiario);
               })
               .ForMember(x => x.SegmentoYDigitoContaBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.DigitoContaBeneficiario);
               })
               .ForMember(x => x.SegmentoYDigitoVerificadorAgenciaBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.DigitoVerificadorAgenciaBeneficiario);
               })
               .ForMember(x => x.SegmentoYDigitoVerificadorAgenciaContaMantenedora, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.DigitoVerificadorAgenciaContaMantenedora);
               })
               .ForMember(x => x.SegmentoYDigitoVerificadorAgenciaMantenedora, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.DigitoVerificadorAgenciaMantenedora);
               })
               .ForMember(x => x.SegmentoYDigitoVerificadorContaMantenedora, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.DigitoVerificadorContaMantenedora);
               })
               .ForMember(x => x.SegmentoYEnderecoSacador, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.EnderecoSacador);
               })
               .ForMember(x => x.SegmentoYIdentificacaoCheque1, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque1);
               })
               .ForMember(x => x.SegmentoYIdentificacaoCheque2, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque2);
               })
               .ForMember(x => x.SegmentoYIdentificacaoCheque3, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque3);
               })
               .ForMember(x => x.SegmentoYIdentificacaoCheque4, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque4);
               })
               .ForMember(x => x.SegmentoYIdentificacaoCheque5, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque5);
               })
               .ForMember(x => x.SegmentoYIdentificacaoCheque6, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.IdentificacaoCheque6);
               })
               .ForMember(x => x.SegmentoYIdentificacaoRegistro, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.IdentificacaoRegistro);
               })
               .ForMember(x => x.SegmentoYLoteServico, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.LoteServico);
               })
               .ForMember(x => x.SegmentoYMotivoOcorrido, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.MotivoOcorrido);
               })
               .ForMember(x => x.SegmentoYNomeBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.NomeBeneficiario);
               })
               .ForMember(x => x.SegmentoYNomeSacador, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.NomeSacador);
               })
               .ForMember(x => x.SegmentoYNossoNumero, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.NossoNumero);
               })
               .ForMember(x => x.SegmentoYNumeroContaCorrenteBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.NumeroContaCorrenteBeneficiario.ToString());
               })
               .ForMember(x => x.SegmentoYNumeroContaCorrenteMantenedora, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.NumeroContaCorrenteMantenedora.ToString());
               })
               .ForMember(x => x.SegmentoYNumeroInscricao, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.NumeroInscricao);
               })
               .ForMember(x => x.SegmentoYNumeroRegistro, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.NumeroRegistro);
               })
               .ForMember(x => x.SegmentoYParcela, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.Parcela);
               })
               .ForMember(x => x.SegmentoYQuantidadeDiasCreditoBeneficiario, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.QuantidadeDiasCreditoBeneficiario);
               })
               .ForMember(x => x.SegmentoYRegistro, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.Registro);
               })
               .ForMember(x => x.SegmentoYSegmento, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.Segmento);
               })
               .ForMember(x => x.SegmentoYTipoInscricao, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.TipoInscricao);
               })
               .ForMember(x => x.SegmentoYTipoRegistro, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.TipoRegistro);
               })
               .ForMember(x => x.SegmentoYTipoValorInformado, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.TipoValorInformado.Descricao());
               })
               .ForMember(x => x.SegmentoYUFSacador, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.UFSacador);
               })
               .ForMember(x => x.SegmentoYUsoExclusivoFebrabanCnab, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.UsoExclusivoFebrabanCnab);
               })
               .ForMember(x => x.SegmentoYValorOuPercentual, mp =>
               {
                   mp.Condition(x => x.SegmentoY != null);
                   mp.MapFrom(x => x.SegmentoY.ValorOuPercentual);
               });
            CreateMap<ArquivoRetornoCaixaViewModel, ArquivoRetornoCaixa>();
        }
    }
}