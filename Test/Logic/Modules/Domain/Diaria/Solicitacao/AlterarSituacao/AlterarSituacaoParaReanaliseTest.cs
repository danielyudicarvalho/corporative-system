namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Possua_Situação_Válida_Para_Permitir_A_Atualização_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO;

            solicitacao.AlterarSituacao(AlterarSituacaoReanaliseTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_E_A_Nova_Situação_Seja_Reanálise_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var solicitacaoTela = AlterarSituacaoReanaliseTela();
            solicitacaoTela.JustificativaRejeicaoCorrecao = null;

            solicitacao.AlterarSituacao(solicitacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Em_Que_O_Motivo_Não_Tenha_Sido_Informado_E_A_Nova_Situação_Seja_Reanálise_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var solicitacaoTela = AlterarSituacaoReanaliseTela();
            solicitacaoTela.Motivo = null;

            solicitacao.AlterarSituacao(solicitacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Em_Que_O_Motivo_Não_Esteja_Ativo_E_A_Nova_Situação_Seja_Reanálise_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var solicitacaoTela = AlterarSituacaoReanaliseTela();
            solicitacaoTela.Motivo.SituacaoValorID = ESituacaoDiariaMotivo.CANCELADO;

            solicitacao.AlterarSituacao(solicitacaoTela, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Em_Que_A_Nova_Situação_Seja_Reanálise_E_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Valida_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA;

            solicitacao.AlterarSituacao(AlterarSituacaoReanaliseTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Realizada_A_Justificativa_Da_Solicitação_De_Diária_Deve_Estar_Preenchida_E_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var solicitacaoTela = AlterarSituacaoReanaliseTela();

            solicitacao.AlterarSituacao(solicitacaoTela, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(solicitacao.JustificativaRejeicaoCorrecao));
            Assert.AreEqual(solicitacaoTela.JustificativaRejeicaoCorrecao, solicitacao.JustificativaRejeicaoCorrecao);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Realizada_O_Motivo_Da_Solicitação_De_Diária_Deve_Estar_Preenchido_E_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var solicitacaoTela = AlterarSituacaoReanaliseTela();

            solicitacao.AlterarSituacao(solicitacaoTela, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaMotivoID.HasValue);
            Assert.AreEqual(solicitacaoTela.DiariaMotivoID, solicitacao.DiariaMotivoID);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Reanálise()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();

            solicitacao.AlterarSituacao(AlterarSituacaoReanaliseTela(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.REANÁLISE, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var solicitacaoTela = AlterarSituacaoReanaliseTela();

            solicitacao.AlterarSituacao(solicitacaoTela, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação
                && h.SituacaoValorID == ESituacaoDiariaSolicitacao.REANÁLISE
                && h.DiariaMotivoID == solicitacaoTela.DiariaMotivoID
                && h.JustificativaRejeicaoCorrecao == solicitacaoTela.JustificativaRejeicaoCorrecao));
        }

        private DiariaSolicitacao AlterarSituacaoReanaliseTela()
        {
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComJustificativaRejeicaoCorrecao("Justificativa")
                .ComMotivo(motivo)
                .ComSituacao(ESituacaoDiariaSolicitacao.REANÁLISE)
                .Criar();
        }
    }
}