namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System;
    public class VisualizarReuniaoVotacaoOpcaoViewModel
    {
        public int ReuniaoVotacaoOpcaoID { get; set; }
        public string Descricao { get; set; }
        public int? QtdVoto { get; set; }
        public EResultadoVotacao? ResultadoVotacaoValorID { get; set; }
        public ESituacaoReuniaoVotacaoOpcao SituacaoValorID { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}