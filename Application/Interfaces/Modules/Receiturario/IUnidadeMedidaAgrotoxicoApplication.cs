namespace Application.Interfaces.Modules.Receiturario
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Domain.Logic.Entities.Receituario;
    public interface IUnidadeMedidaAgrotoxicoApplication : IBaseApplication<UnidadeMedidaAgrotoxico>
    {
        List<SelectListItem> ObterTodasAtivas();
        List<SelectListItem> ObterUnidadesMedidaTotal();
        List<SelectListItem> ObterUnidadesMedidadesPorProdutoID(int produtoId);
    }
}
