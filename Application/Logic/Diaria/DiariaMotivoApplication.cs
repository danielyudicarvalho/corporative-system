namespace Application.Logic.Diaria
{
    using Domain.Logic.Entities;
    using Architecture;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using Interfaces.Modules.Diaria;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class DiariaMotivoApplication : BaseApplication<DiariaMotivo>, IDiariaMotivoApplication
    {
        private readonly IDiariaMotivoRepository _repository;

        public DiariaMotivoApplication(IDiariaMotivoRepository repository)
        {
            _repository = repository;
        }

        public List<SelectListItem> ObterAtivosPorTipoSelectListItem(ETipoDiariaMotivo tipo)
        {
            return _repository.ObterAtivosPorTipo(tipo).ToList().Select(x => new SelectListItem { Text = x.Descricao, Value = x.DiariaMotivoID.ToString() }).ToList();
        }

        public List<Select2> ObterPorTipoEValorID(ETipoDiariaMotivo tipo, int valorID)
        {
            return _repository.ObterPorTipoEValorID(tipo,valorID).ToList().Select(x => new Select2(x.DiariaMotivoID,x.Descricao)).ToList();
        }
    }
}