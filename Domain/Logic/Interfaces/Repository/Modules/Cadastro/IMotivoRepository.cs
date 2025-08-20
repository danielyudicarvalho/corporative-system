namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro;
    using System.Linq;

    public interface IMotivoRepository : IBaseRepositorio<Motivo>
    {
        IQueryable<Motivo> ObterAtivosPorTipo(ETipoMotivo tipo);
        IQueryable<Motivo> ObterPorTipoEValorID(ETipoMotivo tipo, int valorID);
    }
}