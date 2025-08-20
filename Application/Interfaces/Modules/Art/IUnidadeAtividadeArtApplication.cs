namespace Application.Interfaces.Modules.Art
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Art.Visualizar;

    public interface IUnidadeAtividadeArtApplication : IBaseApplication<UnidadeAtividadeArt>
    {
        IList<SelectListItem> ObterUnidadesArtPorTipo(ETipoArt tipoArt);
        IList<UnidadeAtividadeArtViewModel> ObterUnidadesAtivas();
    }
}