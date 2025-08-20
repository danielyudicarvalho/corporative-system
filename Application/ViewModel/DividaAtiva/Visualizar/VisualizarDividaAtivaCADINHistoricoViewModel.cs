namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDividaAtivaCADINHistoricoViewModel
    {
        public int DividaAtivaCADINHistoricoID { get; set; }
        public int DividaAtivaCADINID { get; set; }
        public EAcaoDividaAtivaCADIN AcaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioID { get; set; }
        public string Usuario { get; set; }
        public bool HistoricoPodeSerDetalhado { get; protected set; }

        [Display(Name = "Tipo da Data:")]
        public ETipoDataCADIN? TipoDataValorID { get; set; }

        [Display(Name = "Data:")]
        public DateTime? Data { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }
    }
}