namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao.Notificacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Em_Que_A_Solicitação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());

            var solicitacao = _service.Rejeitar(SolicitacaoRejeicaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Aprovação_Válida()
        {
            var solicitacaoCorrecaoTela = SolicitacaoRejeicaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

            var solicitacao = _service.Rejeitar(solicitacaoCorrecaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Aprovacoes.Any(a => a.SituacaoDecisaoValorID == ESituacaoDiariaSolicitacaoAprovacao.REJEITADA
                && a.DataDecisao.Date == Today
                && a.UsuarioDecisaoID == _usuarioLogado.UsuarioID
                && a.DiariaMotivoRejeicaoID == solicitacaoCorrecaoTela.DiariaMotivoRejeicaoID
                && a.JustificativaRejeicaoCorrecao == solicitacaoCorrecaoTela.JustificativaRejeicaoCorrecao));
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

            var solicitacao = _service.Rejeitar(SolicitacaoRejeicaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Rejeitar_Solicitação_De_Diária_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Rejeitada()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DiariaSolicitacaoValidaParaRejeicaoOuSolicitarCorrecao());
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

            var solicitacao = _service.Rejeitar(SolicitacaoRejeicaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.REJEITADA, solicitacao.SituacaoValorID);
        }

        private DiariaSolicitacaoAprovacao SolicitacaoRejeicaoTela()
        {
            return DiariaSolicitacaoAprovacaoBuilder
                .CriarUmaNovaDiariaSolicitacaoAprovacao()
                .ComDiariaMotivoRejeicaoID(1)
                .ComJustificativaRejeicaoCorrecao("Justificativa rejeição")
                .Criar();
        }
        private DiariaMotivo MotivoRejeicao()
        {
            return DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(1)
                .ComDescricao("Motivo Rejeição")
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComTipoMotivo(ETipoDiariaMotivo.Rejeitar_solicitação_diária)
                .Criar();
        }
    }
}