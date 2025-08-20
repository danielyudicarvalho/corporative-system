namespace Test.Logic.Modules.Service.Diaria.Cotacao
{
    using Builders.Diaria;
    using Builders.Diaria.Cotacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class DiariaCotarPassagemTest
    {
        [Test]
        public void Dado_Autorizar_Emissão_Passagem_Em_Que_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));
            _autorizadorRepository.Setup(_ => _.ObterUltimoAtivo()).Returns(Autorizador());

            var solicitacao = _service.AutorizarEmissaoPassagem(Guid.NewGuid(), _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Autorizar_Emissão_Passagem_Realizada_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Autorizada()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarEmissaoPassagem();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _autorizadorRepository.Setup(_ => _.ObterUltimoAtivo()).Returns(Autorizador());

            solicitacao = _service.AutorizarEmissaoPassagem(solicitacao.Id, _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.AUTORIZADA, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Autorizar_Emissão_Passagem_Realizada_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarEmissaoPassagem();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _autorizadorRepository.Setup(_ => _.ObterUltimoAtivo()).Returns(Autorizador());

            solicitacao = _service.AutorizarEmissaoPassagem(solicitacao.Id, _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaCotacao.Autorização_emissão_de_passagem && h.SituacaoValorID == ESituacaoDiariaCotacao.AUTORIZADA));
        }

        private DiariaSolicitacao SolicitacaoCotacaoValidaParaAutorizarEmissaoPassagem()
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