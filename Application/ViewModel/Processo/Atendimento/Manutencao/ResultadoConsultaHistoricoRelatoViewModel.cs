namespace Application.ViewModel.Processo.Atendimento.Manutencao
{
    using Domain.Logic.ConstantTypes;

    public class ResultadoConsultaHistoricoRelatoViewModel
    {
        public int HistoricoRelatoID { get; set; }
        public ESituacaoHistoricoRelato SituacaoValorID { get; set; }
        public int? RelatorPessoaID { get; set; }

        public string ConselheiroAutorizador { get; set; }

    }
}