namespace Application.ViewModel.Fiscalizacao.Auto
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using System.Web.Mvc;
    public class InstrucaoAtuoInfracaoViewModel : BaseViewModel
    {
        public int AutoInfracaoID { get; set; }

        [Display(Name = "Nº AI:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Informe a instrução!"),AllowHtml]
        public string Descricao { get; set; }

        public  List<NovoAnexoViewModel> Anexos { get; set; } = new List<NovoAnexoViewModel>();

    }
}
