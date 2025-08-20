namespace Test.Logic.Modules.Service.Financeiro.Boleto
{
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Fiscalizacao.Auto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Entities.Postagem;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarSegundaViaBoletoServiceTest : BaseServiceTest
    {
        private readonly IBoletoService _service;
        private readonly Mock<IBoletoRepository> _repository;
        private readonly Mock<IFeriadoRepository> _feriadoRepository;
        private readonly Mock<ICaixaRepository> _caixaRepository;
        private readonly Mock<IINPCService> _inpcService;
        private readonly Mock<ICriterioCobrancaRepository> _criterioRepository;
        private decimal _porcentagemINPC => 15;
        private decimal _valorInpc => 10;

        public GerarSegundaViaBoletoServiceTest()
        {
            _repository = new Mock<IBoletoRepository>();
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _caixaRepository = new Mock<ICaixaRepository>();
            _inpcService = new Mock<IINPCService>();
            _criterioRepository = new Mock<ICriterioCobrancaRepository>();
            var tituloFinanceiroRepository = new Mock<ITituloFinanceiroRepository>();
            ConfigurarMock();

            _service = new BoletoService(_repository.Object, _caixaRepository.Object, _feriadoRepository.Object, _inpcService.Object, tituloFinanceiroRepository.Object, _criterioRepository.Object);
        }

        [Test]
        public void Dado_Um_Boleto_Que_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var novoBoleto = _service.GerarSegundaVia(1, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Boleto_Em_Que_A_Situação_Do_Titulo_Seja_Diferente_De_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.ToList().ForEach(g => g.Titulo.SituacaoValorID = ESituacaoTitulo.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Boleto_Em_Que_O_Tipo_Critério_Cobrança_Do_Titulo_Não_Permita_Gerar_2ª_Via_De_Boleto_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.ToList().ForEach(g => g.Titulo.TipoCriterioCobranca.PodeGerarSegundaViaBoleto = false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Boleto_Que_Esteja_Com_A_Situação_Diferente_De_Pendente_Ou_Baixado_Manual_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.SituacaoValorID = ESituacaoBoleto.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Boleto_Em_Que_Uma_Ou_Mais_Guias_Estejam_Com_Baixa_Automática_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.ToList().ForEach(g =>
            {
                var movimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComGuia(g)
                    .ComValor(g.Valor)
                    .ComDataCredito(Today)
                    .ComDataPagamento(Today)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .Criar();
                g.Movimentos.Add(movimento);
            });
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Boleto_Em_Que_O_Critério_De_Cobrança_Da_Guia_Possua_AcrescimoDecrescimo_De_Recálculo_De_INPC_E_O_Mesmo_Não_Possua_O_Campo_CriterioID_Preenchido_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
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
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(Today.AddDays(100))
                .ComDataInicio(Today.AddDays(-10))
                .ComPorcentagem(_porcentagemINPC)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .Criar();
            boleto.Guias.ToList().ForEach(g => g.CriterioCobranca.AcrescimosDecrescimos.Add(acrescimoDecrescimoINPC));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Boleto_Em_Que_O_Critério_De_Cobrança_Da_Guia_Possua_AcrescimoDecrescimo_De_Recálculo_De_INPC_E_O_Mesmo_Não_Possua_O_Campo_NaturezaFinanceiraID_Preenchido_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            var criterioINPC = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.INPC_PF)
                .Criar();
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(Today.AddDays(100))
                .ComDataInicio(Today.AddDays(-10))
                .ComPorcentagem(_porcentagemINPC)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComCriterio(criterioINPC)
                .Criar();
            boleto.Guias.ToList().ForEach(g => g.CriterioCobranca.AcrescimosDecrescimos.Add(acrescimoDecrescimoINPC));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_A_Data_De_Vencimento_Tenha_Sido_Informada_Menor_Que_O_Dia_De_Hoje_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(Today.AddDays(-1), boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Em_Que_A_Data_De_Vencimento_E_Maior_Ou_Igual_Ao_Dia_De_Hoje_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.DataVencimento = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Realizada_Cujo_Critério_Da_Guia_Seja_Do_Exercício_Anterior_E_Valor_For_Igual_Ao_Do_Critério_E_Não_Foi_Possível_Obter_O_Critério_Atual_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.AnoReferencia = Today.Year - 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Realizada_Cujo_Critério_Da_Guia_Seja_Do_Exercício_Anterior_E_Valor_For_Igual_Ao_Do_Critério_E_O_Critério_Atual_Não_Possuir_Valor_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.AnoReferencia = Today.Year - 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            var criterioCobranca = CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca);
            criterioCobranca.Valor = null;
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Realizada_Cujo_Critério_Da_Guia_Seja_Do_Exercício_Anterior_E_Valor_For_Igual_Ao_Do_Critério_E_O_Critério_Atual_O_Valor_For_Menor_Que_Da_Guia_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.AnoReferencia = Today.Year - 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            var criterioCobranca = CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca);
            criterioCobranca.Valor = 1;
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Realizada_Cujo_Critério_Da_Guia_Seja_Do_Exercício_Anterior_E_Valor_For_Igual_Ao_Do_Critério_E_O_Critério_Atual_O_Valor_Da_Guia_Deve_Ser_Igual_Ao_Criterio()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.AnoReferencia = Today.Year - 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            var criterioCobranca = CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca);
            criterioCobranca.Valor = 150;
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.True(novoBoleto.Guias.Any(x => x.Valor == criterioCobranca.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Gerado_Pelo_Auto_De_Infracao_E_A_Situação_Do_Auto_For_Diferente_De_GERADO_E_DEFESA_APRESENTADA_Deve_Retornar_Quebra_De_Regra()
        {
            var auto = AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComSituacaoValorID(ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA)
                .Criar();
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().Titulo.AutosInfracao.Add(auto);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Gerado_Pelo_Auto_De_Infracao_Por_Usuario_Externo_E_A_Data_De_Recebimento_Do_AR_Transcorreu_Dez_Dias_Deve_Retornar_Quebra_De_Regra()
        {
            var controle = new ControlePostagem { ControlePostagemID = 5, DataRecebimento = Today.AddDays(-11) };
            var auto = AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComSituacaoValorID(ESituacaoAutoInfracao.GERADO)
                .ComControlePostagemAutoInfracaoID(5)
                .ComUltimoControlePostagem(controle)
                .Criar();
            var usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Usuario Logado", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO };
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().Titulo.AutosInfracao.Add(auto);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_2ª_Via_De_Boleto_Gerado_Pelo_Auto_De_Infracao_Por_Usuario_Do_Crea_E_A_Data_De_Recebimento_Do_AR_Transcorreu_Dez_Dias_Deve_Permitir_Gerar_2ª_Via()
        {
            var controle = new ControlePostagem { ControlePostagemID = 5, DataRecebimento = Today.AddDays(-11) };
            var auto = AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComSituacaoValorID(ESituacaoAutoInfracao.GERADO)
                .ComControlePostagemAutoInfracaoID(5)
                .ComUltimoControlePostagem(controle)
                .Criar();
            _usuarioLogado.GrupoAcessoID = (int)EGrupoAcesso.CREA;
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().Titulo.AutosInfracao.Add(auto);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_O_Campo_SituacaoValorID_Das_Guias_Originais_Devem_Ser_Substituída()
        {
            var boleto = BoletoValidoParaSegundaVia();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.True(novoBoleto.Guias.First(g => !g.EhINPC).Titulo.Guias.Where(g => g.BoletoID == boleto.BoletoID).All(g => g.SituacaoValorID == ESituacaoGuia.SUBSTITUIDO));
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_O_Campo_SituacaoValorID_Do_Boleto_Substituído_Deve_Ser_Substituído()
        {
            var boleto = BoletoValidoParaSegundaVia();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.True(novoBoleto.Guias.First(g => !g.EhINPC).Titulo.Guias.Where(g => g.BoletoID == boleto.BoletoID).All(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.SUBSTITUÍDO));
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_O_Campo_BoletoSubstituto_Das_Guias_Originais_Devem_Estar_Preenchidos()
        {
            var boleto = BoletoValidoParaSegundaVia();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.True(novoBoleto.Guias.First(g => !g.EhINPC).Titulo.Guias.Where(g => g.BoletoID == boleto.BoletoID).All(g => g.BoletoSubstituto != null));
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_O_Titulo_Deve_Possuir_Guias_Ativas_Para_O_Novo_Boleto()
        {
            var boleto = BoletoValidoParaSegundaVia();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.True(novoBoleto.Guias.All(g => !g.EhINPC && g.SituacaoValorID == ESituacaoGuia.ATIVO));
            Assert.True(novoBoleto.Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO).All(t => t.TituloID == boleto.Guias.First().TituloID));
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_O_Total_De_Guias_Ativas_Não_INPC_Deve_Ser_O_Total_De_Guias_Substituidas_Não_INPC()
        {
            var boleto = BoletoValidoParaSegundaVia();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(novoBoleto.Guias.Count(g => !g.EhINPC), boleto.Guias.First(g => !g.EhINPC).Titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).Count(g => !g.EhINPC && g.BoletoID == boleto.BoletoID));
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_O_INPC_Do_Mês_Atual_Ainda_Não_Foi_Informado_Utilizar_O_INPC_Do_Mês_Anterior()
        {
            var boleto = BoletoValidoParaSegundaVia();
            var criterioINPC = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.INPC_PF)
                .Criar();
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
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioINPC)
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(Today.AddDays(100))
                .ComDataInicio(Today.AddDays(-10))
                .ComPorcentagem(_porcentagemINPC)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .Criar();
            boleto.Guias.ToList().ForEach(g => g.CriterioCobranca.AcrescimosDecrescimos.Add(acrescimoDecrescimoINPC));
            var guiaINPC = GuiaBuilder
                .CriarUmaGuia()
                .ComCriterioCobranca(criterioINPC)
                .ComValor(new decimal(9.97)).ComSituacao(ESituacaoGuia.ATIVO)
                .ComTitulo(boleto.Guias.First().Titulo)
                .ComExercicio(criterioINPC.AnoReferencia)
                .Criar();
            boleto.Guias.Add(guiaINPC);
            boleto.Valor += guiaINPC.Valor;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(0);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(novoBoleto.Valor, boleto.Valor);
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_Os_Valores_Dos_Campos_Das_Novas_Guias_Devem_Ser_Os_Mesmos_Das_Guias_Substituídas()
        {
            var boleto = BoletoValidoParaSegundaVia();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.True(novoBoleto.Guias.Where(g => !g.EhINPC).All(g =>
                g.GuiaSubstituidaID == g.GuiaSubstituida.GuiaID
                && g.TituloID == g.GuiaSubstituida.TituloID
                && g.CreditoPlanoContasContabilID == g.GuiaSubstituida.CreditoPlanoContasContabilID
                && g.CriterioCobrancaID == g.GuiaSubstituida.CriterioCobrancaID
                && g.Valor == g.GuiaSubstituida.Valor
                && g.DebitoPlanoContasContabilID == g.GuiaSubstituida.DebitoPlanoContasContabilID
                && g.DataVencimento == g.GuiaSubstituida.DataVencimento
                && g.FormaPagamentoValorID == g.GuiaSubstituida.FormaPagamentoValorID
                && g.NaturezaFinanceiraID == g.GuiaSubstituida.NaturezaFinanceiraID
                && g.NumeroParcela == g.GuiaSubstituida.NumeroParcela));
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_Em_Que_O_Usuário_Tenha_Informado_Uma_Nova_Data_De_Vencimento_Que_Não_Seja_Dia_Útil_A_Nova_Data_Do_Boleto_Deve_Corresponder_Ao_Próximo_Dia_Útil_À_Data_Informada()
        {
            var dataVencimento = Today.AddDays(2);
            var dataVencimentoDiaUtil = dataVencimento.AddDays(2);
            var boleto = BoletoValidoParaSegundaVia();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(dataVencimentoDiaUtil);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(false);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(dataVencimento, boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(novoBoleto.DataVencimento, dataVencimentoDiaUtil);
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_Em_Que_O_Usuário_Tenha_Informado_Uma_Nova_Data_De_Vencimento_Que_Seja_Dia_Útil_A_Nova_Data_Do_Boleto_Deve_Corresponder_À_Data_Informada()
        {
            var dataVencimento = Today.AddDays(2);
            var boleto = BoletoValidoParaSegundaVia();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(dataVencimento, boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(novoBoleto.DataVencimento, dataVencimento);
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_Em_Que_A_Qtd_De_Dias_A_Vencer_Do_Critério_Somada_Com_A_Data_Da_Solicitação_Da_2ª_Via_Não_Seja_Dia_Útil_A_Nova_Data_Do_Boleto_Deve_Corresponder_Ao_Próximo_Dia_Útil()
        {
            var boleto = BoletoValidoParaSegundaVia();
            var dataVencimento = Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer);
            var dataVencimentoDiaUtil = dataVencimento.AddDays(2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(dataVencimentoDiaUtil);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(false);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(novoBoleto.DataVencimento, dataVencimentoDiaUtil);
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_Em_Que_A_Qtd_De_Dias_A_Vencer_Do_Critério_Somada_Com_A_Data_Da_Solicitação_Da_2ª_Via_Seja_Dia_Útil_A_Nova_Data_Do_Boleto_Deve_Corresponder_A_Nova_Data()
        {
            var boleto = BoletoValidoParaSegundaVia();
            var dataVencimento = Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(novoBoleto.DataVencimento, dataVencimento);
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_O_Saldo_Do_Título_Deve_Ser_A_Subtração_Do_Valor_Do_Boleto_Antigo_Com_A_Soma_Do_Valor_Do_Novo_Boleto()
        {
            var boleto = BoletoValidoParaSegundaVia();
            var valorBoletoOriginal = boleto.Valor;
            var saldoOriginal = boleto.Guias.First(g => !g.EhINPC).Titulo.Saldo;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(novoBoleto.Guias.First(g => !g.EhINPC).Titulo.Saldo, saldoOriginal - valorBoletoOriginal + novoBoleto.Valor);
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_De_Um_Critério_De_Cobrança_Que_Tenha_AcrescimoDecrescimo_De_INPC_O_Titulo_Deve_Possuir_Guia_De_INPC_Ativa_Para_O_Novo_Boleto()
        {
            var boleto = BoletoValidoParaSegundaVia();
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
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.INPC_PF)
                .Criar();
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioINPC)
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(Today.AddDays(100))
                .ComDataInicio(Today.AddDays(-10))
                .ComPorcentagem(_porcentagemINPC)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .Criar();
            boleto.Guias.ToList().ForEach(g => g.CriterioCobranca.AcrescimosDecrescimos.Add(acrescimoDecrescimoINPC));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.True(novoBoleto.Guias.Any(g => g.EhINPC));
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_Em_Que_As_Guias_Antigas_Possuam_Valor_De_Desconto_O_Valor_Do_Novo_Boleto_Deve_Ser_O_Valor_Do_Boleto_Antigo()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.ToList().ForEach(g => g.ValorDesconto = 10);
            boleto.Valor = boleto.Guias.Sum(g => g.Valor - (g.ValorDesconto ?? 0));
            var valorNovoBoleto = boleto.Guias.Where(g => g.EhGuiaPrincipal).Sum(g => g.Valor - (g.ValorDesconto ?? 0));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(valorNovoBoleto, novoBoleto.Valor);
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_Em_Que_As_Guias_Antigas_Possuam_Valor_De_Juros_O_Valor_Do_Novo_Boleto_Deve_Ser_O_Valor_Do_Boleto_Antigo()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.ToList().ForEach(g => g.ValorJuros = 10);
            boleto.Valor = boleto.Guias.Sum(g => g.Valor + (g.ValorJuros ?? 0));
            var valorNovoBoleto = boleto.Guias.Where(g => g.EhGuiaPrincipal).Sum(g => g.Valor + (g.ValorJuros ?? 0));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(valorNovoBoleto, novoBoleto.Valor);
        }

        [Test]
        public void Dada_Uma_2ª_Via_Realizada_Em_Que_As_Guias_Antigas_Possuam_Valor_De_Multa_O_Valor_Do_Novo_Boleto_Deve_Ser_O_Valor_Do_Boleto_Antigo()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.ToList().ForEach(g => g.ValorMulta = 10);
            boleto.Valor = boleto.Guias.Sum(g => g.Valor + (g.ValorMulta ?? 0));
            var valorNovoBoleto = boleto.Guias.Where(g => g.EhGuiaPrincipal).Sum(g => g.Valor + (g.ValorMulta ?? 0));
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.True(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
            Assert.AreEqual(valorNovoBoleto, novoBoleto.Valor);
        }

        private Boleto BoletoValidoParaSegundaVia(bool pagadorEhPessoaJuridica = false)
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(1)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComNome("Pessoa")
                .ComCpfCnpj("99999999999")
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Cópias_PF)
                .ComDescricao("Tipo Critério Cobrança")
                .ComTipoFormacaoCriterio(ETipoFormacaoCriterio.GRADUAÇÃO)
                .ComTipoPessoa(ETipoPessoa.FÍSICA)
                .PodendoGerarSegundaViaBoleto()
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(200)
                .ComSaldo(200)
                .ComDataVencimento(Today.AddDays(-10))
                .ComPessoa(pessoa)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComQuantidadeDiasAVencer(10)
                .ComQuantidadeMaximaParcelamento(10)
                .ComValor(100)
                .Criar();
            var enderecoCorrespondencia = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(1)
                .ComPessoaID(1)
                .ComBairro("Bairro")
                .ComCaixaPostal("123456")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComNumero("123456")
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .Criar();
            var pagadorPJ = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComCnpj("83991464000134")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(1)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var pagadorPessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComNome("Pessoa")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComCpfCnpj("99999999999")
                .ComPessoaID(1)
                .AdicionarEndereco(enderecoCorrespondencia)
                .Criar();
            var pagadorPF = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pagadorPessoa)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(10)
                .ComPagadorPessoa(pagadorEhPessoaJuridica ? (Pessoa)pagadorPJ : pagadorPF)
                .ComValor(200)
                .Criar();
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
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(-10))
                .ComValor(100)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(-10))
                .ComValor(100)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .Criar();
            boleto.Guias.Add(guia);
            boleto.Guias.Add(guia2);
            titulo.Guias.Add(guia);
            titulo.Guias.Add(guia2);
            return boleto;
        }
        private CriterioCobranca CriterioCobranca(ETipoCriterioCobranca tipoCriterioCobrancaValorID)
        {
            var tipoCriterio = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)tipoCriterioCobrancaValorID)
                .ComDescricao(tipoCriterioCobrancaValorID.Descricao())
                .Criar();
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(150)
                .ComTipoCriterioCobranca(tipoCriterio)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComNaturezaFinanceira(NaturezaFinanceiraBuilder
                    .CriarUmaNovaNaturezaFinanceira()
                    .ComNaturezaFinanceiraID(1)
                    .ComSituacao(ESituacao.ATIVO)
                    .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                    .ComGrupoParticionamento(GrupoParticionamentoBuilder
                        .CriarUmNovoGrupoParticionamento()
                        .ComNome("Grupo Particionamento")
                        .ComGrupoParticionamentoID(1)
                        .Criar())
                    .Criar())
                .ComValor(200)
                .Criar();
        }
        private void ConfigurarMock()
        {
            var convenio = ContaBancariaConvenioBuilder
                .CriarUmNovoConvenio()
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .ComContacaGrupoParticionamento(GrupoParticionamentoBuilder.CriarUmNovoGrupoParticionamento()
                    .ComGrupoParticionamentoID(1)
                    .ComNome("Test")
                    .Criar()).Criar();

            var contaBancaria = ContaBancariaBuilder
                .CriarUmaNovaContaBancaria()
                .ComContacaBancariaID(1)
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .ComCarteiraCobranca(ECarteiraCobranca.RG)
                .ComBanco(BancoBuilder.CriarUmNovoBanco().ComEBanco(EBanco.CAIXA_ECONOMICA_FEDERAL).Criar())
                .AdicionarConvenio(convenio)
                .Criar();

            convenio.ContaBancaria = contaBancaria;

            var caixa = CaixaBuilder
                .CriarUmNovoCaixa()
                .ComContaBancaria(contaBancaria)
                .Criar();

            _repository.Setup(_ => _.Atualizar(It.IsAny<Boleto>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<Boleto>())).Returns(true);
            _repository.Setup(_ => _.RetornaSequenciaNossoNumero()).Returns(999999);
            _caixaRepository.Setup(_ => _.ObterCaixaAtivoBoleto()).Returns(caixa);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
        }
    }
}