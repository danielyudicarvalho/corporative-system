namespace Application.ViewModel.Cadastro.Restricao
{
    using Application.ViewModel.Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class PesquisaRestricaoViewModel : BaseViewModel
    {
        [Display(Name = "Número da Restrição:")]
        public int? RestricaoID { get; set; }

        [Display(Name = "Número do Documento:")]
        [StringLength(156, ErrorMessage = "Máximo 156 caracteres!")]
        public string NumeroDocumento { get; set; }

        [Display(Name = "Título Profissional:")]
        public int? TituloProfissionalID { get; set; }
        public IQueryable<TituloProfissional> Titulos { get; set; }

        [Display(Name = "Observação:")]
        [StringLength(156, ErrorMessage = "Máximo 156 caracteres!")]
        public string Observacao { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        [StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoRestricao? SituacaoValorID { get; set; }

        [Display(Name = "Tipo da Restrição:")]
        public int? TipoRestricaoValorID { get; set; }
        public IList<SelectListItem> Tipos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Data de Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }


        public List<ResultadoPesquisaRestricaoViewModel> Restricoes { get; set; } = new List<ResultadoPesquisaRestricaoViewModel>();
    }
}
