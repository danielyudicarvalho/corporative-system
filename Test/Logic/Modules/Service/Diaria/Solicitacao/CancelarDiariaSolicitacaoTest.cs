namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        const string _justificativaCancelamento = "Justificativa";

        [Test]
        public void Dado_Cancelar_Solicitação_De_Diária_Em_Que_A_Solicitação_De_Diária_Não_Existam_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.Cancelar(Guid.Empty, _justificativaCancelamento, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Diária_Em_Que_A_Solicitação_De_Diária_Esteja_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaCancelar();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.CANCELADA;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Cancelar(solicitacao.Id, _justificativaCancelamento, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Diária_Em_Que_A_Solicitação_De_Diária_Esteja_Finalizada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaCancelar();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.FINALIZADA;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Cancelar(solicitacao.Id, _justificativaCancelamento, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Diária_Em_Que_O_Processo_Adm_Da_Solicitação_De_Diária_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaCancelar();
            solicitacao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Cancelar(solicitacao.Id, _justificativaCancelamento, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Diária_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaCancelar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Cancelar(solicitacao.Id, string.Empty, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Diária_Realizada_A_Justificativa_Da_Solicitação_De_Diária_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaCancelar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Cancelar(solicitacao.Id, _justificativaCancelamento, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(_justificativaCancelamento, solicitacao.JustificativaRejeicaoCorrecao);
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Diária_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Cancelada()
        {
            var solicitacao = SolicitacaoValidaParaCancelar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Cancelar(solicitacao.Id, _justificativaCancelamento, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.CANCELADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaCancelar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Cancelar(solicitacao.Id, _justificativaCancelamento, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação
                && h.SituacaoValorID == ESituacaoDiariaSolicitacao.CANCELADA
                && h.JustificativaRejeicaoCorrecao == _justificativaCancelamento));
        }

        [Test]
        public void Dado_Cancelar_Solicitação_De_Diária_Realizada_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Ser_Válidos()
        {
            var solicitacao = SolicitacaoValidaParaCancelar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Cancelar(solicitacao.Id, _justificativaCancelamento, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, solicitacao.DataAtualizacao?.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
        }

        private DiariaSolicitacao SolicitacaoValidaParaCancelar()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES)
                .Criar();
        }
    }
}