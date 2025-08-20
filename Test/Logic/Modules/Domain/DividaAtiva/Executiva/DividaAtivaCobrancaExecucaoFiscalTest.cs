namespace Test.Logic.Modules.Domain.DividaAtiva.Executiva
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using NUnit.Framework;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DividaAtivaCobrancaExecucaoFiscalTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };
        }
    }
}