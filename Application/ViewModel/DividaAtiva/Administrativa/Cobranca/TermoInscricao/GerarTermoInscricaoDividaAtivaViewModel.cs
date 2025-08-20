namespace Application.ViewModel.DividaAtiva.Administrativa.Cobranca.TermoInscricao
{
    using System.Web.Mvc;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Cadastro.Componentes.Endereco;
    using Visualizar;
    public class GerarTermoInscricaoDividaAtivaViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }

        [Display(Name = "Endereço Correspondência:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? EnderecoCorrespondenciaID { get; set; }


        [Display(Name = "Informar novo Endereço Correspondência?")]
        public bool InformarNovoEnderco { get; set; }


        [Display(Name = "Usuário Assinatura:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioAssinadorID { get; set; }
        public List<SelectListItem> UsuariosAssinatura { get; set; } = new List<SelectListItem>();

        public List<VisualizarEnderecoViewModel> Enderecos { get; set; } = new List<VisualizarEnderecoViewModel>();

        public EnderecoViewModel Endereco
        {
            get { return endereco ?? (endereco = new EnderecoViewModel()); }
            set { endereco = value; }
        }
        private EnderecoViewModel endereco;

        public VisualizarDividaAtivaMemoriaCalculoViewModel MemoriaCalculo { get; set; }
    }
}
