namespace Application.ViewModel.Art
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    public class EmpresaContratadaArtViewModel : BaseArtViewModel
    {

        [Display(Name = "Empresa Contratada:"), Required(ErrorMessage = "Selecione uma empresa contratada!")]
        public int? EmpresaContratadaID { get; set; }
        public IList<SelectListItem> Empresas { get; set; } = new List<SelectListItem>();


        [Display(Name = "CNPJ:")]
        public string CnpjEmpresaContratada { get; set; }

        [Display(Name = "Nome Fantasia:"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {2} caracteres!")]
        public string NomeEmpresaContratada { get; set; }

        [Display(Name = "Razão Social:"), StringLength(200, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres!")]
        public string RazaoSocialEmpresaContratada { get; set; }

        [Display(Name = "Tipo Empresa:")]
        public ERegistroVistoEmpresaContratadaArtObraServico? TipoRegistroVisto { get; set; }

        [Display(Name = "Número Registro:"), StringLength(50, ErrorMessage = "O {0} deve possuir no máximo {2} caracteres!")]
        public string NumeroRegistroEmpresaContratada { get; set; }

        [Display(Name = "Número Visto:"), StringLength(50, ErrorMessage = "O {0} deve possuir no máximo {2} caracteres!")]
        public string NumeroVistoEmpresaContratada { get; set; }

        public string StyleDivNumeroRegistroEmpresaContratada => TipoRegistroVisto == ERegistroVistoEmpresaContratadaArtObraServico.Registro ? string.Empty : "style=display:none";
        public string StyleDivNumeroVistoEmpresaContratada => TipoRegistroVisto == ERegistroVistoEmpresaContratadaArtObraServico.Visto ? string.Empty : "style=display:none";

        public void ConfigurarEmpresaContratada()
        {
            if (!string.IsNullOrWhiteSpace(NumeroRegistroEmpresaContratada))
                TipoRegistroVisto = ERegistroVistoEmpresaContratadaArtObraServico.Registro;

            if (!string.IsNullOrWhiteSpace(NumeroVistoEmpresaContratada))
                TipoRegistroVisto = ERegistroVistoEmpresaContratadaArtObraServico.Visto;
        }

        public enum ERegistroVistoEmpresaContratadaArtObraServico
        {
            Registro = 1,
            Visto = 2
        }
    }
}