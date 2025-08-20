namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Ao_Indeferir_A_Solicitacao_E_Não_Encontrar_Usuario_Logado_Não_Possuir_Cargo_Para_Autorizar_Retornar_Quebra_De_Regra()
        {
            var autorizador = DiariaAutorizadorBD();
            autorizador.AdicionarQuebraDeRegra("Não possui cargo para autorizar!");
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(autorizador);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var solicitacao = _service.Indeferir(DiariaSolicitacaoIndeferimento(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Indeferir_A_Solicitacao_E_Não_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());

            var solicitacao = _service.Indeferir(DiariaSolicitacaoIndeferimento(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Indeferir_A_Solicitacao_E_A_Situação_Não_For_Aguardando_Autorizacao_Ao_Bloqueada_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            solicitacaoBD.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());

            var solicitacao = _service.Indeferir(DiariaSolicitacaoIndeferimento(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Indeferir_A_Solicitacao_E_Não_Foi_Informado_Justificativa_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(DiariaAutorizacaoDB());
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            var solicitacaoTela = DiariaSolicitacaoIndeferimento();
            solicitacaoTela.JustificativaRejeicaoCorrecao = null;

            var solicitacao = _service.Indeferir(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Indeferir_A_Solicitacao_E_Não_Foi_Informado_Motivo_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(DiariaAutorizacaoDB());
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            var solicitacaoTela = DiariaSolicitacaoIndeferimento();
            solicitacaoTela.DiariaMotivoID = null;

            var solicitacao = _service.Indeferir(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Indeferir_A_Solicitacao_A_Mesma_Deve_Ficar_Com_A_Situação_Indeferida()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(DiariaAutorizacaoDB());
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            var solicitacaoTela = DiariaSolicitacaoIndeferimento();

            var solicitacao = _service.Indeferir(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.INDEFERIDO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Indeferir_A_Solicitacao_O_Motivo_E_A_Justificativa_Devem_Corresponder_Ao_Informados()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(DiariaAutorizacaoDB());
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            var solicitacaoTela = DiariaSolicitacaoIndeferimento();

            var solicitacao = _service.Indeferir(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoTela.JustificativaRejeicaoCorrecao, solicitacao.JustificativaRejeicaoCorrecao);
            Assert.AreEqual(solicitacaoTela.DiariaMotivoID, solicitacao.DiariaMotivoID);
            Assert.AreEqual(ESituacaoDiariaSolicitacao.INDEFERIDO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Indeferir_A_Solicitacao_O_Último_Histórico_Deve_Corresponder_Atualizar_Situação_E_A_Situação_Do_Mesmo_Deve_Ser_Indeferido()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(DiariaAutorizacaoDB());
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());

            var solicitacao = _service.Indeferir(DiariaSolicitacaoIndeferimento(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Atualizar_Situação, solicitacao.Historicos.Last().AcaoValorID);
            Assert.AreEqual(ESituacaoDiariaSolicitacao.INDEFERIDO, solicitacao.Historicos.Last().SituacaoValorID);
        }

        private DiariaSolicitacao DiariaSolicitacaoIndeferimento()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDiariaMotivoID(1)
                .ComJustificativaRejeicaoCorrecao("Refazer a solicitação")
                .Criar();
        }
    }
}