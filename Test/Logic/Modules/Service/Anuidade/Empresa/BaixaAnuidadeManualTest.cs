namespace Test.Logic.Modules.Service.Anuidade.Empresa
{
    using System.Collections.Generic;
    using System.Linq;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Empresa;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using global::Domain.Logic.Services.Anuidade.Empresa;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class BaixaAnuidadeManualTest : BaseServiceTest
    {
        private readonly IAnuidadeEmpresaService _service;
        private readonly Mock<IAnuidadeEmpresaRepository> _repository;
        private readonly Mock<ITituloFinanceiroRepository> _tituloFinanceiroRepository;
        private readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private readonly Mock<IAnuidadeEmpresaParcelaRepository> _anuidadeParcelaRepository;
        private readonly Mock<IEmpresaSistemaRepository> _empresaRepository;
        private readonly int _numeroParcela;

        public BaixaAnuidadeManualTest()
        {
            _repository = new Mock<IAnuidadeEmpresaRepository>();
            _tituloFinanceiroRepository = new Mock<ITituloFinanceiroRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _anuidadeParcelaRepository = new Mock<IAnuidadeEmpresaParcelaRepository>();
            _empresaRepository = new Mock<IEmpresaSistemaRepository>();
            _numeroParcela = 1;

            _repository.Setup(x => x.AtualizarTodos(It.IsAny<List<AnuidadeEmpresa>>())).Returns(true);

            _service = new AnuidadeEmpresaService(_repository.Object, _criterioCobrancaRepository.Object, _empresaRepository.Object, _anuidadeParcelaRepository.Object, _tituloFinanceiroRepository.Object);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_E_Nao_For_Possivel_Obter_As_Anuidades_Pelo_ID_Do_Titulo_Financeiro_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>()));

            var anuidade = _service.BaixarManual(0, _numeroParcela, Now, 1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_E_A_Parcela_Da_Mesma_Ja_Possuir_Data_De_Baixa_Manual_Retornar_Quebra_De_Regra()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).DataPagamentoBaixaManual = Today;
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);

            var anuidade = _service.BaixarManual(0, _numeroParcela, Now, 1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_E_A_Parcela_Da_Mesma_Ja_Possuir_Data_De_Pagamento_Retornar_Quebra_De_Regra()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).DataPagamento = Today;
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);

            var anuidade = _service.BaixarManual(0, _numeroParcela, Now, 1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_E_A_Parcela_Da_Mesma_Ja_Possuir_Situacao_De_Baixa_Retornar_Quebra_De_Regra()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);

            var anuidade = _service.BaixarManual(0, _numeroParcela, Now, 1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_E_A_Parcela_Possuir_Guia_Ativa_Vinculada_E_Nao_Possuir_Boleto_ID_Retornar_Quebra_De_Regra()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela);
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidadeBD.First().Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);

            var anuidade = _service.BaixarManual(0, _numeroParcela, Now, 1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_E_O_Valor_Do_Pagamento_For_Menor_Ou_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidadeBD.First().Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);
            var dataBaixa = Today;

            var anuidade = _service.BaixarManual(0, _numeroParcela, dataBaixa, 0, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_E_A_Data_Do_Pagamento_For_Futura_Retornar_Quebra_De_Regra()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidadeBD.First().Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);
            var dataBaixa = Today.AddDays(1);

            var anuidade = _service.BaixarManual(0, _numeroParcela, dataBaixa, 1, _usuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_A_Data_Do_Pagamento_Deve_Ser_A_Informada()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidadeBD.First().Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);
            var dataBaixa = Today;

            var anuidade = _service.BaixarManual(0, _numeroParcela, dataBaixa, 1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(dataBaixa, anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).DataPagamento);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_A_Data_A_Data_De_Validade_Deve_Ser_Hoje_Acrescida_De_5_Dias()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidadeBD.First().Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);
            var dataBaixa = Today;

            var anuidade = _service.BaixarManual(0, _numeroParcela, dataBaixa, 1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(Today.AddDays(5), anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).DataValidadePagamentoBaixaManual.Value.Date);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_A_Situacao_Da_Baixa_Deve_Ser_Baixado_Manual()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidadeBD.First().Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);
            var dataBaixa = Today;

            var anuidade = _service.BaixarManual(0, _numeroParcela, dataBaixa, 1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBaixaAnuidade.BAIXADO_MANUAL, anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).SituacaoBaixaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_O_Valor_Pago_Deve_Corresponder_Ao_Informado()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidadeBD.First().Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);
            var dataBaixa = Today;
            var valorPago = 6;

            var anuidade = _service.BaixarManual(0, _numeroParcela, dataBaixa, valorPago, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorPago, anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).ValorPago);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_O_Usuario_Que_Realizou_A_Baixa_Deve_Ser_O_Logado()
        {
            var anuidadeBD = AnuidadesValidasParaBaixa();
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidadeBD.First().Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(anuidadeBD);
            var dataBaixa = Today;

            var anuidade = _service.BaixarManual(0, _numeroParcela, dataBaixa, 1, _usuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, anuidadeBD.First().Parcelas.First(x => x.NumeroParcela == _numeroParcela).UsuarioIDDataPagamentoBaixaManual);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Tipo_Da_Anuidade_Não_Seja_Primeira_Anuidade_Ou_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Não_Deve_Sofrer_Alteração()
        {
            var anuidade = AnuidadesValidasParaBaixa().First();
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidade.Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeEmpresa> { anuidade }.AsQueryable());

            var retorno = _service.BaixarManual(anuidade.TituloID, _numeroParcela, Today, 1, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, anuidade.EmpresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Tipo_Da_Anuidade_Seja_Primeira_Anuidade_A_Situação_Da_Empresa_Deve_Ser_Ativa()
        {
            var anuidade = AnuidadesValidasParaBaixa().First();
            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidade.Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeEmpresa> { anuidade }.AsQueryable());

            var retorno = _service.BaixarManual(anuidade.TituloID, _numeroParcela, Today, 1, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.ATIVA, anuidade.EmpresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Deve_Ser_Ativa()
        {
            var anuidade = AnuidadesValidasParaBaixa().First();
            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            anuidade.EmpresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidade.Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeEmpresa> { anuidade }.AsQueryable());

            var retorno = _service.BaixarManual(anuidade.TituloID, _numeroParcela, Today, 1, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.ATIVA, anuidade.EmpresaSistema.SituacaoEmpresaSistemaValorID);
        }

        //[Test]
        //public void Dado_Realizar_Ativação_Empresa_Em_Que_A_Anuidade_Seja_De_Renegociação_E_A_Mesma_Não_Possua_Título_De_Origem_Com_Anuidade_Do_Tipo_Primeira_Anuidade_Ou_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Não_Deve_Sofrer_Alteração()
        //{
        //    //var empresaSistema = EmpresaSistemaValidaParaSerAtivada();
        //    //var boleto = BoletoBuilder
        //    //    .CriarUmNovoBoleto()
        //    //    .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
        //    //    .Criar();
        //    //var movimento = TituloMovimentoBuilder
        //    //    .CriarUmNovoTituloMovimento()
        //    //    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
        //    //    .ComValor(150)
        //    //    .Criar();
        //    //var guia = GuiaBuilder
        //    //    .CriarUmaGuia()
        //    //    .ComSituacao(ESituacaoGuia.ATIVO)
        //    //    .ComValor(150)
        //    //    .ComNumeroDeParcela(1)
        //    //    .AdicionarMovimento(movimento)
        //    //    .ComBoleto(boleto)
        //    //    .Criar();
        //    //var titulo = TituloBuilder
        //    //    .CriarUmTitulo()
        //    //    .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Renegociação_Anuidade_PJ)
        //    //    .ComDuasAnuidadesRenegociadasDeEmpresa(Today.Year, 1000)
        //    //    .ComValor(150)
        //    //    .ComTotalDeParcelas(1)
        //    //    .ComPagamento(150)
        //    //    .AdicionarGuia(guia)
        //    //    .ComSituacao(ESituacaoTitulo.ATIVO)
        //    //    .Criar();
        //    //titulo.AnuidadesEmpresaAtivas.ToList().ForEach(anuidade => anuidade.TipoAnuidadeValorID = ETipoAnuidade.Integral);
        //    //empresaSistema.AnuidadesEmpresa = titulo.AnuidadesEmpresa;
        //    //empresaSistema.TitulosFinanceiro.Clear();
        //    //empresaSistema.TitulosFinanceiro.Add(titulo);
        //    //empresaSistema.Solicitacoes.First().Titulos.Clear();
        //    //empresaSistema.Solicitacoes.First().Titulos.Add(titulo);
        //    //_repository.Setup(x => x.ObterSolicitacoesComPagamentoQueNaoExecutouRotina()).Returns(new List<Solicitacao> { empresaSistema.Solicitacoes.First() }.AsQueryable());
        //    var anuidade = AnuidadesValidasParaBaixa().First();
        //    anuidade.Parcelas.First(x => x.NumeroParcela == numeroParcela).BoletoID = 5;
        //    anuidade.Parcelas.First(x => x.NumeroParcela == numeroParcela).Guias.Add(GuiaBuilder
        //        .CriarUmaGuia()
        //        .ComSituacao(ESituacaoGuia.ATIVO)
        //        .ComValor(anuidade.Titulo.Valor)
        //        .ComNumeroDeParcela(numeroParcela)
        //        .ComBoletoID(5)
        //        .Criar());
        //    repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeEmpresa> { anuidade }.AsQueryable());

        //    var retorno = service.BaixarManual(anuidade.TituloID, numeroParcela, Today, 1, _usuarioLogado);

        //    Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, anuidade.EmpresaSistema.SituacaoEmpresaSistemaValorID);
        //}

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Cancelamento_De_Registro_E_O_Tipo_Da_Anuidade_Seja_Diferente_De_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Não_Deve_Sofrer_Alteração()
        {
            var anuidade = AnuidadesValidasParaBaixa().First();
            anuidade.EmpresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO;
            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidade.Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeEmpresa> { anuidade }.AsQueryable());

            var retorno = _service.BaixarManual(anuidade.TituloID, _numeroParcela, Today, 1, _usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, anuidade.EmpresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Cancelamento_De_Registro_E_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Deve_Ser_Ativa()
        {
            var anuidade = AnuidadesValidasParaBaixa().First();
            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            anuidade.EmpresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidade.Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeEmpresa> { anuidade }.AsQueryable());

            var retorno = _service.BaixarManual(anuidade.TituloID, _numeroParcela, Today, 1, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.ATIVA, anuidade.EmpresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Interrupção_De_Registro_Por_Falta_De_Pagamento_E_O_Tipo_Da_Anuidade_Seja_Diferente_De_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Não_Deve_Sofrer_Alteração()
        {
            var anuidade = AnuidadesValidasParaBaixa().First();
            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Primeira_Anuidade;
            anuidade.EmpresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidade.Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeEmpresa> { anuidade }.AsQueryable());

            var retorno = _service.BaixarManual(anuidade.TituloID, _numeroParcela, Today, 1, _usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.INATIVA, anuidade.EmpresaSistema.SituacaoEmpresaSistemaValorID);
        }

        [Test]
        public void Ao_Realizar_Baixa_Manual_Em_Que_O_Motivo_Da_Inativação_Seja_Interrupção_De_Registro_Por_Falta_De_Pagamento_E_O_Tipo_Da_Anuidade_Seja_Proporcional_De_Reabilitação_A_Situação_Da_Empresa_Deve_Ser_Ativa()
        {
            var anuidade = AnuidadesValidasParaBaixa().First();
            anuidade.TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            anuidade.EmpresaSistema.MotivoSituacaoValorID = EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).BoletoID = 5;
            anuidade.Parcelas.First(x => x.NumeroParcela == _numeroParcela).Guias.Add(GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(anuidade.Titulo.Valor)
                .ComNumeroDeParcela(_numeroParcela)
                .ComBoletoID(5)
                .Criar());
            _repository.Setup(x => x.ObterAnuidadesAtivaPorTituloID(It.IsAny<int>())).Returns(new List<AnuidadeEmpresa> { anuidade }.AsQueryable());

            var retorno = _service.BaixarManual(anuidade.TituloID, _numeroParcela, Today, 1, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoEmpresaSistema.ATIVA, anuidade.EmpresaSistema.SituacaoEmpresaSistemaValorID);
        }

        private IQueryable<AnuidadeEmpresa> AnuidadesValidasParaBaixa()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComSituacao(ESituacaoEmpresaSistema.INATIVA)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 500)
                .Criar();
            return new List<AnuidadeEmpresa>{AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComAno(Today.Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .EmAbertoSemBoleto()
                .ComEmpresaSistema(empresaSistema)
                .Criar()

            }.AsQueryable();
        }
    }
}