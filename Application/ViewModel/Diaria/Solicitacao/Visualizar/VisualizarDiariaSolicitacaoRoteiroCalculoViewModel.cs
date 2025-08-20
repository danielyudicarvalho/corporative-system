namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;

    public class VisualizarDiariaSolicitacaoRoteiroCalculoViewModel
    {
        public int DiariaSolicitacaoRoteiroCalculoID { get; set; }
        public int DiariaSolicitacaoRoteiroID { get; set; }
        public int DiariaEspeciePagamentoID { get; set; }
        public EEspeciePagamento EspeciePagamentoValorID { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Quantidade { get; set; }
        public bool MeiaDiaria { get; set; }
        public ESituacaoDiariaSolicitacaoRoteiroCalculo SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string EspeciePagamento { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}