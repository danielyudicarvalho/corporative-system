namespace Application.ViewModel.Cadastro.Cartorio
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    public class ConsultaCartorioViewModel : BaseViewModel
    {
        public int CartorioID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoCartorio? SituacaoValorID { get; set; }

        public List<VisualizarCartorioViewModel> Cartorios { get; set; }

    }
}
