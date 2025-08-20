namespace Application.Logic.Cadastro.Correios
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro.Correios;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Correios;
    using Interfaces.Modules.Cadastro.Correios;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class MotivoDevolucaoArApplication : BaseApplication<MotivoDevolucaoAR>, IMotivoDevolucaoArApplication
    {
        private readonly IMotivoDevolucaoArRepository _repository;

        public MotivoDevolucaoArApplication(IMotivoDevolucaoArRepository repository)
        {
            _repository = repository;
        }

        public List<SelectListItem> ObterMotivosSelectListItem()
        {
            return _repository.ObterVisiveis().ToList().Select(t => new SelectListItem { Text = t.Descricao, Value = t.MotivoDevolucaoARID.ToString() }).ToList();
        }

        public List<SelectListItem> ObterMotivosUtilizadosEmAutoInfracaoSelectListItem()
        {
            return _repository.ObterMotivosUtilizadosEmAutoInfracao().ToList().Select(t => new SelectListItem { Text = t.Descricao, Value = t.MotivoDevolucaoARID.ToString() }).ToList();
        }

        public List<SelectListItem> ObterMotivosUtilizadosEmProcessoAdmPostagemSelectListItem()
        {
            return _repository.ObterMotivosUtilizadosEmProcessoAdmPostagem().ToList().Select(t => new SelectListItem { Text = t.Descricao, Value = t.MotivoDevolucaoARID.ToString() }).ToList();
        }
    }
}