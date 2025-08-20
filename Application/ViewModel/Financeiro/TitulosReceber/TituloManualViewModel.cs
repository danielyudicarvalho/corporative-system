using Application.ViewModel.Base;
using Application.ViewModel.Cadastro.Componentes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;

namespace Application.ViewModel.Financeiro.TitulosReceber
{
    [Serializable]
    public class TituloManualViewModel : BaseViewModel
    {
        public TituloManualViewModel()
        {
            QuantidadeParcelas = 1;
        }

        [Display(Name = "Mensagem - (200 caracteres):"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string MensagemBoleto { get; set; }        

        [Display(Name = "Pagador:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int PagadorPessoaID { get; set; }
        public List<SelectListItem> Pagadores { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo de Critério de Cobrança:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int TipoCriterioCobrancaID { get; set; }
        public IList<SelectListItem> TiposCriterioCobranca { get; set; } = new List<SelectListItem>();

        [Display(Name = "Valor:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public decimal Valor { get; set; }


        [Display(Name = "Faixa de Critério de Cobrança:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? FaixaCriterioCobrancaID { get; set; }
        public List<SelectListItem> Faixas { get; set; } = new List<SelectListItem>();


        public bool ValorMutavel { get; set; }

        [Display(Name = "Data de Vencimento:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataVencimento { get; set; }

        public DateTime DataVencimentoSugestao { get; set; }
        public int QuantidadeMaximaParcelasDoCriterio { get; set; }

        [Display(Name = "Quantidade de Parcela:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int QuantidadeParcelas { get; set; }

        public List<ParcelaTituloManualViewModel> Parcelas { get; set; } = new List<ParcelaTituloManualViewModel>();
        public PessoaSimplificadaViewModel PessoaSimplificadaViewModel { get; set; }

        public void ConfigurarCriterio(CriterioCobrancaViewModel criterioCobrancaViewModel) 
        {
            ValorMutavel = criterioCobrancaViewModel.ValorMutavel;
            Valor = criterioCobrancaViewModel.Valor ?? 0;
            QuantidadeMaximaParcelasDoCriterio = criterioCobrancaViewModel.QuantidadeMaximaParcelamento;            
            if (criterioCobrancaViewModel.Faixas.Any())            
                Faixas = criterioCobrancaViewModel.Faixas.Select(f => new SelectListItem { Text = f.IntervaloFaixaStr(), Value = f.FaixaCriterioCobrancaID.ToString() }).ToList();            

        }


    }
}
