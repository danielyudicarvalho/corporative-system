namespace Test.Logic.Modules.Service.Diaria.Reembolso
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using Builders.Diaria.Reembolso;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaReembolsoServiceTest
    {
        [Test]
        public void Dado_Indeferir_Reembolso_Em_Que_O_Usuário_Logado_Não_Possua_Cargo_Autorizador_Deve_Retornar_Quebra_De_Regra()
        {
            var autorizador = DiariaAutorizador();
            autorizador.AdicionarQuebraDeRegra("Não possui cargo para autorizar!");
            var reembolso = ReembolsoValidoParaAutorizar();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(autorizador);
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoIndeferimento());

            reembolso = _service.Indeferir(ReembolsoIndeferido(), _usuarioLogado);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Em_Que_O_Reembolso_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoIndeferimento());

            var reembolso = _service.Indeferir(ReembolsoIndeferido(), _usuarioLogado);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_A_Situação_De_Autorização_Do_Reembolso_Deve_Estar_Preenchida_E_Deve_Ser_Indeferido()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoIndeferimento());

            reembolso = _service.Indeferir(ReembolsoIndeferido(), _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.SituacaoAutorizacaoValorID.HasValue);
            Assert.AreEqual(ESituacaoDiariaReembolsoAutorizacao.INDEFERIDO, reembolso.SituacaoAutorizacaoValorID);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_A_Justificativa_Do_Indeferimento_Do_Reembolso_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var indeferimento = ReembolsoIndeferido();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoIndeferimento());

            reembolso = _service.Indeferir(indeferimento, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(reembolso.JustificativaIndeferimento));
            Assert.AreEqual(indeferimento.JustificativaIndeferimento, reembolso.JustificativaIndeferimento);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_O_Motivo_Do_Indeferimento_Do_Reembolso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var indeferimento = ReembolsoIndeferido();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoIndeferimento());

            reembolso = _service.Indeferir(indeferimento, _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DiariaMotivoIndeferimentoID.HasValue);
            Assert.AreEqual(indeferimento.DiariaMotivoIndeferimentoID, reembolso.DiariaMotivoIndeferimentoID);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_A_Data_De_Autorização_Do_Reembolso_Deve_Estar_Preenchida_E_Deve_Ser_Valida()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoIndeferimento());

            reembolso = _service.Indeferir(ReembolsoIndeferido(), _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DataAutorizacao.HasValue);
            Assert.AreEqual(Today, reembolso.DataAutorizacao.Value.Date);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_O_Usuário_Autorizador_Do_Reembolso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoIndeferimento());

            reembolso = _service.Indeferir(ReembolsoIndeferido(), _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.UsuarioAutorizadorID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioAutorizadorID);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_O_Autorizador_Do_Reembolso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Autorizador_Informado()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var autorizador = DiariaAutorizador();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(autorizador);
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoIndeferimento());

            reembolso = _service.Indeferir(ReembolsoIndeferido(), _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DiariaAutorizadorID.HasValue);
            Assert.AreEqual(autorizador.DiariaAutorizadorID, reembolso.DiariaAutorizadorID);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_O_Reembolso_Deve_Possuir_Histórico_Valido()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoIndeferimento());

            reembolso = _service.Indeferir(ReembolsoIndeferido(), _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.Historicos.Any(h => h.SituacaoValorID == ESituacaoDiariaReembolso.INDEFERIDO));
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizador());
            _reembolsoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(reembolso);

            reembolso = _service.Indeferir(ReembolsoIndeferido(), _usuarioLogado);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.UsuarioAtualizacaoID.HasValue);
            Assert.True(reembolso.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, reembolso.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioAtualizacaoID);
        }

        private DiariaReembolso ReembolsoIndeferido()
        {
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComJustificativaIndeferimento("Justificativa")
                .ComDiariaMotivoIndeferimentoID(10)
                .Criar();
        }
        private DiariaMotivo MotivoIndeferimento()
        {
            return DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComTipoMotivo(ETipoDiariaMotivo.Indeferir_solicitação_de_reembolso)
                .Criar();
        }
        private DiariaReembolso ReembolsoValidoParaIndeferir()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .Criar();
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComProtocolo(protocolo)
                .ComSituacao(ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO)
                .Criar();
        }
    }
}