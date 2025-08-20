namespace Application.ViewModel.Receituario.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class PesquisaReceitaAgronomicaViewModel : BaseViewModel
    {
        public int ProfissionalID { get; set; }

        [Display(Name = "CPF do Profissional:")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Nome do Profissional:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Nome Produtor:")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ Produtor:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Cultura:")]
        public string CulturaDescricao { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataEmissaoInicial { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataEmissaoFinal { get; set; }

        [Display(Name = "Número da Receita:")]
        public string NumeroReceita { get; set; }

        [Display(Name = "Número da Receita Externa:")]
        public string NumeroReceitaExterno { get; set; }

        [Display(Name = "Empresa Credenciada:")]
        public int? PessoaCredenciadaID { get; set; }
        public IEnumerable<SelectListItem> Credenciadas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação:")]
        public ESituacaoReceituario? SituacaoValorID { get; set; }

        [Display(Name = "Número ART:")]
        public string NumeroArt { get; set; }

        [Display(Name = "Propriedade:")]
        public string Propriedade { get; set; }

        [Display(Name = "Localização:")]
        public string Localizacao { get; set; }

        [Display(Name = "Município:")]
        public int? MunicipioID { get; set; }
        public List<SelectListItem> MunicipiosMS { get; set; } = new List<SelectListItem>();


        [Display(Name = "Inscrição Estadual:")]
        public string InscricaoEstadual { get; set; }
        public IEnumerable<ResultadoPesquisaReceitaViewModel> Receitas { get; set; } = new List<ResultadoPesquisaReceitaViewModel>();
    }
}