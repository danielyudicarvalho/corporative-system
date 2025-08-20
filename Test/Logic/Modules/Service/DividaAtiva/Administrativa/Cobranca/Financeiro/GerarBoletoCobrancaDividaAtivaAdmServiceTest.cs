namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Financeiro
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Fiscalizacao;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarBoletoCobrancaDividaAtivaAdmServiceTest : BoletoCobrancaDividaAtivaAdmServiceTest
    {
        private readonly DateTime _dataLimiteEnvioProtesto = new DateTime(2019, (int)EMes.NOVEMBRO, 1).LastDayOfMonth();

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Boleto()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.GerarBoletoDividaAtivaAdm(1, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Gerar_Boleto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_CDA_Gerada_Ou_Carta_De_Cobrança_Gerar_Ou_Em_Protesto_Ou_Aguardando_Prazo_CADIN_Não_Deve_Permitir_Gerar_Boleto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.EXECUÇÃO_FISCAL;
            dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID = ETipoCobrancaDividaAtiva.Execução_Fiscal;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Possua_Cobrança_Ativa_Não_Deve_Permitir_Gerar_Boleto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.Cobrancas.ToList().ForEach(c => c.SituacaoValorID = ESituacaoDividaAtivaCobranca.CANCELADA);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Do_Pagamento_Esteja_Preenchida_Não_Deve_Permitir_Gerar_Boleto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Cobrança_Possua_Boleto_Não_Vencido_Não_Deve_Permitir_Gerar_Boleto()
        {
            var dividaAtiva = DividaAtivaValida();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(10))
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .ComDividaAtivaCobrancaPagamentoID(15742)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtiva.DividaAtivaCobrancaValida.DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Boleto_Em_Que_O_Critério_De_Cobrança_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Boleto()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComValorAtualizado(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComCalculo("Cálculo")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculo);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Boleto_Em_Que_A_Cobrança_Esteja_Em_Protesto_E_O_Critério_De_Cobrança_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Boleto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEnvioProtesto = _dataLimiteEnvioProtesto;
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataProtesto = _dataLimiteEnvioProtesto.AddDays(1);
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.EM_PROTESTO;
            dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID = ETipoCobrancaDividaAtiva.Protesto;
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComValorAtualizado(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComCalculo("Cálculo")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculo);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(dividaAtiva));
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Boleto_Em_Que_A_Cobrança_Esteja_Em_Protesto_E_O_Critério_De_Cobrança_Não_Possua_Valor_Não_Deve_Permitir_Gerar_Boleto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEnvioProtesto = _dataLimiteEnvioProtesto;
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataProtesto = _dataLimiteEnvioProtesto.AddDays(1);
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.EM_PROTESTO;
            dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID = ETipoCobrancaDividaAtiva.Protesto;
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComValorAtualizado(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComCalculo("Cálculo")
                .Criar();
            var criterioCobrancaEmolumentoCartorio = CriterioCobrancaEmolumentoCartorio();
            criterioCobrancaEmolumentoCartorio.Valor = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculo);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(dividaAtiva)).Returns(criterioCobrancaEmolumentoCartorio);
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Boleto_Realizada_O_Campo_SituaçãoPagamentoValorID_Da_Dívida_Ativa_Deve_Ser_Em_Pagamento()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComValorAtualizado(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComCalculo("Cálculo")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculo);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(dividaAtiva));
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO, dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
        }

        [Test]
        public void Dada_Geração_De_Boleto_Realizada_A_Última_Cobrança_Válida_Da_Dívida_Ativa_Deve_Possuir_Pagamento_Com_Memória_De_Cálculo()
        {
            var dividaAtiva = DividaAtivaValida();
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComValorAtualizado(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComCalculo("Cálculo")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculo);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(dividaAtiva));
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido);
            Assert.AreNotEqual(null, dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido?.MemoriaCalculo);
        }

        [Test]
        public void Dada_Geração_De_Boleto_Realizada_O_Título_De_Pagamento_Deve_Corresponder_As_Memórias_De_Cálculo()
        {
            var dividaAtiva = DividaAtivaValida();
            var criterioAcrescimo = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1546)
                .ComAnoReferencia(Today.Year)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(15)
                .ComCreditoPlanoContasContabilID(45)
                .ComDebitoPlanoContasContabilID(45)
                .Criar();
            var acrescimoRecalculoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(145)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioAcrescimo)
                .Criar();
            var acrescimoINPC = DividaAtivaMemoriaCalculoAcrescimoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
                .ComValor(new decimal(5.14))
                .ComAcrescimoDecrescimo(acrescimoRecalculoINPC)
                .Criar();
            var acrescimoDecrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(144)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioAcrescimo)
                .Criar();
            var acrescimoJuros = DividaAtivaMemoriaCalculoAcrescimoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
                .ComValor(new decimal(9.54))
                .ComAcrescimoDecrescimo(acrescimoDecrescimoJuros)
                .Criar();
            var acrescimoJurosMulta = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(143)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioAcrescimo)
                .Criar();
            var acrescimoMulta = DividaAtivaMemoriaCalculoAcrescimoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
                .ComValor(7)
                .ComAcrescimoDecrescimo(acrescimoJurosMulta)
                .Criar();
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComValorAtualizado(dividaAtiva.DividaAtivaCobrancaValida.Valor + acrescimoINPC.Valor + acrescimoJuros.Valor + acrescimoMulta.Valor)
                .AdicionarAcrescimo(acrescimoMulta)
                .AdicionarAcrescimo(acrescimoINPC)
                .AdicionarAcrescimo(acrescimoJuros)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComCalculo("Cálculo")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculo);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(dividaAtiva));
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(memoriaCalculo.ValorAtualizado, dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Valor);
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Guias.Where(g => !g.EhGuiaPrincipal).All(g => memoriaCalculo.Acrescimos.Any(a => a.Valor == g.Valor)));
        }

        [Test]
        public void Dada_Geração_De_Boleto_Realizada_Em_Que_A_Cobrança_Esteja_Em_Protesto_O_Título_De_Pagamento_Deve_Possuir_Boleto_De_Emolumento_De_Cartório()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEnvioProtesto = _dataLimiteEnvioProtesto;
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataProtesto = _dataLimiteEnvioProtesto.AddDays(1);
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.EM_PROTESTO;
            dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID = ETipoCobrancaDividaAtiva.Protesto;
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComValorAtualizado(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComCalculo("Cálculo")
                .Criar();
            var criterioCobrancaEmolumentoCartorio = CriterioCobrancaEmolumentoCartorio();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculo);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(dividaAtiva)).Returns(criterioCobrancaEmolumentoCartorio);
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Guias.Any(g => g.CriterioCobranca.TipoCriterioCobrancaID == criterioCobrancaEmolumentoCartorio.TipoCriterioCobrancaID));
            Assert.AreEqual(2, dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Guias.Count);
            Assert.AreEqual(criterioCobrancaEmolumentoCartorio.Valor, dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Guias.First(g => g.CriterioCobranca.TipoCriterioCobrancaID == criterioCobrancaEmolumentoCartorio.TipoCriterioCobrancaID).Valor);
        }

        [Test]
        public void Dada_Geração_De_Boleto_Realizada_Em_Que_A_Cobrança_Esteja_Em_Protesto_Com_Data_De_Envio_Maior_Que_Novembro_De_2019_O_Título_De_Pagamento_Não_Deve_Possuir_Boleto_De_Emolumento_De_Cartório()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEnvioProtesto = _dataLimiteEnvioProtesto.AddDays(1);
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataProtesto = _dataLimiteEnvioProtesto.AddDays(2);
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.EM_PROTESTO;
            dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID = ETipoCobrancaDividaAtiva.Protesto;
            var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComValorAtualizado(dividaAtiva.DividaAtivaCobrancaValida.Valor)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComCalculo("Cálculo")
                .Criar();
            var criterioCobrancaEmolumentoCartorio = CriterioCobrancaEmolumentoCartorio();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaPagamento(It.IsAny<DividaAtiva>(), It.IsAny<UsuarioLogado>())).Returns(memoriaCalculo);
            _criterioCobrancaRepository.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(dividaAtiva)).Returns(criterioCobrancaEmolumentoCartorio);
            _boletoService.Setup(_ => _.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto());

            dividaAtiva = _service.GerarBoletoDividaAtivaAdm(dividaAtiva.DividaAtivaID, Today, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.Guias.Any(g => g.CriterioCobranca.TipoCriterioCobrancaID == criterioCobrancaEmolumentoCartorio.TipoCriterioCobrancaID));
        }

        private DividaAtiva DividaAtivaValida()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpf(_usuarioLogado.CPF)
                .Criar();
            var sumarioAnexo = new SumarioAnexo
            {
                SumarioAnexoID = 1,
                ArquivoID = Guid.NewGuid(),
                SituacaoValorID = ESituacaoSumarioAnexo.ATIVO
            };
            var documentoCDA = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(15963)
                .ComTitulo("Titulo")
                .ComSumarioAnexo(sumarioAnexo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComAreaCadastro(areaAtual)
                .ComDataAssinatura(Today)
                .Criar();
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
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarDocumento(documentoCDA)
                .AdicionarInteressado(interessado)
                .Criar();
            interessado.ProcessoAdministrativo = processoAdministrativo;
            interessado.ProcessoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            documentoCDA.Processo = processoAdministrativo;
            documentoCDA.ProcessoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .ComProcessoAdmDocumento(documentoCDA)
                .ComDataEmissao(Today)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComCertidaoDividaAtiva(cda)
                .ComValor(100)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            var dataRecebimento = Today.AddYears(-2);
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(dataRecebimento.Year - 2)
                .ComValorOriginal(500)
                .ComValorDevido(501)
                .ComValorCorrigido(501)
                .ComDataPrescricao(dataRecebimento.AddYears(5))
                .ComAnuidadeProfissionalID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(dataRecebimento.Year - 1)
                .ComDataPrescricao(dataRecebimento.AddYears(6))
                .ComAnuidadeProfissionalID(60)
                .ComValorOriginal(601)
                .ComValorDevido(601)
                .ComValorCorrigido(601)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(547)
                .ComCep("99999999")
                .ComBairro("Bairro")
                .ComComplemento("Complemento")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(10)
                .ComNumero("159")
                .Criar();
            var dividaAtivaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(1)
                .ComDataAutuacao(Today.AddDays(-20))
                .ComValorDevido(600)
                .ComValorOriginal(500)
                .ComIrregularidadeFiscalizadaID(50)
                .ComSituacaoPenalidade(ESituacaoPenalidadeDividaAtiva.Grau_mínimo)
                .ComDataTermoInicial(Today.AddDays(60))
                .ComEnderecoAutuado(enderecoAutuado)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComDataRecebimento(dataRecebimento)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaCobrancaValida(cobranca)
                .ComDividaAtivaAI(dividaAtivaAI)
                .AdicionarCobranca(cobranca)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .Criar();
            anuidade1.DividaAtiva = dividaAtiva;
            anuidade2.DividaAtiva = dividaAtiva;
            return dividaAtiva;
        }
        private CriterioCobranca CriterioCobranca(DividaAtiva dividaAtiva)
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
                .ComTipoCriterioCobranca(dividaAtiva.ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.INPC_PF : ETipoCriterioCobranca.INPC_PJ)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var criterioAtualizacaoMonetaria = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(3)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(dividaAtiva.ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.Atualização_Monetária_Sobre_Multas_De_Infrações_PF : ETipoCriterioCobranca.Atualização_Monetária_Sobre_Multas_De_Infrações_PJ)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var criterioMulta = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(4)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(dividaAtiva.ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.Multas_Sobre_Autos_De_Infrações_PF : ETipoCriterioCobranca.Multas_Sobre_Autos_De_Infrações_PJ)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var criterioJuros = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(6)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(dividaAtiva.ObterInteressado().TipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.Juros_De_Mora_Sobre_Multas_De_Infrações_PF : ETipoCriterioCobranca.Juros_De_Mora_Sobre_Multas_De_Infrações_PJ)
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
                .ComTipoCriterioCobrancaID((int)dividaAtiva.ObterTipoCriterioCobranca())
                .ComDescricao(dividaAtiva.ObterTipoCriterioCobranca().Descricao())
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
        private CriterioCobranca CriterioCobrancaEmolumentoCartorio()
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
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_Emolumento_Cartório_Pessoa_Física)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_Emolumento_Cartório_Pessoa_Física.Descricao())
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
    }
}