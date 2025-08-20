namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Financeiro
{
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class CancelarPagamentoCobrancaDividaAtivaAdmServiceTest : BoletoCobrancaDividaAtivaAdmServiceTest
    {
        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar_Pagamento()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.CancelarPagamentoDividaAtivaAdm(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Cobrança_Atual_Não_Possua_Pagamento_Ativo_Não_Deve_Permitir_Cancelar_Pagamento()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.SituacaoValorID = ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.CancelarPagamentoDividaAtivaAdm(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelamento_De_Pagamento_Realizado_O_Campo_SituaçãoPagamentoValorID_Não_Deve_Possuir_Valor()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.CancelarPagamentoDividaAtivaAdm(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(null, dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
        }

        [Test]
        public void Dado_Cancelamento_De_Pagamento_Realizado_A_Cobrança_Válida_Não_Deve_Possuir_Pagamento_Ativo()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.CancelarPagamentoDividaAtivaAdm(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.ControlesDePagamentosCancelados.Any());
        }

        [Test]
        public void Dado_Cancelamento_De_Pagamento_Realizado_O_Título_Do_Pagamento_Da_Cobrança_Válida_Deve_Estar_Cancelado()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.CancelarPagamentoDividaAtivaAdm(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.ControlesDePagamentosCancelados.Any(c => c.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.CANCELADO));
        }

        private DividaAtiva DividaAtivaValida()
        {
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpfCnpj(_usuarioLogado.CPF ?? _usuarioLogado.CNPJ)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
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
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(159)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtivaCobrancaPagamento.ControlesDePagamentos.Add(controlePagamento);
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .ComDataEmissao(Today)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComControlePagamento(controlePagamento)
                .AdicionarControleDePagamento(controlePagamento)
                .ComCertidaoDividaAtiva(cda)
                .ComValor(100)
                .Criar();
            controlePagamento.Cobranca = cobranca;
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComDataRecebimento(Today.AddYears(-2))
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            return dividaAtiva;
        }
    }
}