namespace Application.ViewModel.Art.Multipla
{
    using Commons.Util;
    using System.Collections.Generic;
    using System.Linq;
    using Visualizar;

    public class QuantidadeArtMultiplaViewModel : BaseArtViewModel
    {
        public VisualizarContratanteArtViewModel Contratante { get; set; }

        public List<ItemQuantidadeArtMultiplaViewModel> QuantidadesAtividades { get; set; } = new List<ItemQuantidadeArtMultiplaViewModel>();
        public List<VisualizarContratanteArtViewModel> Contratantes { get; set; } = new List<VisualizarContratanteArtViewModel>();
        public List<VisualizarAtividadeTecnicaArtViewModel> Atividades { get; set; } = new List<VisualizarAtividadeTecnicaArtViewModel>();

        public List<ItemQuantidadeArtMultiplaViewModel> QuantidadesAtividadesValidas => QuantidadesAtividades.Where(qtd => qtd.Quantidade.StrToDecimalNull() > 0 && qtd.AtividadeTecnicaArtID > 0).ToList();
    }
}