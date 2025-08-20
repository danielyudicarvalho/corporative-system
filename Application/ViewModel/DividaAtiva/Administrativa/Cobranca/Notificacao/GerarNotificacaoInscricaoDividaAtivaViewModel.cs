namespace Application.ViewModel.DividaAtiva.Administrativa.Cobranca.Notificacao
{
    using System.Web.Mvc;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Cadastro.Componentes.Endereco;
    using Visualizar;
    public class GerarNotificacaoInscricaoDividaAtivaViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }

        [Display(Name = "Endereço Correspondência:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? EnderecoCorrespondenciaID { get; set; }


        [Display(Name = "Informar novo Endereço Correspondência?")]
        public bool InformarNovoEnderco { get; set; }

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
