namespace Domain.Logic.Interfaces.Repository.Modules.DividaAtiva
{
    using System.Linq;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Architecture;
    public interface IDividaAtivaCobrancaExecucaoFiscalRepository : IBaseRepositorio<DividaAtivaCobrancaExecucaoFiscal>
    {
        IQueryable<DividaAtivaCobrancaExecucaoFiscal> ObterDividasEmAbertoQueNaoEstaoParceladasPorPessoaID(int pessoaID);
    }
}
