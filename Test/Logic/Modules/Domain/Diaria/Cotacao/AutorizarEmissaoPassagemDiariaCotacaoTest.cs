namespace Test.Logic.Modules.Domain.Diaria.Cotacao
{
    using Builders.Diaria;
    using Builders.Diaria.Cotacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaCotacaoTest
    {
        [Test]
        public void Dado_Autorizar_Emissão_Passagem_Em_Que_A_Solicitação_De_Diária_Não_Possua_Cotação_Válida_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            solicitacao.DiariaCotacaoValida = null;

            solicitacao.AutorizarEmissaoPassagem(Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Autorizar_Emissão_Passagem_Em_Que_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Não_Seja_Aguardando_Autorização_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            solicitacao.DiariaCotacaoValida.SituacaoValorID = ESituacaoDiariaCotacao.AUTORIZADA;

            solicitacao.AutorizarEmissaoPassagem(Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Autorizar_Emissão_Passagem_Em_Que_O_Autorizador_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();

            solicitacao.AutorizarEmissaoPassagem(null, _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Autorizar_Emissão_Passagem_Em_Que_A_O_Usuário_Logado_Não_Possua_Cargo_Autorizador_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            solicitacao.DiariaCotacaoValida = null;

            solicitacao.AutorizarEmissaoPassagem(Autorizador(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Autorizar_Emissão_Passagem_Realizada_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Autorizada()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();

            solicitacao.AutorizarEmissaoPassagem(Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.AUTORIZADA, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Autorizar_Emissão_Passagem_Realizada_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();

            solicitacao.AutorizarEmissaoPassagem(Autorizador(), _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaCotacao.Autorização_emissão_de_passagem && h.SituacaoValorID == ESituacaoDiariaCotacao.AUTORIZADA));
        }

        private DiariaSolicitacao SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem()
        {
            var cotacao = DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComCotacaoValida(cotacao)
                .Criar();

            cotacao.Solicitacao = solicitacao;
            return solicitacao;
        }
        private DiariaAutorizador Autorizador()
        {
            return DiariaAutorizadorBuilder
                .CriarUmaNovaDiariaAutorizador()
                .ComCargo(_usuarioLogadoValidoParaAutorizar.PessoaAreas.Last().Cargo)
                .Criar();
        }
    }
}