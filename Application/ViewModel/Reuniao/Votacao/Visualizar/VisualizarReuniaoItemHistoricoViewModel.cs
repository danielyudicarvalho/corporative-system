namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;

    public class VisualizarReuniaoItemHistoricoViewModel
    {
        public int ReuniaoItemHistoricoID { get; set; }
        public int ReuniaoItemID { get; set; }
        public int? Ordem { get; set; }
        public string Resumo { get; set; }
        public EAcaoReuniaoPautaItem? AcaoValorID { get; set; }
        public string Observacao { get; set; }
        public int? ReuniaoParticipantePedidoVistasID { get; set; }
        public string NomeParticipantePedidoVistas { get; set; }
        public string CargoParticipantePedidoVistas { get; set; }
        public ESituacaoReuniaoItem? SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}