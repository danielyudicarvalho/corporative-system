namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class ProfissionalSistemaServiceTest
    {
        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Em_Que_O_Profissional_Do_Sistema_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var profissionalSistema = _service.AtualizarVistoTransmitidoAoConfea(1, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Realizado_A_Data_De_Transmissão_Deve_Estar_Preenchida_E_Deve_Ser_Valida()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.AtualizarVistoTransmitidoAoConfea(profissionalSistema.PessoaID, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(profissionalSistema.DataTransmissao.HasValue);
            Assert.AreEqual(Today, profissionalSistema.DataTransmissao.Value.Date);
        }

        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Realizado_O_Status_De_Transmissão_Deve_Estar_Preenchido_E_Deve_Ser_OK()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.AtualizarVistoTransmitidoAoConfea(profissionalSistema.PessoaID, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.AreEqual(ProfissionalSistema.StatusTransmissaoSucesso, profissionalSistema.StatusTransmissao);
        }

        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.AtualizarVistoTransmitidoAoConfea(profissionalSistema.PessoaID, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(profissionalSistema.DataAtualizacaoProfissional.HasValue);
            Assert.True(profissionalSistema.UsuarioAtualizacaoProfissionalID.HasValue);
            Assert.AreEqual(Today, profissionalSistema.DataAtualizacaoProfissional.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, profissionalSistema.UsuarioAtualizacaoProfissionalID);
        }

        private ProfissionalSistema ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea()
        {
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComRegistroNacionalProfissional("123456789")
                .ComUfRegistro(EUF.PR)
                .Criar();
        }
    }
}