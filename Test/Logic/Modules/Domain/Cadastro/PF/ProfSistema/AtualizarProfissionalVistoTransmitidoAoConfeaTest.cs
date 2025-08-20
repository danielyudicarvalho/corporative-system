namespace Test.Logic.Modules.Domain.Cadastro.PF.ProfSistema
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class ProfissionalSistemaTest
    {
        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            profissionalSistema.AtualizarVistoTransmitidoAoConfea(_usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Em_Que_O_Profissional_Não_Possua_Rnp_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();
            profissionalSistema.RegistroNacionalProfissional = null;

            profissionalSistema.AtualizarVistoTransmitidoAoConfea(_usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Em_Que_O_Profissional_Não_Seja_Visto_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();
            profissionalSistema.UFRegistroID = EUF.MS;

            profissionalSistema.AtualizarVistoTransmitidoAoConfea(_usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Em_Que_A_Data_De_Transmissão_Já_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();
            profissionalSistema.DataTransmissao = Now;

            profissionalSistema.AtualizarVistoTransmitidoAoConfea(_usuarioLogado.UsuarioID);

            Assert.False(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Realizado_A_Data_De_Transmissão_Deve_Estar_Preenchida_E_Deve_Ser_Valida()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();

            profissionalSistema.AtualizarVistoTransmitidoAoConfea(_usuarioLogado.UsuarioID);

            Assert.True(profissionalSistema.EhValido, profissionalSistema.ObterMensagensPorExtenso());
            Assert.True(profissionalSistema.DataTransmissao.HasValue);
            Assert.AreEqual(Today, profissionalSistema.DataTransmissao.Value.Date);
        }

        [Test]
        public void Dado_Atualizar_Visto_Transmitido_Ao_Confea_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaAtualizarTransmissaoVistoConfea();

            profissionalSistema.AtualizarVistoTransmitidoAoConfea(_usuarioLogado.UsuarioID);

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