namespace Test.Logic.Modules.Service.Reuniao.Pauta.Configurador
{
    using Builders.Reuniao.Pauta;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoConfiguradorPautaServiceTest
    {
        private const int _reuniaoConfiguradorPautaCancelarID = 10;

        [Test]
        public void Dado_Cancelar_Configurador_De_Pauta_Em_Que_Em_Que_O_Configurador_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var configuradorPauta = _service.Cancelar(_reuniaoConfiguradorPautaCancelarID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Configurador_De_Pauta_Que_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var configuradorPauta = ConfiguradorValidoParaCancelar();
            configuradorPauta.SituacaoValorID = ESituacaoReuniaoConfiguradorPauta.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(configuradorPauta);

            configuradorPauta = _service.Cancelar(_reuniaoConfiguradorPautaCancelarID, _usuarioLogado);

            Assert.False(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Configurador_De_Pauta_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaCancelar());

            var configuradorPauta = _service.Cancelar(_reuniaoConfiguradorPautaCancelarID, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Configurador_De_Pauta_Realizado_A_Situação_Do_Configurador_Deve_Ser_Cancelado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaCancelar());

            var configuradorPauta = _service.Cancelar(_reuniaoConfiguradorPautaCancelarID, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoConfiguradorPauta.CANCELADO, configuradorPauta.SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Configurador_De_Pauta_Realizado_Os_Configuradores_Filhos_Devem_Ser_Cancelados()
        {
            var configuradorPauta = ConfiguradorValidoParaCancelar();
            var configuradorPautaFilho = ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComReuniaoConfiguradorPautaID(20)
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO)
                .Criar();
            configuradorPauta.ItensFilhos.Add(configuradorPautaFilho);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(configuradorPauta);

            configuradorPauta = _service.Cancelar(_reuniaoConfiguradorPautaCancelarID, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.False(configuradorPauta.ItensFilhosAtivos.Any());
        }

        [Test]
        public void Dado_Cancelar_Configurador_De_Pauta_Realizado_O_Usuário_De_Atualização_Deve_Estar_Preenchido_E_Deve_Ser_O_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaCancelar());

            var configuradorPauta = _service.Cancelar(_reuniaoConfiguradorPautaCancelarID, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.True(configuradorPauta.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, configuradorPauta.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Cancelar_Configurador_De_Pauta_Realizado_A_Data_De_Atualização_Deve_Estar_Preenchida_E_Deve_Ser_O_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ConfiguradorValidoParaCancelar());

            var configuradorPauta = _service.Cancelar(_reuniaoConfiguradorPautaCancelarID, _usuarioLogado);

            Assert.True(configuradorPauta.EhValido, configuradorPauta.ObterMensagensPorExtenso());
            Assert.True(configuradorPauta.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, configuradorPauta.DataAtualizacao.Value.Date);
        }

        private ReuniaoConfiguradorPauta ConfiguradorValidoParaCancelar()
        {
            return ReuniaoConfiguradorPautaBuilder
                .CriarUmNovoConfiguradorDePauta()
                .ComReuniaoConfiguradorPautaID(_reuniaoConfiguradorPautaCancelarID)
                .ComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO)
                .Criar();
        }
    }
}