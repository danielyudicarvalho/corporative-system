namespace Test.Logic.Modules.Domain.Diaria.Autorizador
{
    using Builders.Administracao;
    using Builders.Diaria;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaAutorizadorTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DiariaAutorizadorTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_CargoID_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var autorizador = AutorizadorValida();
            autorizador.CargoID = 0;

            autorizador.EstadoValido();

            Assert.False(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_Cargo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var autorizador = AutorizadorValida();
            autorizador.Cargo = null;

            autorizador.EstadoValido();

            Assert.False(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_Cargo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var autorizador = AutorizadorValida();
            autorizador.Cargo.SituacaoValorID = ESituacaoCargo.CANCELADO;

            autorizador.EstadoValido();

            Assert.False(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var autorizador = AutorizadorValida();

            autorizador.EstadoValido();

            Assert.True(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }

        private DiariaAutorizador AutorizadorValida()
        {
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.PRESIDENTE)
                .ComNome(ECargo.PRESIDENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            return DiariaAutorizadorBuilder
                .CriarUmaNovaDiariaAutorizador()
                .ComCargo(cargo)
                .ComSituacao(ESituacaoDiariaAutorizador.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
    }
}