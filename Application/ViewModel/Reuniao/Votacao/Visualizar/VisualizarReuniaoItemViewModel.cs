namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    public class VisualizarReuniaoItemViewModel : BaseViewModel
    {
        public int ReuniaoItemID { get; set; }
        public int ReuniaoID { get; set; }
        public int? ReuniaoItemPaiID { get; set; }
        public int? ReuniaoPautaItemID { get; set; }
        public int Ordem { get; set; }
        public string OrdemCompleta { get; set; }
        public int Nivel { get; set; }
        public Guid CodigoReuniao { get; set; }
        public ESituacaoReuniao SituacaoReuniaoValorID { get; set; }
        public bool ExibirAcoes { get; set; }

        [AllowHtml]
        public string Resumo { get; set; }

        [AllowHtml]
        public string ResumoCompleto { get; set; }
        public EAcaoReuniaoPautaItem? AcaoValorID { get; set; }
        public ETipoProcessoReuniaoConfiguradorPauta? TipoProcessoValorID { get; set; }
        public int? ProcessoAutoInfracaoID { get; set; }
        public int? ProcessoAtendimentoID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public Guid? DocumentoArquivoID { get; set; }
        public int? DocumentoProcessoAdministrativoID { get; set; }
        public string Observacao { get; set; }
        public int? ReuniaoParticipantePedidoVistasID { get; set; }
        public string NomeParticipantePedidoVistas { get; set; }
        public string CargoParticipantePedidoVistas { get; set; }
        public ESituacaoReuniaoItem SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool PossuiProcessosAutoInfracaoOuAtendimentoVinculados { get; set; }
        public string NumeroProtocoloFormatado { get; set; }

        public List<VisualizarReuniaoItemViewModel> Filhos { get; set; } = new List<VisualizarReuniaoItemViewModel>();
        public List<VisualizarReuniaoItemHistoricoViewModel> Historicos { get; set; } = new List<VisualizarReuniaoItemHistoricoViewModel>();

        public string ObterCorLiOuTrDeAcordoComSituacao()
        {
            switch (SituacaoValorID)
            {
                case ESituacaoReuniaoItem.ENCERRADO:
                    return "success";
                case ESituacaoReuniaoItem.EXCLUÍDO:
                    return "danger";
                case ESituacaoReuniaoItem.PEDIDO_VISTAS:
                    return "info";
                case ESituacaoReuniaoItem.EM_VOTAÇÃO:
                case ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO:
                    return "warning";
            }

            return "default";
        }
    }
}