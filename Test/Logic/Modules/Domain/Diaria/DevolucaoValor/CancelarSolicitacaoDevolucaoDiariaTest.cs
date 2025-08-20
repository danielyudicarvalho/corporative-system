namespace Test.Logic.Modules.Domain.Diaria.DevolucaoValor
{
    using Builders.Diaria.DevolucaoValor;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;

    [TestFixture]
    public partial class DiariaDevolucaoSolicitacaoTest
    {
        [Test]
        public void Dado_Cancelar_Solicitação_De_Devolução_De_Valores_Em_Que_A_Solicitação_De_Diária_Não_Possua_Solicitação_De_Devolução_De_Valores_Valida_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaCancelarSolicitacaoDevolucaoValores();
            solicitacao.DevolucaoValorValida = null;

            solicitacao.CancelarSolicitacaoDevolucaoValor(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Devolução_De_Valores_Em_Que_A_Situação_Da_Solicitação_De_Devolução_De_Valores_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaCancelarSolicitacaoDevolucaoValores();
            solicitacao.DevolucaoValorValida.SituacaoValorID = ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES;

            solicitacao.CancelarSolicitacaoDevolucaoValor(_usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Devolução_De_Valores_Realizada_A_Solicitação_De_Devolução_De_Valores_Valida_Da_Solicitação_De_Diária_Deve_Ser_Cancelada()
        {
            var solicitacao = SolicitacaoValidaParaCancelarSolicitacaoDevolucaoValores();

            solicitacao.CancelarSolicitacaoDevolucaoValor(_usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDevolucaoValor.CANCELADA, solicitacao.DevolucaoValorValida.SituacaoValorID);
        }

        private DiariaSolicitacao SolicitacaoValidaParaCancelarSolicitacaoDevolucaoValores()
        {
            var devolucaoValor = DiariaDevolucaoValorBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacao()
                .ComSituacao(ESituacaoDiariaDevolucaoValor.PENDENTE)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS)
                .AdicionarDevolucaoValor(devolucaoValor)
                .ComDevolucaoValorValida(devolucaoValor)
                .Criar();
        }
    }
}