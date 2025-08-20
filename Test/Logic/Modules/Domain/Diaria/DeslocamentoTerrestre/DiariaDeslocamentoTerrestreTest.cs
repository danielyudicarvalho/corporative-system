namespace Test.Logic.Modules.Domain.Diaria.DeslocamentoTerrestre
{
    using Builders.Diaria;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaDeslocamentoTerrestreTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DiariaDeslocamentoTerrestreTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_Município_De_Origem_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            deslocamentoTerrestre.MunicipioOrigemID = 0;

            deslocamentoTerrestre.EstadoValido();

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_Município_De_Destino_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            deslocamentoTerrestre.MunicipioDestinoID = 0;

            deslocamentoTerrestre.EstadoValido();

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_O_Município_De_Destino_Seja_O_Mesmo_Do_De_Origem_Deve_Retornar_Quebra_De_Regra()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            deslocamentoTerrestre.MunicipioDestinoID = deslocamentoTerrestre.MunicipioOrigemID;

            deslocamentoTerrestre.EstadoValido();

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_A_Quilometragem_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();
            deslocamentoTerrestre.Quilometro = 0;

            deslocamentoTerrestre.EstadoValido();

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Válido_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var deslocamentoTerrestre = DeslocamentoTerrestreValido();

            deslocamentoTerrestre.EstadoValido();

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        private DiariaDeslocamentoTerrestre DeslocamentoTerrestreValido()
        {
            return DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComMunicipioDestinoID(2)
                .ComMunicipioOrigemID(1)
                .ComQuilometro(100)
                .ComSituacao(ESituacaoDiariaDeslocamentoTerrestre.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
    }
}