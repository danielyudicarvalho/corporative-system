using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Application.ViewModel.Cadastro.ProfissionalSistema;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Application.ViewModel.Anuidade.BaixaAnuidadeOutroCrea
{
    public class InserirSolicitacaoBaixaAnuidadeViewModel : BaseViewModel
    {
        public InserirSolicitacaoBaixaAnuidadeViewModel()
        {
            Anos = new List<int>();
            AnosExibicao = new List<int>();
            ParcelasJaPagas = new List<int>();
            Parcelas = new List<SolicitacaoBaixaAnuidadeParcelaViewModel>();
            Anexos = new List<Anexo>();
        }

        [Display(Name = "Profissional do Sistema:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int ProfissionalSistemaID { get; set; }

        public ProfissionalSistemaViewModel ProfissionalSistema { get; set; }

        [Display(Name = "Total de Parcelas:")]
        public int? TotalParcelas { get; set; }

        [Display(Name = "Exercícios:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public List<int> Anos { get; set; }

        public List<int> AnosExibicao { get; set; }

        [Display(Name = "CREA:"), Required(ErrorMessage = "Campo Oberigatório!")]
        public EConselhoRegional? ConselhoRegionalID { get; set; }

        [Display(Name = "Está sendo paga parcelada?"), Required(ErrorMessage = "Campo Oberigatório!")]
        public bool EstaParcelada { get; set; }

        public int QuantidadeMaximaParcelas { get; set; }

        [Display(Name = "Data do primeiro vencimento:")]
        public DateTime? DataDoPrimeiroVencimento { get; set; }

        [Display(Name = "Data do pagamento:")]
        public DateTime? DataDoPagamento { get; set; }
        public List<int> ParcelasJaPagas { get; set; }
        public List<SolicitacaoBaixaAnuidadeParcelaViewModel> Parcelas { get; set; }

        public List<Anexo> Anexos { get; set; }
    }
}