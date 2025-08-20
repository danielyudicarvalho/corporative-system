namespace Application.Interfaces.Modules.Art.Atividade
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Application.ViewModel.Art.Atividade;
    using Domain.Logic.ConstantTypes.Art;
    public interface IConsultaAtividadeArtApplication : IBasePaginacaoApplication<PesquisaAtividadeArtViewModel>
    {
        IEnumerable<SelectListItem> ObterAtividadesAtivasPorTipoArt(ETipoArt tipo);
        IList<SelectListItem> ObterAtividadesUtilizadasEmArt();
        IList<SelectListItem> ObterAtividadesArtPorProfissionalID(int profissionalID);
        AtividadeArtViewModel ObterPorID(int atividadeArtID);
    }
}
