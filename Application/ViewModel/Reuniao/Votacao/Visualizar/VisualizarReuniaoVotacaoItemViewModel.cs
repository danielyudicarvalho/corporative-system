namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarReuniaoVotacaoItemViewModel
    {
        public int ReuniaoVotacaoItemID { get; set; }
        public int ReuniaoVotacaoID { get; set; }
        public int ReuniaoItemID { get; set; }
        public ESituacaoReuniaoVotacaoItem SituacaoValorID { get; set; }
        public string TextoDecisao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public  VisualizarReuniaoItemViewModel Item { get; set; }
        public  string UsuarioCadastro { get; set; }
        public  string UsuarioAtualizacao { get; set; }
    }
}
