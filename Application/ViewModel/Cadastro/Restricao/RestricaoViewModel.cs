namespace Application.ViewModel.Cadastro.Restricao
{
    using Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Arquivo.Anexo;
    public class RestricaoViewModel : BaseViewModel
    {
        public int RestricaoID { get; set; }
        public IList<SelectListItem> TiposValores { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo da Restrição:")]
        [Required(ErrorMessage = "Informe o Tipo da Restrição.")]
        public IList<int> TiposSelecionados { get; set; } = new List<int>();

        [Display(Name = "Número do Documento:")]
        [Required(ErrorMessage = "Informe o Número do Documento.")]
        [StringLength(156, ErrorMessage = "Máximo 156 caracteres!")]
        public string NumeroDocumento { get; set; }

        [Display(Name = "Data de Início:")]
        [Required(ErrorMessage = "Informe a Data de Início.")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Título Profissional:")]
        public int? TituloProfissionalID { get; set; }
        public IList<SelectListItem> Titulos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Observação:")]
        [Required(ErrorMessage = "Informe a Observação.")]
        public string Observacao { get; set; }

        [Display(Name = "Pessoa Física/Jurídica:")]
        public int? PessoaID { get; set; }
        public IList<SelectListItem> Pessoas { get; set; } = new List<SelectListItem>();
        public NovoAnexoViewModel Anexo { get; set; }

    }
}
