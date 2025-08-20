namespace Test.Logic.Modules.Service.Financeiro.DividaAtiva.Executiva
{
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.DividaAtiva.Executiva;
    using Builders.Financeiro;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Judicial;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Executiva;
    using global::Domain.Logic.Services.Financeiro.DividaAtiva.Executiva;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarBoletoDividaAtivaCobrancaExecucaoFiscalTest
    {
        private readonly IGerarBoletoDividaAtivaCobrancaExecucaoFiscalService service;
        private readonly Mock<IDividaAtivaCobrancaExecucaoFiscalRepository> repository;
        private readonly Mock<ICriterioCobrancaRepository> criterioCobrancaRepository;
        private readonly Mock<IFeriadoRepository> feriadoRepository;
        private readonly Mock<IBoletoService> boletoService;
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado { UsuarioID = 3 };

        private DateTime dataVencimento = Today.AddDays(5);

        public GerarBoletoDividaAtivaCobrancaExecucaoFiscalTest()
        {
            repository = new Mock<IDividaAtivaCobrancaExecucaoFiscalRepository>();
            repository.Setup(x => x.Atualizar(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>())).Returns(true);
            criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            feriadoRepository = new Mock<IFeriadoRepository>();
            boletoService = new Mock<IBoletoService>();
            service = new GerarBoletoDividaAtivaCobrancaExecucaoFiscalService(repository.Object, criterioCobrancaRepository.Object, feriadoRepository.Object, boletoService.Object);
        }
        [Test]
        public void Ao_Gerar_Boleto_E_Não_Encontrar_A_Dívida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            const int id = 0;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var dividaExecutiva = service.GerarBoleto(id,dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_E_A_Dívida_Não_Esta_Execucao_Fiscal_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            dividaBD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoleto(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_E_A_Dívida_Não_Possuir_Memoria_De_Calculo_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            dividaBD.UltimaMemoriaCalculoPagamento = null;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoleto(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_E_A_Dívida_Não_Possuir_Memoria_De_Calculo_Para_O_Mesmo_Dia_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            dividaBD.UltimaMemoriaCalculoPagamento.DataCadastro = Today.AddDays(-1);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoleto(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_E_A_Dívida_E_Ja_Possuir_Situação_De_Pagamento_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            dividaBD.DividaAtivaCobranca.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoleto(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_E_Não_Foi_Possível_Obter_Critério_Cobranca_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoleto(id, dataVencimento, usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_E_Data_De_Vencimento_For_Invalida_Retornar_Quebra_De_Regra()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            criterioCobrancaRepository.SetupSequence(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca()).Returns(CriterioCobrancaHonorariosDeSucumbencia);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);
            feriadoRepository.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(-5));

            var dividaExecutiva = service.GerarBoleto(id, Today.AddDays(-5), usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_Retornar_Sucesso()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            feriadoRepository.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(5));
            criterioCobrancaRepository.SetupSequence(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca()).Returns(CriterioCobrancaHonorariosDeSucumbencia);
            boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoleto(id, dataVencimento, usuarioLogado);

            Assert.True(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_Dev_Possuir_Dois_Boletos()
        {
            const int id = 5;
            var dividaBD = ObterDivida();
            feriadoRepository.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(5));
            criterioCobrancaRepository.SetupSequence(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca()).Returns(CriterioCobrancaHonorariosDeSucumbencia);
            boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = service.GerarBoleto(id, dataVencimento, usuarioLogado);

            Assert.True(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
            Assert.True(dividaExecutiva.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.TituloHonorariosSucumbencia != null);
            Assert.True(dividaExecutiva.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo != null);
        }

        private CriterioCobranca CriterioCobranca()
        {
            var dataInicial = new DateTime(Today.Year, 1, 1);
            var dataFinal = new DateTime(Today.Year, 12, 31);

            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var criterioINPC = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(2)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.INPC_PF)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var criterioAtualizacaoMonetaria = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(3)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Atualização_Monetária_Sobre_Multas_De_Infrações_PF)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var criterioMulta = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(4)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Multas_Sobre_Autos_De_Infrações_PF)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var criterioJuros = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(6)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Juros_De_Mora_Sobre_Multas_De_Infrações_PF)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(dataInicial)
                .ComDataInicio(dataFinal)
                .ComPorcentagem(0)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioINPC)
                .Criar();
            var acrescimoDecrescimoAtualizacaoMonetaria = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(2)
                .ComDataFim(dataInicial)
                .ComDataInicio(dataFinal)
                .ComPorcentagem(0)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioAtualizacaoMonetaria)
                .Criar();
            var acrescimoDecrescimoMulta = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(dataInicial)
                .ComDataInicio(dataFinal)
                .ComPorcentagem(2)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioMulta)
                .Criar();
            var acrescimoDecrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(dataInicial)
                .ComDataInicio(dataFinal)
                .ComPorcentagem(1.0m)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioJuros)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobrancaDividaAtivaFaseExecutiva.Dívida_Ativa_em_Fase_Executiva_PF_Tributária_____Anuidades_________)
                .ComDescricao("teste")
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComQuantidadeDiasAVencer(15)
                .ComQuantidadeMaximaParcelamento(12)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoINPC)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoAtualizacaoMonetaria)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoMulta)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoJuros)
                .Criar();

            acrescimoDecrescimoINPC.CriterioCobranca = criterioCobranca;
            acrescimoDecrescimoINPC.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            acrescimoDecrescimoAtualizacaoMonetaria.CriterioCobranca = criterioCobranca;
            acrescimoDecrescimoAtualizacaoMonetaria.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            acrescimoDecrescimoMulta.CriterioCobranca = criterioCobranca;
            acrescimoDecrescimoMulta.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            acrescimoDecrescimoJuros.CriterioCobranca = criterioCobranca;
            acrescimoDecrescimoJuros.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            return criterioCobranca;
        }
        private CriterioCobranca CriterioCobrancaHonorariosDeSucumbencia()
        {
            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Honorários_de_Sucumbência_PF)
                .ComDescricao(ETipoCriterioCobranca.Honorários_de_Sucumbência_PF.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1441)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComQuantidadeDiasAVencer(15)
                .ComValor(new decimal(40.50))
                .ComQuantidadeMaximaParcelamento(12)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComAnoReferencia(Today.Year)
                .Criar();
            return criterioCobranca;
        }
        private DividaAtivaCobrancaExecucaoFiscal ObterDivida()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(1456)
                .ComNome("Nome")
                .ComCpfCnpj("02530351120")
                .Criar();

            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComPessoa(pessoa)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComNome(pessoa.Nome)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                 .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .AdicionarInteressado(interessado)
                .Criar();

            var acrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComAcrescimoDecrescimoID(10)
                .ComCriterio(CriterioCobranca())
                .Criar();

            acrescimoINPC.NaturezaFinanceira = acrescimoINPC.Criterio.NaturezaFinanceira;

            var inpc = DividaAtivaMemoriaCalculoAcrescimoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
                .ComAcrescimoDecrescimo(acrescimoINPC)
                .ComValor(100)
                .Criar();
            var memoriaCalculoAcao = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(100)
                .ComValorAtualizado(200)
                .AdicionarAcrescimo(inpc)
                .ComUsuarioCadastroID(15)
                .ComDataCadastro(Today)
                .ComCalculo("asdfasf asdfs adf  asd ffd s")
                .Criar();
            var memoriaCalculoAcompanhamento = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(100)
                .ComValorAtualizado(200)
                .AdicionarAcrescimo(inpc)
                .ComUsuarioCadastroID(15)
                .ComDataCadastro(Now)
                .Criar();
            var itemAcompanhamento = DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPagItem()
                .ComTipoDividaAtivaCobrancaExecFiscMemoriaPagItem(ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Acompanhamento)
                .ComMemoriaCalculoAcompanhamento(memoriaCalculoAcompanhamento)
                .Criar();
            var memoriaPagamento = DividaAtivaCobrancaExecFiscMemoriaPagBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
                .ComMemoriaCalculoAcao(memoriaCalculoAcao)
                .ComMemoriaCalculoFinal(memoriaCalculoAcao)
                .ComPercentualHonorarioSucumbencia(5)
                .ComValorHonorarioSucumbencia(100)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(usuarioLogado.UsuarioID)
                .AdicionarItem(itemAcompanhamento)
                .Criar();

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComValor(1000)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(150)
                .Criar();


            return DividaAtivaCobrancaExecucaoFiscalBuilder.CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("2020.656565.9888")
                .ComOrgaoJulgador(new OrgaoJulgador("1ª Vara Federal", 5))
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComDividaAtivaCobrancaExecucaoFiscalID(5)
                .ComDividaAtivaCobranca(cobranca)
                .ComSituacaoValorID(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL)
                .ComUltimaMemoriaCalculoPagamento(memoriaPagamento)
                .Criar();


        }
    }
}