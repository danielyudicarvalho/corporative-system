namespace Application.ViewModel.RecuperacaoCredito.Passo4
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class RecuperacaoCreditoPasso4ViewModel : RecuperacaoCreditoMenuViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Colaborador representante do CREA-MS:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioColaboradorCREAID { get; set; }

        [Display(Name = "Representante Legal:")]
        public int? UsuarioPFRepresentanteLegalID { get; set; }

        [Display(Name = "Representante Legal:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioPJRepresentanteLegalID { get; set; }

        [Display(Name = "Identificação Representante Legal:")]
        public string IdentificacaoRepresentanteLegal { get; set; }

        [Display(Name = "1ª Testemunha:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioPrimeiraTestemunhaID { get; set; }

        [Display(Name = "2ª Testemunha:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioSegundaTestemunhaID { get; set; }

        public List<SelectListItem> SelectListUsuariosEmpresa { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> SelectListUsuariosColaboradores { get; set; } = new List<SelectListItem>();
    }
}