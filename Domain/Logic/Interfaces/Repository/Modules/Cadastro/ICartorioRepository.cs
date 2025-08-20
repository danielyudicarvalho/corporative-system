namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using System.Linq;
    using Domain.Logic.Entities.Cadastro;
    using Architecture;

    public interface ICartorioRepository :IBaseRepositorio<Cartorio>
    {
        IQueryable<Cartorio> ObterAtivos();
        bool ExisteAtivoComNome(string nome);
    }
}
