namespace Application.ViewModel.Reuniao.Pauta.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;

    public class VisualizarReuniaoPautaItemViewModel : BaseViewModel
    {
        public int ReuniaoPautaItemID { get; set; }
        public int ReuniaoPautaID { get; set; }
        public int? ReuniaoConfiguradorPautaID { get; set; }
        public int? ReuniaoPautaItemPaiID { get; set; }
        public int? ProcessoAtendimentoID { get; set; }
        public int? ProcessoAutoInfracaoID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }

        public Guid? DocumentoArquivoID { get; set; }
        public int? DocumentoProcessoAdministrativoID { get; set; }

        public int Nivel { get; set; }
        public string Resumo { get; set; }
        public EAcaoReuniaoPautaItem? AcaoValorID { get; set; }
        public int Ordem { get; set; }
        public string OrdemCompleta { get; set; }
        public ETipoProcessoReuniaoConfiguradorPauta? TipoProcessoValorID { get; set; }
        public ESituacaoReuniaoPautaItem SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool PossuiProcessosAutoInfracaoOuAtendimentoVinculados { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public bool PodeGerarCargaProcessoAtendimento { get; set; }
        public bool PodeGerarCargaProcessoAI { get; set; }
        public bool  PautaEstaAtiva { get; set; }

        public string NomeInteressado { get; set; }


        public List<VisualizarReuniaoPautaItemViewModel> ItensFilhos { get; set; } = new List<VisualizarReuniaoPautaItemViewModel>();
    }
}