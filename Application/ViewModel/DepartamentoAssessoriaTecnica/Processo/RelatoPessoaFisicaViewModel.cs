namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class RelatoPessoaFisicaViewModel
    {
        public RelatoPessoaFisicaViewModel()
        {
            Itens = new List<RelatoPessoaFisicaItemViewModel>();
        }

        [Display(Name = "Data de Início do Desconto (se deferir, obrigatório):"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataInicioDesconto { get; set; }

        [Display(Name = "Possui Georreferenciamento?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool PossuiGeorreferenciamento { get; set; }

        [Display(Name = "Restrição:")]
        public string Restricao { get; set; }

        [Display(Name = "Atribuição:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Atribuicao { get; set; }

        [Display(Name = "Tipo do Título:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ETipoRegistroPessoaFisica? TipoRegistroPessoaFisicaValorID { get; set; }

        public List<RelatoPessoaFisicaItemViewModel> Itens { get; set; }
    }
}