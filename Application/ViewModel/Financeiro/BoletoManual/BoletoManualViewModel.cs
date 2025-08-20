using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Application.ViewModel.Cadastro.Componentes;
using Domain.Logic.Entities.Financeiro;

namespace Application.ViewModel.Financeiro.BoletoManual
{
    [Serializable]
    public class BoletoManualViewModel : BaseViewModel
    {

        public BoletoManualViewModel()
        {
            Pagadores = new List<SelectListItem>();
            TiposCriterioCobranca = new List<SelectListItem>();
            PessoaSimplificadaViewModel = new PessoaSimplificadaViewModel();
        }
        
        [Display(Name = "Mensagem - Linha 1 (100 caracteres):"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string MensagemLinha1 { get; set; }

        [Display(Name = "Mensagem - Linha 2 (100 caracteres):"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string MensagemLinha2 { get; set; }

        [Display(Name = "Mensagem - Linha 3 (100 caracteres):"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string MensagemLinha3 { get; set; }

        [Display(Name = "Mensagem - Linha 4 (100 caracteres):"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string MensagemLinha4 { get; set; }

        [Display(Name = "Pagador:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int PagadorPessoaID { get; set; }        
        public List<SelectListItem> Pagadores { get; set; }
        
        [Display(Name = "Tipo de Critério de Cobrança:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int TipoCriterioCobrancaID { get; set; }
        public List<SelectListItem> TiposCriterioCobranca { get; set; }

        [Display(Name = "Valor:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public decimal Valor { get; set; }

        public bool ValorMutavel { get; set; }
        
        [Display(Name = "Data de Vencimento:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataVencimento { get; set; }

        public DateTime DataVencimentoSugestao { get; set; }        
        public int QuantidadeMaximaParcelasDoCriterio { get; set; }

        [Display(Name = "Quantidade de Parcela:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int QuantidadeParcelas { get; set; }

        public Titulo TituloPreVisualizacao { get; set; }

        public PessoaSimplificadaViewModel PessoaSimplificadaViewModel { get; set; }
    }
}