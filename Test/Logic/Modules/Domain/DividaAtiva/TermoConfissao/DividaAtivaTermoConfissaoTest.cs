namespace Test.Logic.Modules.Domain.DividaAtiva.TermoConfissao
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;

    public partial class DividaAtivaTermoConfissaoTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DividaAtivaTermoConfissaoTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
        }
    }
}