namespace Application.ViewModel.Reuniao.Incubencia.Decisao
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    public class VisualizarDecisaoReuniaoViewModel
    {
        public int ReuniaoDecisaoItemID { get; set; }
        public int ReuniaoVotacaoItemID { get; set; }
        public int Numero { get; set; }
        public int Exercicio { get; set; }
        public string Texto { get; set; }
        public int ReuniaoVotacaoParticipanteAssinadorID { get; set; }
        public ESituacaoDecisaoReuniao SituacaoDecisaoValorID { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeValorID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Resumo { get; set; }
        public bool Selecionado { get; set; }
    }
}
