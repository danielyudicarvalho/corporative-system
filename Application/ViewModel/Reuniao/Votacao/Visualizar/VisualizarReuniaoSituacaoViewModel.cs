namespace Application.ViewModel.Reuniao.Votacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class VisualizarReuniaoSituacaoViewModel
    {
        public int ReuniaoSituacaoID { get; set; }
        public int ReuniaoID { get; set; }
        public ESituacaoReuniao SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}