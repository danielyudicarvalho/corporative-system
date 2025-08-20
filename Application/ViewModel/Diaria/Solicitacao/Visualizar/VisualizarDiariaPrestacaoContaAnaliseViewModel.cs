namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarDiariaPrestacaoContaAnaliseViewModel
    {
        public int DiariaPrestacaoContaAnaliseID { get; set; }
        public int DiariaPrestacaoContaID { get; set; }
        public bool PossuiComprovanteDevolucaoValor { get; set; }
        public string Justificativa { get; set; }
        public string Observacao { get; set; }
        public ESituacaoDiariaPrestacaoContaAnalise SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }

        public List<VisualizarDiariaMotivoViewModel> Motivos { get; set; } = new List<VisualizarDiariaMotivoViewModel>();
    }
}