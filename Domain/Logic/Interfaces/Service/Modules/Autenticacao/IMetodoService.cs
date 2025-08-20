namespace Domain.Logic.Interfaces.Service.Modules.Autenticacao
{
    using Architecture;
    using Entities.Autenticacao;

    public interface IMetodoService : IBaseService<Metodo>
    {
        Metodo AtribuirAlias(Metodo metodoAtribuirAlias, UsuarioLogado usuarioLogado);
    }
}