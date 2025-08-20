namespace Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao
{
    using Architecture;
    using Entities.Processo.AutoInfracao.Confissao;

    public interface IProcessoAIConfissaoDividaParcelaRepository : IBaseRepositorio<ProcessoAIConfissaoDividaParcela>
    {
        bool ExisteParcelaAtivaComNossoNumero(string nossoNumero);
    }
}