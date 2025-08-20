namespace Test.Logic.Modules.Service.Fiscalizacao.Auto
{
    using Builders.Cadastro.Postagem;
    using Builders.Fiscalizacao.Auto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Fiscalizacao.Auto;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class AutoInfracaoServiceTest
    {
        [Test]
        public void Dado_Um_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar_O_Número_Do_AR()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var autoInfracao = _service.CancelarNumeroAR(1, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Auto_De_Infração_Em_Que_A_Situação_Não_Seja_Gerado_Defesa_Apresentada_Ou_Processo_Gerado_Não_Deve_Permitir_Cancelar_O_Número_Do_AR()
        {
            var autoInfracao = AutoInfracaoCancelarNumeroAR();
            autoInfracao.SituacaoValorID = ESituacaoAutoInfracao.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(autoInfracao);

            autoInfracao = _service.CancelarNumeroAR(autoInfracao.AutoInfracaoID, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Auto_De_Infração_Em_Que_A_Situação_Da_Postagem_Não_Seja_Informado_Identificação_AR_Não_Deve_Permitir_Cancelar_O_Número_Do_AR()
        {
            var autoInfracao = AutoInfracaoCancelarNumeroAR();
            autoInfracao.SituacaoPostagemValorID = ESituacaoPostagem.NÃO_POSTADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(autoInfracao);

            autoInfracao = _service.CancelarNumeroAR(autoInfracao.AutoInfracaoID, _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Cancelamento_De_AR_Realizado_O_Campo_SituaçãoPostagemValorID_Deve_Ser_Não_Postado()
        {
            var autoInfracao = AutoInfracaoCancelarNumeroAR();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(autoInfracao);

            autoInfracao = _service.CancelarNumeroAR(autoInfracao.AutoInfracaoID, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.NÃO_POSTADO, autoInfracao.SituacaoPostagemValorID);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_AR_Realizado_O_Campo_ControlePostagemAutoInfracaoID_Não_Deve_Possuir_Valor()
        {
            var autoInfracao = AutoInfracaoCancelarNumeroAR();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(autoInfracao);

            autoInfracao = _service.CancelarNumeroAR(autoInfracao.AutoInfracaoID, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.False(autoInfracao.ControlePostagemAutoInfracaoID.HasValue);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_AR_Realizado_O_Campo_DataAtualizacao_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var autoInfracao = AutoInfracaoCancelarNumeroAR();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(autoInfracao);

            autoInfracao = _service.CancelarNumeroAR(autoInfracao.AutoInfracaoID, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.True(autoInfracao.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, autoInfracao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Um_Cancelamento_De_AR_Realizado_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var autoInfracao = AutoInfracaoCancelarNumeroAR();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(autoInfracao);

            autoInfracao = _service.CancelarNumeroAR(autoInfracao.AutoInfracaoID, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.True(autoInfracao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, autoInfracao.UsuarioAtualizacaoID);
        }

        private AutoInfracao AutoInfracaoCancelarNumeroAR()
        {
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(10)
                .ComNumeroAR("AR205666545BR")
                .Criar();
            return AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComSituacaoValorID(ESituacaoAutoInfracao.GERADO)
                .ComSituacaoPostagemValorID(ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR)
                .AdicionarControlePostagem(controlePostagem)
                .ComUltimoControlePostagem(controlePostagem)
                .Criar();
        }
    }
}