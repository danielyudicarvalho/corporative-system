using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Reuniao;

namespace Application.ViewModel.Reuniao.Convocacao.Convocado.Manutencao
{
    public class ConsultaConvocacoesConvocadoReuniaoViewModel : BaseViewModel
    {
        [Display(Name = "Situação da Convocação:")]
        public ESituacaoReuniaoConvocacao? SituacaoValorID { get; set; }

        [Display(Name = "Presença:")]
        public ETipoConfirmacaoPresenca? TipoConfirmacaoValorID { get; set; }

        [Display(Name = "Data de início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data de término:")]
        public DateTime? DataFim { get; set; }

        public IList<ResultadoConsultaConvocacoesConvocadoReuniaoViewModel> Convocacoes { get; set; } = new List<ResultadoConsultaConvocacoesConvocadoReuniaoViewModel>();
    }
}
