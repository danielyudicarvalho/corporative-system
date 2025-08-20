namespace Test.Logic.Modules.Domain.Processo.AutoInfracao
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;

    public partial class ProcessoAutoInfracaoTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public ProcessoAutoInfracaoTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
        }
    }
}