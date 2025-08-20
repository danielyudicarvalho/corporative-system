namespace Application.ViewModel.DividaAtiva.Visualizar.Interessado
{
    using Base;
    using System.Linq;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using TermoConfissao.Manutencao;
    public class VisualizarDividaAtivaInteressadoViewModel : BaseViewModel
    {

        [Required(ErrorMessage = "Campo Obrigatório!"), Display(Name = "Interessado:")]
        public int PessoaID { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Razão Social:")]
        public string RazaoSocial { get; set; }
        public bool PossuiDebito => Termos.Any() || DividasAdministrativas.Any() || DividasExecutivas.Any();

        public IList<ResultadoConsultaDividaAtivaTermoConfissaoViewModel> Termos { get; set; } = new List<ResultadoConsultaDividaAtivaTermoConfissaoViewModel>();
        public IList<VisualizarDividaAtivaAdmInteressadoViewModel> DividasAdministrativas { get; set; }  =new List<VisualizarDividaAtivaAdmInteressadoViewModel>();
        public IList<VisualizarDividaAtivaExecutivaInteressadoViewModel> DividasExecutivas { get; set; } = new List<VisualizarDividaAtivaExecutivaInteressadoViewModel>();
    }
}
