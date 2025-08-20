namespace Test.Logic.Modules.Domain
{
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;

    public abstract class BaseDomainTest
    {
        protected readonly UsuarioLogado _usuarioLogado = new UsuarioLogado
        {
            CPF = "31061756211",
            Email = "teste@teste.com.br",
            Nome = "Teste",
            GrupoAcessoID = (int)EGrupoAcesso.CREA,
            PerfilID = (int)EPerfil.ADMINISTRADOR,
            GrupoPerfilID = EGrupoPerfil.DTI,
            UsuarioID = 100,
            PessoaID = 200
        };
    }
}