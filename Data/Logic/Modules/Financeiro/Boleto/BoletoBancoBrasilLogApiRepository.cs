namespace Data.Logic.Modules.Financeiro.Boleto
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;

    public class BoletoBancoBrasilLogApiRepository : BaseRepositorio<BoletoBancoBrasilLogApi, ECreaContext>, IBoletoBancoBrasilLogApiRepository
    {
    }
}