namespace Application.ViewModel.GestaoDocumento.ConsultaPublica
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Base;
    public class ConsultaPublicaGeDocViewModel : BaseViewModel
    {

        [Display(Name = "Verificação de segurança:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Área:")]
        public int? AreaID { get; set; }

        public IList<SelectListItem> Areas { get; set; } = new List<SelectListItem>();
        [Display(Name = "Serviço:")]
        public int? ServicoID { get; set; }

        public IList<SelectListItem> Servicos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Palavra Chave:")]
        public string PalavraChave { get; set; }


        public IList<ResultadoConsultaPublicaGeDocViewModel> Documentos { get; set; } = new List<ResultadoConsultaPublicaGeDocViewModel>();


        public void EstadoValidoConsulta()
        {
            ValidarCaptcha(ValorCaptcha);
            
        }
    }
}
