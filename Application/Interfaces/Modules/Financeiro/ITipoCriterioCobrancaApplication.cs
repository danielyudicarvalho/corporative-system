namespace Application.Interfaces.Modules.Financeiro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Financeiro;

    public interface ITipoCriterioCobrancaApplication : IBaseApplication<TipoCriterioCobranca>
    {
        IEnumerable<TipoCriterioCobrancaViewModel> ObterTiposCriterioCobrancaQuerPermitemGeracaoDeBoletoManual(bool? permiteBoletoManual);
        IList<SelectListItem> ObterTiposCriteriosPorTipoPessoa(ETipoPessoa tipoPessoa);
    }
}