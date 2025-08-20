namespace Application.Logic.Administracao
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::AutoMapper;
    using Interfaces.Modules.Administracao;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Administracao;

    public class CargoApplication : BaseApplication<Cargo>, ICargoApplication
    {
        private readonly ICargoRepository repository;

        public CargoApplication(ICargoRepository repository)
        {
            this.repository = repository;
        }

        public IEnumerable<SelectListItem> ObterTodosCargosAtivosPorPessoaID(int pessoaID)
        {
            return repository.ObterTodosCargosAtivosPorPessoaID(pessoaID).Select(a => new SelectListItem { Text = a.Nome, Value = a.CargoID.ToString() }).Distinct().OrderBy(x => x.Text);
        }

        public IEnumerable<CargoViewModel> ObterEnquadramentosColaboradores()
        {
            return Mapper.Map<List<CargoViewModel>>(repository.ObterEnquadramentosColaboradores());
        }

        public List<Select2> ObterCargosAtivosPorAreaSelect2(int areaID)
        {
            return repository.ObterCargosAtivosPorArea(areaID).ToList().Select(x => new Select2(x.CargoID, x.Nome)).ToList();
        }

        public List<Select2> ObterCargosAtivosSelect2()
        {
            return repository.ObterTodosCargosAtivos().ToList().Select(x => new Select2(x.CargoID, x.Nome)).ToList();
        }

        public List<Select2> ObterCargosAtivosVinculadosEstruturaBasicaPorAreaSelect2(int areaID)
        {
            return repository.ObterCargosAtivosPorArea(areaID).Where(x=>x.PertenceEstruturaBasica).ToList().Select(x => new Select2(x.CargoID, x.Nome)).ToList();
        }

        public IList<Select2> ObterCargosAtivosQueNaoEstaoVinculadosAreaSelect2(int areaID)
        {
            return repository.ObterCargosAtivosQueNaoEstaoVinculadosArea(areaID).ToList().Select(x => new Select2(x.CargoID, x.Nome)).ToList();
        }

        public List<SelectListItem> ObterCargosAtivosPorAreaSelectList(int areaID)
        {
            return repository.ObterCargosAtivosPorArea(areaID).ToList().Select(a => new SelectListItem { Text = a.Nome, Value = a.CargoID.ToString() }).Distinct().OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterCargosAtivosSelectList()
        {
            return repository.ObterTodosCargosAtivos().ToList().Select(a => new SelectListItem { Text = a.Nome, Value = a.CargoID.ToString() }).Distinct().OrderBy(x => x.Text).ToList();
        }

        public IList<SelectListItem> ObterCargosAtivosVinculadosEstruturaBasica()
        {
            return repository.ObterTodosCargosAtivos().Where(x=>x.PertenceEstruturaBasica).ToList().Select(a => new SelectListItem { Text = a.Nome, Value = a.CargoID.ToString() }).Distinct().OrderBy(x => x.Text).ToList();
        }

        public IEnumerable<Select2> ObterAtivosPorNomeSelect2(Select2Query select2Query, int usuarioLogadoID)
        {
            return usuarioLogadoID == 0 || string.IsNullOrWhiteSpace(select2Query?.q) ? Enumerable.Empty<Select2>() : repository.ObterAtivosPorNome(select2Query.q).ToList().Select(x => new Select2(x.CargoID, x.Nome));
        }

        public CargoViewModel ObterCargoPorID(int cargoID)
        {
            return Mapper.Map<CargoViewModel>(repository.ObterPorID(cargoID));
        }
    }
}