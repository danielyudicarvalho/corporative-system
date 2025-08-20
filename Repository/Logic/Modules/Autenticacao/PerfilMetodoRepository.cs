namespace Repository.Logic.Modules.Autenticacao
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Autenticacao;
    using IAutenticacao;

    public class PerfilMetodoRepository : RepositorioGenerico<PerfilMetodo, AutenticacaoContext>, IPerfilMetodoRepository
    {
    }
}