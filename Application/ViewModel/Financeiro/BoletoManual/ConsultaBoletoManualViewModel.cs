using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Financeiro;

namespace Application.ViewModel.Financeiro.BoletoManual
{
    [Serializable]
    public class ConsultaBoletoManualViewModel : BaseViewModel
    {        
        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }
        
        [Display(Name = "Nº Documento:")]        
        public int? TituloID { get; set; }

        [Display(Name = "Nosso Número:"), StringLength(18, ErrorMessage = "Máximo 18 dígitos!")]
        public string NossoNumero { get; set; }
        
        [Display(Name = "Critério Cobrança:")]        
        public ETipoCriterioCobranca? TipoCriterioCobrancaID { get; set; }
        public List<TipoCriterioCobranca> TiposCriterioCobranca { get; set; }

        public IQueryable<Domain.Logic.Entities.Financeiro.Boleto.Boleto> Boletos { get; set; }
    }
}