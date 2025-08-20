namespace Data.Logic.Modules.Fiscalizacao.Auto
{
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto;
    using Architecture;
    using Context;

    public class DefesaAutoInfracaoRepository : BaseRepositorio<DefesaAutoInfracao, ECreaContext>, IDefesaAutoInfracaoRepository
    {
        public DefesaAutoInfracao ObterPorID(int defesaAutoInfracaoID)
        {
            return Obter(x => x.DefesaAutoInfracaoID == defesaAutoInfracaoID);
        }
    }
}