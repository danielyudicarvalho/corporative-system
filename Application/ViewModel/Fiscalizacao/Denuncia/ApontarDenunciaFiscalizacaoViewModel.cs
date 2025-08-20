using System;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Fiscalizacao.Denuncia
{
    public class ApontarDenunciaFiscalizacaoViewModel : BaseViewModel
    {
        public Domain.Logic.Entities.Fiscalizacao.Denuncia.DenunciaFiscalizacao DenunciaFiscalizacao { get; set; }
        public int DenunciaFiscalizacaoID { get; set; }

        [Display(Name = "Data da Ocorrência:")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataOcorrencia { get; set; }

        [Display(Name = "Descritivo:")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public string Descricao { get; set; }
        
        [Display(Name = "Situação:")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public ESituacaoApontarDenunciaFiscalizacao? SituacaoValorID { get; set; }

        [Display(Name = "Foi realizada fiscalização no local?")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public EBoleano? RealizouFiscalizacao { get; set; }

        [Display(Name = "Nº Ficha Visita:")]
        [Required(ErrorMessage = "Campo Obrigatório!")]
        public int? FichaVisitaID { get; set; }        
    }
}