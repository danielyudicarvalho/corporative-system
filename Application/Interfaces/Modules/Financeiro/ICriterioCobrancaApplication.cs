namespace Application.Interfaces.Modules.Financeiro
{
    using Application.ViewModel.Financeiro;
    using Architecture;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface ICriterioCobrancaApplication : IBaseApplication<CriterioCobranca>
    {
        DateTime? ObterDataInicioAcrescimoMulta(ETipoCriterioCobranca tipoCriterioCobranca, int exercicio);
        List<SelectListItem> ObterSelectListItemPorIntervaloDeFaixa(ETipoCriterioCobranca tipoCriterioCobranca);
        CriterioCobrancaViewModel ObterCriterioCobrancaDoExercicioPorPorTipoCriterioID(int tipoCriterioCobrancaID);

        
    }
}