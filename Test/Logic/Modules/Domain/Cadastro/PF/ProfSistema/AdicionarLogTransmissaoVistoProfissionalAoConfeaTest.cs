namespace Test.Logic.Modules.Domain.Cadastro.PF.ProfSistema
{
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ProfissionalSistemaTest
    {
        private const string _mensagemErro = "erro";

        [Test]
        public void Dado_Adicionar_Log_De_Transmissão_Do_Visto_Ao_Confea_Em_Que_A_Mensagem_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();

            profissionalSistema.AdicionarLogTransmissaoVistoAoConfea(null, _usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Log_De_Transmissão_Do_Visto_Ao_Confea_Realizado_O_Profissional_Deve_Possuir_Log_Valido()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();

            profissionalSistema.AdicionarLogTransmissaoVistoAoConfea(_mensagemErro, _usuarioLogado.UsuarioID);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(profissionalSistema.LogTransmissaoSituacoesConfea.Any(log => log.MensagemRetorno.Equals(_mensagemErro) && log.Data.Date == Today));
        }
    }
}