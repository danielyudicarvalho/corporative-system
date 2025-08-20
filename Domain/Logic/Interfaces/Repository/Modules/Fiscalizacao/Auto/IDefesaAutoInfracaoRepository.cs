namespace Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto
{
    using Entities.Fiscalizacao.Auto;
    using Architecture;

    public interface IDefesaAutoInfracaoRepository : IBaseRepositorio<DefesaAutoInfracao>
    {
        DefesaAutoInfracao ObterPorID(int defesaAutoInfracaoID);
    }
}