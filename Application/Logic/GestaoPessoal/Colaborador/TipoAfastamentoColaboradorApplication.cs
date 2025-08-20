namespace Application.Logic.GestaoPessoal.Colaborador
{

    using Application.Architecture;
    using Application.Interfaces.Modules.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    public class TipoAfastamentoColaboradorApplication : BaseApplication<TipoAfastamentoColaborador>, ITipoAfastamentoColaboradorApplication
    {
        private readonly ITipoAfastamentoColaboradorRepository repository;

        public TipoAfastamentoColaboradorApplication(ITipoAfastamentoColaboradorRepository repository)
        {
            this.repository = repository;
        }

        public IList<SelectListItem> ObterAtivos()
        {
            return repository.ObterAtivos().Select(x => new SelectListItem { Text = x.Descricao, Value = x.TipoAfastamentoColaboradorID.ToString() }).OrderBy(c=>c.Text).ToList();
        }
    }
}
