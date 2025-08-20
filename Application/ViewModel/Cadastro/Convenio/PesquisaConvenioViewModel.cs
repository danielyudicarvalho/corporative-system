namespace Application.ViewModel.Cadastro.Convenio
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    public class PesquisaConvenioViewModel : BaseViewModel
    {
        [Display(Name = "Código do Convênio:")]
        public int? ConvenioID { get; set; }

        [Display(Name = "Número do Convênio:")]
        [StringLength(30, ErrorMessage = "Máximo 30 caracteres!")]
        public string Numero { get; set; }

        [Display(Name = "Observação:")]
        [StringLength(156, ErrorMessage = "Máximo 156 caracteres!")]
        public string Observacao { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        [StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoRestricao? SituacaoValorID { get; set; }

        [Display(Name = "Tipo da Ação institucional:")]
        public ETipoAcaoInstitucional? TipoAcaoInstitucionalValorID { get; set; }

        [Display(Name = "Data de Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        public IQueryable<Convenio> Convenios { get; set; }
    }
}
