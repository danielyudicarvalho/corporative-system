namespace Application.ViewModel.Processo.AutoInfracao.Manutencao.Julgado
{
    using Commons.Util;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaProcessoAutoInfracaoJulgadoViewModel : BaseViewModel
    {
        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Data Inicial:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Nível Instância:")]
        public ENivelInstanciaProcesso? NivelInstancia { get; set; }

        [Display(Name = "Instância Julgadora:")]
        public int? ProcessoInstanciaID { get; set; }

        [Display(Name = "Situação Penalidade:")]
        public ESituacaoPenalidadeInformarJulgamentoOuDecisao? SituacaoPenalidadeValorID { get; set; }

        [Display(Name = "Motivo:")]
        public int? ProcessoMotivoID { get; set; }

        [Display(Name = "Infração/Penalidade:")]
        public int? IrregularidadeFiscalizadaID { get; set; }
        public List<SelectListItem> Irregularidades { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação Atual:")]
        public ESituacaoProcessoAutoInfracao? SituacaoValorID { get; set; }

        public IEnumerable<ResultadoConsultaProcessoAutoInfracaoJulgadoViewModel> Processos { get; set; } = new List<ResultadoConsultaProcessoAutoInfracaoJulgadoViewModel>();

        internal bool InformouAlgumaCampoParaPesquisa()
        {
            return !string.IsNullOrWhiteSpace(NumeroProtocolo.RemoveMascara())
                   || DataInicial.HasValue
                   || DataFinal.HasValue
                   || NivelInstancia.HasValue
                   || ProcessoInstanciaID.HasValue
                   || SituacaoPenalidadeValorID.HasValue
                   || ProcessoMotivoID.HasValue
                   || IrregularidadeFiscalizadaID.HasValue
                   || SituacaoValorID.HasValue;
        }
    }
}