namespace Application.Logic.SistemaLegado.Art
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using Interfaces.Modules.SistemaLegado.Art;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class ArtEntidadeSistemaLegadoApplication : BaseApplication<ArtEntidadeSistemaLegado>, IArtEntidadeSistemaLegadoApplication
    {
        private readonly IArtEntidadeSistemaLegadoRepository _repository;

        public ArtEntidadeSistemaLegadoApplication(IArtEntidadeSistemaLegadoRepository repository)
        {
            _repository = repository;
        }

        public List<SelectListItem> ObterEntidadesSelectList()
        {
            return _repository.ObterTodos().ToList().Select(e => new SelectListItem { Text = e.Descricao, Value = e.Sequencia.ToString() }).ToList();
        }
    }
}