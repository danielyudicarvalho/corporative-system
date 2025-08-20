namespace Application.ViewModel.Receituario.Credencimamento.Manutencao
{
    using Domain.Logic.ConstantTypes;

    public class ResultadoConsultaReceitaAgroCredenciamentoViewModel
    {
        public int ReceitaAgroCredenciamentoID { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public ESituacaoReceitaAgroCredenciamento SituacaoValorID { get; set; }
        public bool PodeSerCancelado { get; set; }
        public bool PodeSerAtivado { get; set; }
    }
}