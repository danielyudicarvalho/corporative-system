using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Cadastro.Enquete
{
    public class PesquisaEnqueteViewModel : BaseViewModel
    {
        [StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        [Display(Name = "Descrição:"),AllowHtml]
        public string Descricao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoEnquete? SituacaoValorID { get; set; }

        [Display(Name = "Data de Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Os funcionários do CREA devem responder?")]
        public bool EhCrea { get; set; }

        [Display(Name = "Os profissionais devem responder?")]
        public bool EhProfissional { get; set; }

        [Display(Name = "As empresas do sistema devem responder?")]
        public bool EhEmpresa { get; set; }

        public IQueryable<Domain.Logic.Entities.Cadastro.Enquete> Enquetes { get; set; }
    }
}
