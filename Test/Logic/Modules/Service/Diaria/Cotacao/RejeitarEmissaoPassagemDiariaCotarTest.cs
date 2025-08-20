namespace Test.Logic.Modules.Service.Diaria.Cotacao
{
    using Builders.Diaria;
    using Builders.Diaria.Cotacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Cotacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class DiariaCotarPassagemTest
    {
        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Em_Que_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));
            _autorizadorRepository.Setup(_ => _.ObterUltimoAtivo()).Returns(Autorizador());

            var solicitacao = _service.RejeitarEmissaoPassagem(Guid.NewGuid(), null, _usuarioLogadoValidoParaAutorizar);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Realizada_A_Situação_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Ser_Não_Autorizada()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _autorizadorRepository.Setup(_ => _.ObterUltimoAtivo()).Returns(Autorizador());

            solicitacao = _service.RejeitarEmissaoPassagem(solicitacao.Id, CotacaoRejeitada(), _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaCotacao.NÃO_AUTORIZADA, solicitacao.DiariaCotacaoValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Realizada_A_Justificativa_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            var rejeicaoTela = CotacaoRejeitada();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _autorizadorRepository.Setup(_ => _.ObterUltimoAtivo()).Returns(Autorizador());

            solicitacao = _service.RejeitarEmissaoPassagem(solicitacao.Id, rejeicaoTela, _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(solicitacao.DiariaCotacaoValida.Justificativa));
            Assert.AreEqual(rejeicaoTela.Justificativa, solicitacao.DiariaCotacaoValida.Justificativa);
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Realizada_O_Motivo_Da_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Informado_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            var rejeicaoTela = CotacaoRejeitada();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _autorizadorRepository.Setup(_ => _.ObterUltimoAtivo()).Returns(Autorizador());

            solicitacao = _service.RejeitarEmissaoPassagem(solicitacao.Id, rejeicaoTela, _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.DiariaMotivoID.HasValue);
            Assert.AreEqual(solicitacao.DiariaCotacaoValida.DiariaMotivoID, solicitacao.DiariaCotacaoValida.DiariaMotivoID);
        }

        [Test]
        public void Dado_Rejeitar_Emissão_Passagem_Realizada_A_Cotação_Valida_Da_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoCotacaoValidaParaAutorizarOuRejeitarEmissaoPassagem();
            var rejeicaoTela = CotacaoRejeitada();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _autorizadorRepository.Setup(_ => _.ObterUltimoAtivo()).Returns(Autorizador());

            solicitacao = _service.RejeitarEmissaoPassagem(solicitacao.Id, rejeicaoTela, _usuarioLogadoValidoParaAutorizar);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaCotacaoValida.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaCotacao.Autorização_emissão_de_passagem
                && h.SituacaoValorID == ESituacaoDiariaCotacao.NÃO_AUTORIZADA
                && h.Justificativa == rejeicaoTela.Justificativa
                && h.DiariaMotivoID == rejeicaoTela.DiariaMotivoID));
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
        private DiariaCotacao CotacaoRejeitada()
        {
            return DiariaCotacaoBuilder
                .CriarUmaNovaDiariaCotacao()
                .ComDiariaMotivoID(10)
                .ComJustificativa("Justificativa")
                .Criar();
        }
        private DiariaMotivo MotivoRejeicao()
        {
            return DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
        }
    }
}