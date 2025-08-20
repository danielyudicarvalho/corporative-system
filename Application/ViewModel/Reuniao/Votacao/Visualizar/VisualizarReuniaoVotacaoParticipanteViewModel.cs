namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    public class VisualizarReuniaoVotacaoParticipanteViewModel
    {
        public int ReuniaoVotacaoParticipanteID { get; set; }
        public int ReuniaoVotacaoID { get; set; }
        public int ReuniaoParticipanteID { get; set; }
        public EAcaoParticipanteReuniao AcaoValorID { get; set; }
        public DateTime? DataVoto { get; set; }
        public ETipoOpcaoVotoReuniao? VotoValorID { get; set; }
        public int? ReuniaoVotacaoOpcaoID { get; set; }
        public string OpcaoVoto { get; set; }
        public ESituacaoReuniaoVotacaoParticipante SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public Guid? AvatarArquivoID { get; set; }


        public string Voto => VotoValorID.HasValue ? VotoValorID.Descricao() : OpcaoVoto;

        public VisualizarReuniaoParticipanteViewModel Participante { get; set; }
    }
}