namespace Application.Logic.SistemaLegado.Art
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using Interfaces.Modules.SistemaLegado.Art;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class ArtCidadeSistemaLegadoApplication : BaseApplication<ArtCidadeSistemaLegado>, IArtCidadeSistemaLegadoApplication
    {
        private readonly IArtCidadeSistemaLegadoRepository _repository;

        public ArtCidadeSistemaLegadoApplication(IArtCidadeSistemaLegadoRepository repository)
        {
            _repository = repository;
        }

        public List<Select2> ObterMunicipiosSelect2PorUF(EUF uf)
        {
            return _repository.ObterMunicipiosPorUF(uf).ToList().Select(m => new Select2(m.Codigo.ToString(), m.Cidade)).ToList();
        }

        public List<SelectListItem> ObterMunicipiosSelectListItemPorUF(EUF uf)
        {
            return _repository.ObterMunicipiosPorUF(uf).ToList().Select(m => new SelectListItem { Value = m.Codigo.ToString(), Text = m.Cidade }).ToList();
        }
    }
}