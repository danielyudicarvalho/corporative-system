namespace Test.Logic.Modules.Domain.Diaria.DevolucaoValor
{
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria.DevolucaoValor;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public partial class DiariaDevolucaoSolicitacaoTest
    {
        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Em_Que_A_Solicitação_De_Diária_Não_Possua_Devolução_De_Valor_Valida_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaRealizarDevolucaoValores();
            solicitacao.DevolucaoValorValida = null;

            solicitacao.RealizarDevolucaoValor(RealizarDevolucaoTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Em_Que_A_Devolução_De_Valor_Valida_Da_Solicitação_De_Diária_Não_Esteja_Pendente_Ou_Rejeitada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaRealizarDevolucaoValores();
            solicitacao.DevolucaoValorValida.SituacaoValorID = ESituacaoDiariaDevolucaoValor.CANCELADA;

            solicitacao.RealizarDevolucaoValor(RealizarDevolucaoTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Em_Que_O_Comprovante_De_Pagamento_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaRealizarDevolucaoValores();
            var realizarDevolucaoTela = RealizarDevolucaoTela();
            realizarDevolucaoTela.ComprovantePagamento = null;

            solicitacao.RealizarDevolucaoValor(realizarDevolucaoTela, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Realizada_A_Situação_Da_Solicitação_De_Devolução_De_Valor_Valida_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Análise_Da_Devolução_De_Valores()
        {
            var solicitacao = SolicitacaoValidaParaRealizarDevolucaoValores();

            solicitacao.RealizarDevolucaoValor(RealizarDevolucaoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES, solicitacao.DevolucaoValorValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Realizada_A_Solicitação_De_Devolução_De_Valor_Valida_Da_Solicitação_De_Diária_Deve_Deve_Possuir_Devolução_Item_Valida()
        {
            var solicitacao = SolicitacaoValidaParaRealizarDevolucaoValores();

            solicitacao.RealizarDevolucaoValor(RealizarDevolucaoTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, solicitacao.DevolucaoValorValida.DevolucaoItemValida);
        }

        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Realizada_A_Solicitação_De_Devolução_De_Valor_Valida_Da_Solicitação_De_Diária_Deve_Deve_Possuir_Devolução_Item_Valida_Com_Os_Valores_Informados_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaRealizarDevolucaoValores();
            var realizarDevolucaoTela = RealizarDevolucaoTela();

            solicitacao.RealizarDevolucaoValor(realizarDevolucaoTela, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(realizarDevolucaoTela.Observacao, solicitacao.DevolucaoValorValida.DevolucaoItemValida.Observacao);
        }

        private DiariaDevolucaoValorItem RealizarDevolucaoTela()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .Criar();
            return DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .ComObservacao("Observação")
                .ComComprovantePagamento(anexo)
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaRealizarDevolucaoValores()
        {
            var devolucaoValor = DiariaDevolucaoValorBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacao()
                .ComSituacao(ESituacaoDiariaDevolucaoValor.PENDENTE)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES)
                .ComDevolucaoValorValida(devolucaoValor)
                .Criar();
        }
    }
}