using System;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Tarefa.Apontamento
{
    using static System.DateTime;

    public class ResultadoPesquisaApontamentoViewModel
    {
        public int ApontamentoID { get; set; }
        public int TarefaID { get; set; }
        public string TarefaAreaOrigem { get; set; }
        public string TarefaServico { get; set; }
        public bool TarefaPossuiAnexo { get; set; }
        public DateTime TarefaDataPrevisaoAtendimento { get; set; }
        public string Servico { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacao SituacaoValorAcaoID { get; set; }
        public TimeSpan TempoDecorrido { get; set; }
        public bool PodeInteragir { get; internal set; }

        public string ObterCorLinhaTabela()
        {
            return TarefaDataPrevisaoAtendimento < Now ? "danger" : TarefaDataPrevisaoAtendimento.Date == Today ? "warning" : string.Empty;
        }

        public string TempoDecorridoFormatado()
        {
            return $"{TempoDecorrido.Hours.ToString().PadLeft(2, '0')}:{TempoDecorrido.Minutes.ToString().PadLeft(2, '0')}";
        }
    }
}