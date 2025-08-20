namespace Application.Logic.Receiturario
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Receiturario;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;

    public class UnidadeMedidaAgrotoxicoApplication : BaseApplication<UnidadeMedidaAgrotoxico>, IUnidadeMedidaAgrotoxicoApplication
    {

        private readonly IUnidadeMedidaAgrotoxicoRepository repository;

        public UnidadeMedidaAgrotoxicoApplication(IUnidadeMedidaAgrotoxicoRepository repository)
        {
            this.repository = repository;
        }

        public List<SelectListItem> ObterTodasAtivas()
        {
            return repository.ObterTodasAtivas().ToList().Select(x => new SelectListItem
                {Text = x.Nome, Value = x.CodigoUnidadeMedidaIagroID.ToString()}).ToList();
        }
        public List<SelectListItem> ObterUnidadesMedidaTotal()
        {
            return repository.ObterTodasUnidadesQuantidadeTotal().ToList().Select(x => new SelectListItem
                { Text = x.Nome, Value = x.CodigoUnidadeMedidaIagroID.ToString() }).ToList();
        }
        public List<SelectListItem> ObterUnidadesMedidadesPorProdutoID(int produtoId)
        {
            return repository.ObterUnidadesMedidadesPorProdutoID(produtoId).ToList().Select(x => new SelectListItem
                { Text = x.Nome, Value = x.CodigoUnidadeMedidaIagroID.ToString() }).ToList();
        }
    }
}
