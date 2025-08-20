namespace Application.Interfaces.Modules.Cadastro.RenovacaoTerco
{
    using Application.ViewModel.Cadastro.RenovacaoTerco.Calendario;
    using Architecture;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface  ICalendarioRenovacaoTercoApplication : IBaseApplication<CalendarioRenovacaoTerco>
    {
        IList<SelectListItem> ObterPeriodoDeMandatoValidos();
        List<SelectListItem> ObterEntidadesDeClassePorCalendario(int calendarioRenovacaoTercoID);
        IList<CalendarioRenovacaoTercoViewModel> ObterCalendariosPorProfissionalID(int profissionalID);
    }
}