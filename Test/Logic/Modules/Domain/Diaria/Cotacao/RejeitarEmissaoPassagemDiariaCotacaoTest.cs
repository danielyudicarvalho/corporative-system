namespace Test.Logic.Modules.Domain.Diaria.Cotacao
{
    using Builders.Diaria;
    using Builders.Diaria.Cotacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Cotacao;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaCotacaoTest
    {
        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Em_Que_A_Solicitação_De_Diária_Não_Possua_Cotação_Válida_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            solicitacao.DiariaCotacaoValida = null;

            solicitacao.RejeitarEmissaoPassagem(null, Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Em_Que_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Não_Seja_Aguardando_Autorização_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            solicitacao.DiariaCotacaoValida.SituacaoValorID = ESituacaoDiariaCotacao.NÃO_AUTORIZADA;

            solicitacao.RejeitarEmissaoPassagem(null, Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Em_Que_O_Autorizador_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();

            solicitacao.RejeitarEmissaoPassagem(null, null, _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Em_Que_A_O_Usuário_Logado_Não_Possua_Cargo_Autorizador_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();

            solicitacao.RejeitarEmissaoPassagem(null, Autorizador(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Em_Que_O_Motivo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            var rejeicaoTela = CotacaoRejeitada();
            rejeicaoTela.Motivo = null;

            solicitacao.RejeitarEmissaoPassagem(rejeicaoTela, Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Em_Que_O_Motivo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            var rejeicaoTela = CotacaoRejeitada();
            rejeicaoTela.Motivo.SituacaoValorID = ESituacaoDiariaMotivo.CANCELADO;

            solicitacao.RejeitarEmissaoPassagem(rejeicaoTela, Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            var rejeicaoTela = CotacaoRejeitada();
            rejeicaoTela.Justificativa = null;

            solicitacao.RejeitarEmissaoPassagem(rejeicaoTela, Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Realizada_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Não_Autorizada()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();

            solicitacao.RejeitarEmissaoPassagem(CotacaoRejeitada(), Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.NÃO_AUTORIZADA, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Realizada_A_Justificativa_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            var rejeicaoTela = CotacaoRejeitada();

            solicitacao.RejeitarEmissaoPassagem(rejeicaoTela, Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(solicitacao.DiariaCotacaoValida.Justificativa));
            Assert.AreEqual(rejeicaoTela.Justificativa, solicitacao.DiariaCotacaoValida.Justificativa);
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Realizada_O_Motivo_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Informado_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            var rejeicaoTela = CotacaoRejeitada();

            solicitacao.RejeitarEmissaoPassagem(rejeicaoTela, Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.DiariaMotivoID.HasValue);
            Assert.AreEqual(solicitacao.DiariaCotacaoValida.DiariaMotivoID, solicitacao.DiariaCotacaoValida.DiariaMotivoID);
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Realizada_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            var rejeicaoTela = CotacaoRejeitada();

            solicitacao.RejeitarEmissaoPassagem(rejeicaoTela, Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaCotacao.Autorização_emissão_de_passagem
                && h.SituacaoValorID == ESituacaoDiariaCotacao.NÃO_AUTORIZADA
                && h.Justificativa == rejeicaoTela.Justificativa
                && h.DiariaMotivoID == rejeicaoTela.DiariaMotivoID));
        }

        private DiariaCotacao CotacaoRejeitada()
        {
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
            return DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComMotivo(motivo)
                .ComJustificativa("Justificativa")
                .Criar();
        }
    }
}