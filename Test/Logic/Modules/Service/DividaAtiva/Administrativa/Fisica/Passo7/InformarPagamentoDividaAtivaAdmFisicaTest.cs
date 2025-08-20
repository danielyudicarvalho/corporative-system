namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo7
{
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public class InformarPagamentoDividaAtivaAdmFisicaTest : BaseDividaAtivaAdmFisicaTest
    {
        private const string NossoNumero = "240000000000833685";

        [Test]
        public void Ao_Informar_Pagamento_E_Não_Encontrar_A_Dívida_Na_Base_De_Dados_Retornar_Quebra_Regra()
        {
            var dividaAtiva = _service.InformarPagamento(0, true, null, ETipoCobrancaDividaAtiva.CDA, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_E_Não_E_A_Dívida_Não_Com_A_Situação_PRÉ_CADASTRO_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            divida.SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, null, ETipoCobrancaDividaAtiva.CDA, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_E_A_Dívida_Não_Possui_As_Informações_Do_Processo_Passo_2_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            divida.DividaAtivaAI = null;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, null, ETipoCobrancaDividaAtiva.CDA, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_E_A_Dívida_Não_Possui_Cobranca_Ativa_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            divida.Cobrancas.Clear();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, null, ETipoCobrancaDividaAtiva.CDA, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_E_A_Dívida_Não_For_Possível_Obter_O_Boleto_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>()));

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CDA, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_E_O_Tipo_De_Cobranca_Informado_Não_Estiver_Ativo_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(ObterTitulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CDA, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_E_O_Boleto_Não_Pertencer_Ao_Interessado_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var titulo = ObterTitulo();
            titulo.Pessoa.CpfCnpj = "92328771122";
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(titulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_E_O_Boleto_For_De_Parcelamento_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            var titulo = ObterTitulo();
            titulo.TotalParcelas = 2;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(titulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_De_Uma_Dívida_De_Anuidade_E_O_Tipo_Critério_For_Diferente_Dívida_Ativa_em_Fase_Administrativa_Tributária_Anuidade_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            divida.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var titulo = ObterTitulo();
            titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(titulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_De_Uma_Dívida_De_Auto_de_infração_E_O_Tipo_Critério_For_Diferente_De_Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_Multas_Retornar_Quebra_Regra()
        {
            var divida = ObterDivida();
            divida.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            var titulo = ObterTitulo();
            titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Multa________PF________Alínea_A________Grau_Máximo;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(titulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Que_Atenda_A_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(ObterTitulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Verificar_Se_O_Pagamento_Ficou_Ativo()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(ObterTitulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.All(x => x.ControlePagamentoValido.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO), dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Verificar_Se_O_Passo7_Foi_Gravado()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(ObterTitulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Passos.Any(x => x.PassoValorID == EPassoDividaAtiva.Passo_7________Informações_de_Pagamento), dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Verificar_Se_O_UsuarioID_Foi_Gravado()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(ObterTitulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Passos.Any(x => x.UsuarioID == _usuarioLogado.UsuarioID), dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Verificar_Se_O_Titulo_Foi_Atribuido()
        {
            var divida = ObterDivida();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(ObterTitulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.All(x => x.ControlePagamentoValido.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO && x.ControlePagamentoValido.Pagamento.TituloID == ObterTitulo().TituloID), dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Para_Uma_Dívida_Que_Ja_Possuia_Pagamento_Para_Um_Tipo_Diferente_Deve_Cancelar_O_Pagamento_Diferente_Do_Informado()
        {
            var divida = ObterDivida();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR("AR147852BR")
                .ComDataRecebimentoAR(Now.AddDays(-1))
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(9999)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1)
                .ComTitulo(titulo)
                .ComUsuarioCadastroID(99)
                .ComDataCadastro(Today)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            pagamento.ControlesDePagamentos.Add(controlePagamento);
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(divida.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComValor(100)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .AdicionarControleDePagamento(controlePagamento)
                .Criar();
            divida.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);
            tituloFinanceiroRepository.Setup(x => x.ObterPorNossoNumeroDeBoleto(It.IsAny<string>())).Returns(ObterTitulo);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, true, NossoNumero, ETipoCobrancaDividaAtiva.CADIN, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.Any(x => x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Carta_de_Cobrança && x.ControlesDePagamentosCancelados.Any()), dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Para_Uma_Dívida_E_Informar_Que_Não_Esta_Em_Pagamento_Todas_Cobrancas_Ativas_Devem_Ter_Os_Pagamentos_Cancelados()
        {
            var divida = ObterDivida();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR("AR147852BR")
                .ComDataRecebimentoAR(Now.AddDays(-1))
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(9999)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1)
                .ComTitulo(titulo)
                .ComUsuarioCadastroID(99)
                .ComDataCadastro(Today)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            pagamento.ControlesDePagamentos.Add(controlePagamento);
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(divida.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .AdicionarControleDePagamento(controlePagamento)
                .Criar();
            divida.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, false, null, 0, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.CobrancasAtivas.Any(t => t.ControlesDePagamentos.All(x => x.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO)), dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Para_Uma_Dívida_E_Informar_Que_Não_Esta_Em_Pagamento_Passo7_Deve_Ser_Gravado()
        {
            var divida = ObterDivida();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR("AR147852BR")
                .ComDataRecebimentoAR(Now.AddDays(-1))
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(9999)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1)
                .ComTitulo(titulo)
                .ComUsuarioCadastroID(99)
                .ComDataCadastro(Today)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            pagamento.ControlesDePagamentos.Add(controlePagamento);
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(divida.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .AdicionarControleDePagamento(controlePagamento)
                .Criar();
            divida.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, false, null, 0, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Passos.Any(t => t.PassoValorID == EPassoDividaAtiva.Passo_7________Informações_de_Pagamento), dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Pagamento_Para_Uma_Dívida_E_Informar_Que_Não_Esta_Em_Pagamento_UsuarioID_Deve_Ser_Gravado()
        {
            var divida = ObterDivida();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .ComNumeroAR("AR147852BR")
                .ComDataRecebimentoAR(Now.AddDays(-1))
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(9999)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1)
                .ComTitulo(titulo)
                .ComUsuarioCadastroID(99)
                .ComDataCadastro(Today)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            pagamento.ControlesDePagamentos.Add(controlePagamento);
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(divida.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComControlePagamento(controlePagamento)
                .AdicionarControleDePagamento(controlePagamento)
                .Criar();
            divida.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(divida);

            var dividaAtiva = _service.InformarPagamento(divida.DividaAtivaID, false, null, 0, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Passos.Any(t => t.UsuarioID == _usuarioLogado.UsuarioID), dividaAtiva.ObterMensagensPorExtenso());
        }

        private Titulo ObterTitulo()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("32747587444")
                .ComNome("Teste")
                .ComPessoaID(25)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComQuantidadeMaximaParcelamento(10)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComPessoaID(25)
                .ComTituloID(65)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(pessoa)
                .Criar();

            var valorParcela = new decimal(500 / 2);
            for (var i = 1; i <= 2; i++)
            {
                var boleto = BoletoBuilder
                    .CriarUmNovoBoleto()
                    .ComBoletoID(i)
                    .ComDataVencimento(Today.AddMonths(i))
                    .ComValor(valorParcela)
                    .ComSituacao(ESituacaoBoleto.PENDENTE)
                    .ComNossoNumero("123456668779878978" + i)
                    .ComPagadorPessoa(pessoa)
                    .Criar();
                var guia = GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(i)
                    .ComBoleto(boleto)
                    .ComNumeroDeParcela(i)
                    .ComSituacao(ESituacaoGuia.ATIVO)
                    .ComCriterioCobranca(criterioCobranca)
                    .ComValor(boleto.Valor)
                    .ComDataVencimento(boleto.DataVencimento)
                    .ComExercicio(criterioCobranca.AnoReferencia)
                    .Criar();
                guia.Titulo = titulo;
                boleto.Guias.Add(guia);
                titulo.Guias.Add(guia);
            }

            titulo.Valor = titulo.Guias.Sum(g => g.Valor);
            titulo.Saldo = titulo.Valor;
            titulo.DataVencimento = titulo.Guias.Max(g => g.DataVencimento);
            return titulo;
        }
        private DividaAtiva ObterDivida()
        {
            var dividaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(5)
                .ComDataRecebimentoAR(Today)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDataEnvio(Today)
                .ComDataRecebimentoAR(Today)
                .ComNumeroAR("123456")
                .ComDividaAtivaCADINID(25)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComValor(100)
                .ComCADIN(cadin)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("32747587444")
                .ComProcessoAdmInteressadoID(5)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Teste")
                .ComPessoaID(25)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarInteressado(interessado)
                .ComNumeroProtocolo("123456")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaAI(dividaAI)
                .ComDataRecebimento(Today)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(5)
                .ComProcessoAdministrativoID(5)
                .ComDividaAtivaID(5)
                .AdicionarCobranca(cobranca)
                .ComProcessoAdministrativo(processoAdm)
                .Criar();
        }
    }
}