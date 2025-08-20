namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo3
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Financeiro;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Services.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ParcelamentoRecuperacaoCreditoServiceTest
    {
        private readonly IParcelamentoRecuperacaoCreditoService _service;
        private Mock<IRecuperacaoCreditoRepository> _repository;
        private Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private Mock<IFeriadoRepository> _feriadoRepository;
        private Mock<IBoletoService> _boletoService;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly DateTime _dataLimiteDebito = new DateTime(2018, (int)EMes.DEZEMBRO, 31);
        private const int QuantidadeDeParcelas = 3;
        private readonly DateTime _dataVencimentoPrimeiraParcela = Today.AddDays(3);

        public ParcelamentoRecuperacaoCreditoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            _repository = new Mock<IRecuperacaoCreditoRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _boletoService = new Mock<IBoletoService>();

            ConfigurarMock();

            _service = new ParcelamentoRecuperacaoCreditoService(_repository.Object, _criterioCobrancaRepository.Object, _feriadoRepository.Object, _boletoService.Object);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_A_Recuperação_De_Crédito_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_A_Quantidade_De_Parcelas_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            recuperacaoCredito.TotalParcelas = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_A_Data_De_Vencimento_Da_Primeira_Parcela_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            recuperacaoCredito.DataVencimentoPrimeiraParcela = MinValue;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_A_Data_De_Vencimento_Da_Primeira_Parcela_Seja_Menor_Que_O_Dia_Atual_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            recuperacaoCredito.DataVencimentoPrimeiraParcela = Today.AddDays(-1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_A_Data_De_Vencimento_Da_Primeira_Parcela_Seja_O_Dia_Atual_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            recuperacaoCredito.DataVencimentoPrimeiraParcela = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_A_Data_De_Vencimento_Da_Primeira_Parcela_Seja_Maior_Que_30_Dias_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            recuperacaoCredito.DataVencimentoPrimeiraParcela = Today.AddDays(40);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_A_Quantidade_De_Parcelas_Seja_Superior_A_Quantidade_De_Parcelas_Informada_No_Calendário_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            recuperacaoCredito.TotalParcelas = recuperacaoCredito.Calendario.QuantidadeMaximaParcelas + 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_O_Critério_De_Cobrança_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Dados_Passo_3()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_O_Devedor_Seja_Pessoa_Física_E_O_Valor_De_Cada_Parcela_Seja_Menor_Que_Cem_Reais_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            recuperacaoCredito.ValorDevido = 1500;
            recuperacaoCredito.TotalParcelas = recuperacaoCredito.Calendario.QuantidadeMaximaParcelas;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Que_O_Devedor_Seja_Pessoa_Jurídica_E_O_Valor_De_Cada_Parcela_Seja_Menor_Que_Cento_E_Cinquenta_Reais_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("99999999999999")
                .ComNome("Devedor Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            recuperacaoCredito.ValorDevido = 3000;
            recuperacaoCredito.Pessoa = pessoaJuridica;
            recuperacaoCredito.TotalParcelas = recuperacaoCredito.Calendario.QuantidadeMaximaParcelas;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Cota_Única_Em_Que_O_Devedor_Seja_Pessoa_Física_E_O_Valor_Da_Parcela_Seja_Menor_Que_Cem_Reais_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            recuperacaoCredito.ValorDevido = 99;
            recuperacaoCredito.ValorTotalJuros = 0;
            recuperacaoCredito.TotalParcelas = 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Em_Cota_Única_Em_Que_O_Devedor_Seja_Pessoa_Jurídica_E_O_Valor_Da_Parcela_Seja_Menor_Que_Cento_E_Cinquenta_Reais_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            var pessoaJuridica = PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComCnpj("99999999999999")
                .ComNome("Devedor Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            recuperacaoCredito.ValorDevido = 149;
            recuperacaoCredito.ValorTotalJuros = 0;
            recuperacaoCredito.Pessoa = pessoaJuridica;
            recuperacaoCredito.TotalParcelas = 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Total_De_Parcelas_Do_Título_Deve_Ser_O_Total_De_Parcelas_Escolhidas_Pelo_Usuário()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(QuantidadeDeParcelas, recuperacaoCredito.Titulo.TotalParcelas);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Total_De_Guias_Por_Número_Do_Título_Deve_Ser_O_Total_De_Parcelas_Escolhidas_Pelo_Usuário()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(QuantidadeDeParcelas, recuperacaoCredito.Titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).GroupBy(g => g.NumeroParcela).Count());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_A_Data_De_Vencimento_Da_Primeira_Parcela_Deve_Corresponder_A_Data_Informada_Pelo_Usuário()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCredito.DataVencimentoPrimeiraParcela.Value.Date, recuperacaoCredito.Titulo.ObterGuiasAtivasPorParcela(1).First().DataVencimento.Date);
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_3_Realizado_O_Campo_MensagemBoleto_Do_Título_Deve_Ser_O_Exercício_Da_Dívida()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(recuperacaoCredito);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaValido());

            recuperacaoCredito = _service.SalvarDadosPasso3(recuperacaoCredito, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(new Boleto().ObterMensagemBoletoParaGerarTituloFinanceiroRecuperacaoCredito(recuperacaoCredito), recuperacaoCredito.Titulo.MensagemBoleto);
        }

        private RecuperacaoCredito RecuperacaoCreditoValida()
        {
            var calendario = RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComDataLimiteDebito(_dataLimiteDebito)
                .ComQuantidadeMaximaParcelas(24)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(Guid.NewGuid().GetHashCode())
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComRecuperacaoCreditoID(1)
                .ComPasso(EPassoRecuperacaoCredito.Passo_3________Parcelamento)
                .ComValorDevido(5000)
                .ComValorTotalJuros(10)
                .ComPessoa(pessoaFisica)
                .ComRecuperacaoCreditoCalendario(calendario)
                .ComTotalParcelas(QuantidadeDeParcelas)
                .ComDataVencimentoPrimeiraParcela(_dataVencimentoPrimeiraParcela)
                .Criar();
        }
        private CriterioCobranca CriterioCobrancaValido()
        {
            var ano = Today.Year;
            var dataInicial = new DateTime(ano, (int)EMes.JANEIRO, 1);
            var dataFinal = new DateTime(ano, (int)EMes.DEZEMBRO, 31);

            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(Guid.NewGuid().GetHashCode())
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(Guid.NewGuid().GetHashCode())
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(Guid.NewGuid().GetHashCode())
                .Criar();
            var criterioJurus = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(Guid.NewGuid().GetHashCode())
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var acrescimoDecrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(Guid.NewGuid().GetHashCode())
                .ComDataFim(dataFinal)
                .ComDataInicio(dataInicial)
                .ComPorcentagem(1)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioJurus)
                .Criar();
            var acrescimoDecrescimoMulta = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(Guid.NewGuid().GetHashCode())
                .ComDataFim(dataFinal)
                .ComDataInicio(dataInicial)
                .ComPorcentagem(1)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioJurus)
                .Criar();
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(ano)
                .ComCriterioCobrancaID(Guid.NewGuid().GetHashCode())
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoJuros)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoMulta)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
        }
        private decimal CalcularValorDescontoJurosMora(decimal valorJurosMora, int totalParcelas)
        {
            return decimal.Round(valorJurosMora - valorJurosMora / 100 * new RecuperacaoCredito().ObterPorcetagemDescontoJurosMoraPorQuantidadeDeParcelas(totalParcelas), 2);
        }
        private void ConfigurarMock()
        {
            _repository.Setup(_ => _.Atualizar(It.IsAny<RecuperacaoCredito>())).Returns(true);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(_dataVencimentoPrimeiraParcela);
        }
    }
}