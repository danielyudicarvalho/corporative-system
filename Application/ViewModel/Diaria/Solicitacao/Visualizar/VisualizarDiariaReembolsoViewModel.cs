namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarDiariaReembolsoViewModel
    {
        public int DiariaReembolsoID { get; set; }
        public Guid Id { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public decimal Valor { get; set; }
        public string Justificativa { get; set; }
        public Guid SumarioAnexoArquivoID { get; set; }
        public ESituacaoDiariaReembolsoAnalise? SituacaoAnaliseValorID { get; set; }
        public string JustificativaAnalise { get; set; }
        public string UsuarioAnalise { get; set; }
        public DateTime? DataAnalise { get; set; }
        public string JustificativaIndeferimento { get; set; }
        public ESituacaoDiariaReembolsoAutorizacao? SituacaoAutorizacaoValorID { get; set; }
        public string MotivoIndeferimento { get; set; }
        public DateTime? DataAutorizacao { get; set; }
        public string UsuarioAutorizador { get; set; }
        public Guid? SumarioAnexoPagamentoArquivoID { get; set; }
        public string UsuarioInformouPagamento { get; set; }
        public DateTime? DataInformouPagamento { get; set; }
        public ESituacaoDiariaReembolso SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool PodeAnalisar { get; protected set; }
        public bool PodeInformarPagamento { get; protected set; }

        public IList<VisualizarDiariaReembolsoHistoricoViewModel> Historicos { get; set; } = new List<VisualizarDiariaReembolsoHistoricoViewModel>();
        public IList<VisualizarDiariaMotivoViewModel> MotivosRejeicao { get; set; } = new List<VisualizarDiariaMotivoViewModel>();
    }
}