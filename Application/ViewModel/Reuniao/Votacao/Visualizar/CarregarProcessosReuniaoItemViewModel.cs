namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class CarregarProcessosReuniaoItemViewModel : BaseViewModel
    {
        public bool ExibirAcoes { get; set; }
        public Guid Codigo { get; set; }
        public ESituacaoReuniao SituacaoValorID { get; set; }
        public int ReuniaoItemPaiID { get; set; }
        public int? MaiorOrdem { get; set; }
        public List<VisualizarReuniaoItemViewModel> Filhos { get; set; } = new List<VisualizarReuniaoItemViewModel>();
    }
}