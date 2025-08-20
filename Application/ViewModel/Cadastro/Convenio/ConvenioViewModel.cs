using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Cadastro.Convenio
{
    public class ConvenioViewModel 
    {
        public int ConvenioID { get; set; }

        [Display(Name = "Tipo da Ação institucional:")]
        [Required(ErrorMessage = "Informe o Tipo da Restrição.")]
        public ETipoAcaoInstitucional? TipoAcaoInstitucionalValorID { get; set; }

        [Display(Name = "Número do Convênio:")]
        [Required(ErrorMessage = "Informe o Número do Convênio.")]
        [StringLength(30, ErrorMessage = "Máximo 30 caracteres!")]
        public string Numero { get; set; }

        [Display(Name = "Data de Início:")]
        [Required(ErrorMessage = "Informe a Data de Início.")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Pessoa Física/Jurídica:")]
        [Required(ErrorMessage = "Informe a Pessoa Física/Jurídica.")]
        public int? PessoaID { get; set; }
        public List<SelectListItem> Pessoas { get; set; }

        [Display(Name = "Observação:")]
        //[Required(ErrorMessage = "Informe a Observação.")]
        [StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        public string Observacao { get; set; }

        [Display(Name = "Empresa Contratada:")]
        public int? EmpresaContratadaID { get; set; }
        public List<SelectListItem> Empresas { get; set; }

        [Display(Name = "Valor Referência Contrato:")]
        public decimal? ValorReferenciaContrato { get; set; }

    }
}
