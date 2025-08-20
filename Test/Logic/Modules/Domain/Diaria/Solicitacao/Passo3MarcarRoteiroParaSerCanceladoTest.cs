namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Marcar_Roteiro_Para_Ser_Cancelado_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO;

            solicitacao.MarcarRoteiroParaSerCancelado(solicitacao.Roteiros.First().Numero, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Roteiro_Para_Ser_Cancelado_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Roteiro_Marcado_Para_Ser_Cancelado()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.MarcarRoteiroParaSerCancelado(solicitacao.Roteiros.First().Numero, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Roteiros.Any(r => r.Cancelado && r.SituacaoValorID == ESituacaoDiariaSolicitacaoRoteiro.ATIVO));
        }
    }
}