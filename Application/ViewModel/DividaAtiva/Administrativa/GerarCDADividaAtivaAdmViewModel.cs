namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Visualizar;

    public class GerarCDADividaAtivaAdmViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Usuário Assinatura:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioAssinaturaID { get; set; }
        public List<SelectListItem> UsuariosAssinatura { get; set; } = new List<SelectListItem>();

        public List<VisualizarDividaAtivaCobrancaMemoriaCalculoViewModel> MemoriasDeCalculos { get; set; } = new List<VisualizarDividaAtivaCobrancaMemoriaCalculoViewModel>();
    }
}