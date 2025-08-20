namespace Application.ViewModel.Anuidade.Cobranca.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarAnuidadeCobrancaHistoricoViewModel
    {
        public int AnuidadeCobrancaHistoricoID { get; set; }
        public int AnuidadeCobrancaID { get; set; }
        public ETipoDocumentoAnuidadeCobranca? TipoDocumentoValorID { get; set; }
        public string NomeUsuario { get; set; }
        public DateTime Data { get; set; }
        public bool HistoricoPodeSerDetalhado { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Motivo:")]
        public string DescricaoProcessoMotivo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAnuidadeCobranca SituacaoValorID { get; set; }
    }
}