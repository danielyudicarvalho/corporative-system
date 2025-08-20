namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;

    public class VisualizarReuniaoParticipanteViewModel
    {
        public int ReuniaoParticipanteID { get; set; }
        public int ReuniaoID { get; set; }
        public Guid Codigo { get; set; }
        public bool EhEfetivo { get; set; }
        public int? ReuniaoParticipanteEfetivoID { get; set; }
        public int? ReuniaoConvocadoID { get; set; }
        public EAcaoParticipanteReuniao AcaoValorID { get; set; }
        public int UsuarioID { get; set; }
        public string Usuario { get; set; }
        public string UsuarioEfetivo { get; set; }
        public ETipoConfirmacaoPresenca? TipoConfirmacaoValorID { get; set; }
        public string Cargo { get; set; }
        public DateTime? DataConfirmacaoPresenca { get; set; }
        public ESituacaoQuorumParticipante? SituacaoQuorumValorID { get; set; }
        public ESituacaoReuniaoParticipante SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool PodePresidirOuParticiparReuniao { get; protected set; }
        public Guid? AvatarArquivoID { get; set; }

        public List<VisualizarReuniaoItemViewModel> ItensVistas { get; set; } = new List<VisualizarReuniaoItemViewModel>();

        public bool FoiConvocado => ReuniaoConvocadoID.HasValue;
    }
}