namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarDiariaDevolucaoValorViewModel
    {
        public int DiariaDevolucaoValorID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public decimal Valor { get; set; }
        public string MotivoDevolucao { get; set; }
        public string Justificativa { get; set; }
        public DateTime PrazoDevolucao { get; set; }
        public ESituacaoDiariaDevolucaoValor SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public List<VisualizarDiariaDevolucaoValorItemViewModel> Itens { get; set; } = new List<VisualizarDiariaDevolucaoValorItemViewModel>();
    }
}