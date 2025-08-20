namespace Application.ViewModel.Fiscalizacao.Denuncia
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    public class ConsultaDenunciaFiscalizacaoViewModel : BaseViewModel
    {
        public bool EhFuncionarioCrea { get; set; }

        [Display(Name = "Nº	Protocolo:")]
        public string NumeroProtocolo { get; set; }
        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }
        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Fiscal:")]
        public int? FiscalPessoaID { get; set; }
        public IList<SelectListItem> Fiscais { get; set; }

        [Display(Name = "CPF Denunciante:")]
        public string CPFDenunciante { get; set; }
        [Display(Name = "Nome Denunciante:")]
        public string NomeDenunciante { get; set; }

        [Display(Name = "Município:")]
        public int? MunicipioID { get; set; }
        public IList<SelectListItem> Municipios { get; set; }

        [Display(Name = "Bairro:")]
        public string Bairro { get; set; }

        [Display(Name = "Logradouro:")]
        public string Logradouro { get; set; }


        [Display(Name = "Situação:")]
        public ESituacaoDenuncia? SituacaoValorID { get; set; }

        public IQueryable<DenunciaFiscalizacao> Denuncias { get; set; }

    }
}
