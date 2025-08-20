namespace Application.Interfaces.Modules.Processo.AutoInfracao
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System.Collections.Generic;
    using ViewModel.Processo.AutoInfracao;

    public interface IProcessoAIInstanciaJulgadoraApplication : IBaseApplication<ProcessoAIInstanciaJulgadora>
    {
        List<ProcessoAIInstanciaJulgadoraViewModel> ObterTodasAtivas();
        List<ProcessoAIInstanciaJulgadoraViewModel> ObterTodasAtivasExcetoCONFEA();
        List<ProcessoAIInstanciaJulgadoraViewModel> ObterTodasAtivasPorTipoInstanciaJulgadora(ETipoInstanciaJulgadora tipoInstanciaJulgadora);
        List<ProcessoAIInstanciaJulgadoraViewModel> ObterTodasAtivasPorNivel(ENivelInstanciaProcesso nivelInstancia);
        List<Select2> ObterTodasAtivasPorNivelSelect2(ENivelInstanciaProcesso nivelInstancia);
        List<Select2> ObterTodasAtivasPorNivelQueUsuarioEstaLotadoNaAreaSelect2(ENivelInstanciaProcesso nivelInstancia, UsuarioLogado usuarioLogado);
        bool InstanciaJulgadoraEhPlenarioCONFEA(int processoAIInstanciaJulgadoraID);
    }
}