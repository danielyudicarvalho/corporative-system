namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using System;
    using System.Collections.Generic;

    public class VisualizarDividaAtivaCADINViewModel
    {
        public int DividaAtivaCADINID { get; set; }
        public DateTime? DataEnvio { get; set; }
        public string NumeroAR { get; set; }
        public DateTime? DataRecebimentoAR { get; set; }
        public DateTime? DataPostagemAR { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }

        public List<VisualizarDividaAtivaCADINHistoricoViewModel> Historicos { get; set; } = new List<VisualizarDividaAtivaCADINHistoricoViewModel>();
    }
}