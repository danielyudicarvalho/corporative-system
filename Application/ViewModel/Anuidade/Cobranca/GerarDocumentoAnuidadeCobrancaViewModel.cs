namespace Application.ViewModel.Anuidade.Cobranca
{
    using Base;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class GerarDocumentoAnuidadeCobrancaViewModel : BaseViewModel
    {
        public int AnuidadeCobrancaID { get; set; }


        [Display(Name = "Texto Documento:")]
        public string TextoDocumento { get; set; }

        [Display(Name = "Área:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? AreaCadastroID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo Assinatura:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoAssinaturaDocumento? TipoAssinaturaDocumentoValorID { get; set; }

        [Display(Name = "Usuário Assinatura:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioAssinaturaID { get; set; }
        public List<SelectListItem> UsuariosAssinatura { get; set; } = new List<SelectListItem>();
    }
}