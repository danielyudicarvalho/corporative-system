namespace Application.Logic.SistemaLegado.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro;
    using Interfaces.Modules.SistemaLegado.Cadastro;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class TituloProfissionalSistemaLegadoApplication : BaseApplication<TituloProfissionalSistemaLegado>, ITituloProfissionalSistemaLegadoApplication
    {
        private readonly ITituloProfissionalSistemaLegadoRepository _repository;

        public TituloProfissionalSistemaLegadoApplication(ITituloProfissionalSistemaLegadoRepository repository)
        {
            _repository = repository;
        }

        public List<SelectListItem> ObterTodosSelectListItem()
        {
            return _repository.ObterTodos().OrderBy(t => t.Descricao).ToList().Select(t => new SelectListItem
            {
                Value = t.Codigo.ToString(),
                Text = $"{t.Codigo} - {t.Descricao}"
            }).ToList();
        }
    }
}