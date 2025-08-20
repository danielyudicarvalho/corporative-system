namespace Test.Logic.Modules.Domain.Diaria.Cotacao
{
    using Builders.Diaria.Cotacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaCotacaoTest
    {
        [Test]
        public void Dado_Escolher_Passagem_Em_Que_A_Solicitação_De_Diária_Não_Possua_Cotação_Válida_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            solicitacao.DiariaCotacaoValida = null;
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComOpcao("Opção")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Escolher_Passagem_Em_Que_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Não_Seja_Aguardando_Escolher_Passagem_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            solicitacao.DiariaCotacaoValida.SituacaoValorID = ESituacaoDiariaCotacao.PASSAGEM_EMITIDA;
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComOpcao("Opção")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Escolher_Passagem_Em_Que_A_Opção_E_A_Justificativa_Não_Tenham_Sido_Informadas_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Escolher_Passagem_Realizada_Em_Que_Tenha_Sido_Escolher_Retornar_Para_Cotação_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Cotação_Anterior()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var cotacaoValida = solicitacao.DiariaCotacaoValida;
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComJustificativa("Justificativa")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(cotacaoValida, solicitacao.DiariaCotacaoValida.CotacaoAnterior);
        }

        [Test]
        public void Dado_Escolher_Passagem_Realizada_Em_Que_Tenha_Sido_Escolher_Retornar_Para_Cotação_O_Campo_Justificativa_Da_Cotação_Anterior_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComJustificativa("Justificativa")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(escolha.Justificativa, solicitacao.DiariaCotacaoValida.CotacaoAnterior.Justificativa);
        }

        [Test]
        public void Dado_Escolher_Passagem_Realizada_Em_Que_Tenha_Sido_Escolher_Retornar_Para_Cotação_A_Situação_Da_Cotação_Anterior_Da_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Rejeitada()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComJustificativa("Justificativa")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.REJEITADA, solicitacao.DiariaCotacaoValida.CotacaoAnterior.SituacaoValorID);
        }

        [Test]
        public void Dado_Escolher_Passagem_Realizada_Em_Que_Tenha_Sido_Escolher_Retornar_Para_Cotação_A_Cotação_Anterior_Da_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComJustificativa("Justificativa")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.CotacaoAnterior.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaCotacao.Escolha_de_Passagem && h.SituacaoValorID == ESituacaoDiariaCotacao.REJEITADA && h.Justificativa == escolha.Justificativa));
        }

        [Test]
        public void Dado_Escolher_Passagem_Realizada_Em_Que_Tenha_Sido_Escolher_Retornar_Para_Cotação_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Cotação()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComJustificativa("Justificativa")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Escolher_Passagem_Realizada_Em_Que_Tenha_Sido_Escolher_Retornar_Para_Cotação_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComJustificativa("Justificativa")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaCotacao.Solicitação_de_Cotação && h.SituacaoValorID == ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO && h.Justificativa == null));
        }

        [Test]
        public void Dado_Escolher_Passagem_Realizada_Em_Que_Tenha_A_Opção_Tenha_Sido_Realizada_O_Campo_Opção_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComOpcao("Opção")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(escolha.Opcao, solicitacao.DiariaCotacaoValida.Opcao);
        }

        [Test]
        public void Dado_Escolher_Passagem_Realizada_Em_Que_Tenha_A_Opção_Tenha_Sido_Realizada_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Análise_Da_Passagem()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComOpcao("Opção")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.AGUARDANDO_ANÁLISE_DA_PASSAGEM, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Escolher_Passagem_Realizada_Em_Que_Tenha_A_Opção_Tenha_Sido_Realizada_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaEscolherPassagem();
            var escolha = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComOpcao("Opção")
                .Criar();

            solicitacao.EscolherPassagem(escolha, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaCotacao.Escolha_de_Passagem && h.SituacaoValorID == solicitacao.DiariaCotacaoValida.SituacaoValorID && h.Justificativa == null));
        }

        private DiariaSolicitacao SolicitacaoValidaParaEscolherPassagem()
        {
            var cotacao = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_SELECIONAR_PASSAGEM)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComCotacaoValida(cotacao)
                .Criar();
        }
    }
}