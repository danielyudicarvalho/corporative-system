namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema
{
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ProfissionalSistemaServiceTest
    {
        private const string _mensagemErro = "erro";

        [Test]
        public void Dado_Adicionar_Log_De_Transmissão_Do_Visto_Ao_Confea_Em_Que_O_Profissional_Do_Sistema_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var profissionalSistema = _service.AdicionarLogTransmissaoVistoAoConfea(1, _mensagemErro, _usuarioLogado);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Log_De_Transmissão_Do_Visto_Ao_Confea_Realizado_O_Status_De_Transmissão_Deve_Estar_Preenchido_E_Deve_Ser_ERRO()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.AdicionarLogTransmissaoVistoAoConfea(profissionalSistema.PessoaID, _mensagemErro, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.AreEqual(ProfissionalSistema.StatusTransmissaoErro, profissionalSistema.StatusTransmissao);
        }

        [Test]
        public void Dado_Adicionar_Log_De_Transmissão_Do_Visto_Ao_Confea_Realizado_O_Profissional_Deve_Possuir_Log_Valido()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            profissionalSistema = _service.AdicionarLogTransmissaoVistoAoConfea(profissionalSistema.PessoaID, _mensagemErro, _usuarioLogado);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(profissionalSistema.LogTransmissaoSituacoesConfea.Any(log => log.MensagemRetorno.Equals(_mensagemErro) && log.Data.Date == Today));
        }
    }
}