namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Alterar_Situação_Para_Documentação_Recebida_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Possua_Situação_Válida_Para_Permitir_A_Atualização_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA;
            var alterarSituacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA)
                .Criar();

            solicitacao.AlterarSituacao(alterarSituacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Documentação_Recebida_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Documentação_Recebida()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO;
            var alterarSituacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA)
                .Criar();

            solicitacao.AlterarSituacao(alterarSituacaoTela, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Documentação_Recebida_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO;
            var alterarSituacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA)
                .Criar();

            solicitacao.AlterarSituacao(alterarSituacaoTela, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA));
        }
    }
}