namespace Application.ViewModel.Diaria.Cotacao
{
    using Domain.Logic.ConstantTypes;
    using Solicitacao.Visualizar;
    using System;

    public class VisualizarDiariaCotacaoPassagemViewModel
    {
        public int DiariaCotacaoPassagemID { get; set; }
        public DateTime DataPassagem { get; set; }
        public decimal ValorPassagem { get; set; }
        public string CodigoReserva { get; set; }
        public string Eticket { get; set; }
        public Guid? Passagem { get; set; }
        public ESituacaoDiariaCotacaoPassagem SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public VisualizarDiariaSolicitacaoRoteiroViewModel Roteiro { get; set; }
    }
}