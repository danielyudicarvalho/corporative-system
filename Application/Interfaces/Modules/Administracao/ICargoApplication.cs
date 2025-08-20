namespace Application.Interfaces.Modules.Administracao
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Administracao;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Administracao;

    public interface ICargoApplication : IBaseApplication<Cargo>
    {
        IEnumerable<SelectListItem> ObterTodosCargosAtivosPorPessoaID(int pessoaID);
        IEnumerable<CargoViewModel> ObterEnquadramentosColaboradores();
        IEnumerable<Select2> ObterAtivosPorNomeSelect2(Select2Query select2Query, int usuarioLogadoID);
        CargoViewModel ObterCargoPorID(int cargoID);
        List<Select2> ObterCargosAtivosPorAreaSelect2(int areaID);
        List<Select2> ObterCargosAtivosSelect2();
        List<Select2> ObterCargosAtivosVinculadosEstruturaBasicaPorAreaSelect2(int areaID);
        IList<Select2> ObterCargosAtivosQueNaoEstaoVinculadosAreaSelect2(int areaID);
        List<SelectListItem> ObterCargosAtivosPorAreaSelectList(int areaID);
        List<SelectListItem> ObterCargosAtivosSelectList();
        IList<SelectListItem> ObterCargosAtivosVinculadosEstruturaBasica();
    }
}