namespace Application.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Modules.Cadastro;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class MotivoApplication : BaseApplication<Motivo>, IMotivoApplication
    {
        private readonly IMotivoRepository _repository;

        public MotivoApplication(IMotivoRepository repository)
        {
            _repository = repository;
        }

        public List<SelectListItem> ObterAtivosPorTipoSelectListItem(ETipoMotivo tipo)
        {
            return _repository.ObterAtivosPorTipo(tipo).ToList().Select(x => new SelectListItem { Text = x.Descricao, Value = x.MotivoID.ToString() }).ToList();
        }

        public List<SelectListItem> ObterAtivosPorTipoEValorIDSelectListItem(ETipoMotivo tipo, int valorID)
        {
            return _repository.ObterPorTipoEValorID(tipo, valorID).ToList().Select(x => new SelectListItem { Text = x.Descricao, Value = x.MotivoID.ToString() }).ToList();
        }

        public List<Select2> ObterPorTipoEValorID(ETipoMotivo tipo, int valorID)
        {
            return _repository.ObterPorTipoEValorID(tipo, valorID).ToList().Select(x => new Select2(x.MotivoID, x.Descricao)).ToList();
        }
    }
}