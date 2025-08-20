namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Diaria.AlcadaAprovacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Ao_Informar_O_Passo_5_E_Não_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var solicitacao = _service.InformarAlcadaDeAprovacao(SolicitacaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Passo_5_E_A_Solicitacao_Não_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {
            var solicitacaoDB = ObterDiariaBD();
            solicitacaoDB.SituacaoValorID = ESituacaoDiariaSolicitacao.CANCELADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoDB);

            var solicitacao = _service.InformarAlcadaDeAprovacao(SolicitacaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Passo_5_E_A_Alcada_Não_For_Possível_Obter_Alcada_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());
            _alcadaAprovacaoRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var solicitacao = _service.InformarAlcadaDeAprovacao(SolicitacaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Passo_5_E_O_Estado_Valido_Estiver_Invalido_Retornar_Quebra_De_Regra()
        {
            var alcadaAprovacao = AlcadaAprovacao();
            alcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            _alcadaAprovacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(alcadaAprovacao);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());

            var solicitacao = _service.InformarAlcadaDeAprovacao(SolicitacaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Passo_5_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            _alcadaAprovacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AlcadaAprovacao());
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());

            var solicitacao = _service.InformarAlcadaDeAprovacao(SolicitacaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_O_Passo_5_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {
            _alcadaAprovacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AlcadaAprovacao());
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());

            var solicitacao = _service.InformarAlcadaDeAprovacao(SolicitacaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Informar_O_Passo_5_O_Campo_Último_Passo_Deve_Ser_Passo_5()
        {
            _alcadaAprovacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AlcadaAprovacao());
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());

            var solicitacao = _service.InformarAlcadaDeAprovacao(SolicitacaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação, solicitacao.UltimaAcaoValorID);
        }

        [Test]
        public void Ao_Informar_O_Passo_5_Sessão_plenária_O_Campo_DiariaAlcadaAprovacaoID_Deve_Estar_Preenchido()
        {
            _alcadaAprovacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AlcadaAprovacao());
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());

            var solicitacao = _service.InformarAlcadaDeAprovacao(SolicitacaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaAlcadaAprovacaoID.HasValue);
        }

        [Test]
        public void Ao_Informar_O_Passo_5_Deve_Possuir_Último_Histórico_Do_Passo_5()
        {
            var alcadaAprovacao = AlcadaAprovacao();
            _alcadaAprovacaoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(alcadaAprovacao);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaBD());

            var solicitacao = _service.InformarAlcadaDeAprovacao(SolicitacaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação
                && h.AlcadaAprovacao == alcadaAprovacao
                && h.DiariaAlcadaAprovacaoID == alcadaAprovacao.DiariaAlcadaAprovacaoID));
        }

        private DiariaSolicitacao SolicitacaoTela()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDiariaAlcadaAprovacaoID(AlcadaAprovacao().DiariaAlcadaAprovacaoID)
                .Criar();
        }
        private DiariaAlcadaAprovacao AlcadaAprovacao()
        {
            return DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComDiariaAlcadaAprovacaoID(9)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacao.ATIVA)
                .ComTipoParticipacao(ETipoParticipacao.Sessão_plenária)
                .ComAreaID(5)
                .ComDiariaAlcadaAprovacaoID(9)
                .Criar();
        }
    }
}