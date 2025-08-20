namespace Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao
{
    using Architecture;
    using ConstantTypes.Processo;
    using Entities.Processo.AutoInfracao;
    using System.Linq;


    public interface IProcessoAIInstanciaJulgadoraRepository : IBaseRepositorio<ProcessoAIInstanciaJulgadora>
    {
        IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivas();
        IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivasExcetoCONFEA();
        IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivasPorTipoInstanciaJulgadora(ETipoInstanciaJulgadora tipoProcessoInstancia);
        IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivasPorNivel(ENivelInstanciaProcesso nivelInstancia);
        IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivasPorNivelQueUsuarioEstaLotadoNaArea(ENivelInstanciaProcesso nivelInstancia, int pessoaID);
    }
}