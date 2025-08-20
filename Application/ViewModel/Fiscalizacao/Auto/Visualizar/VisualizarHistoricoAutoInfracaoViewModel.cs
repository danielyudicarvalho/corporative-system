namespace Application.ViewModel.Fiscalizacao.Auto.Visualizar
{
    using System;
    using Endereco;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    public class VisualizarHistoricoAutoInfracaoViewModel
    {
        public int HistoricoAutoInfracaoID { get; set; }
        public DateTime DataHistorico { get; set; }
        public int AutoInfracaoID { get; set; }
        public ESituacaoAutoInfracao? SituacaoValorID { get; set; }
        public int? EnderecoAutuadoFiscalizacaoID { get; set; }
        public EAcaoAutoInfracao AcaoHistoricoValorID { get; set; }
        public int UsuarioHistoricoID { get; set; }
        public int? AreaModalidadeID { get; set; }
        public int? AutoSubstitutoID { get; set; }
        public int? AutoSubstituidoID { get; set; }
        public int? DefesaAutoInfracaoID { get; set; }
        public string MotivoFiscalizacao { get; set; }
        public string JustificativaArquivamento { get; set; }
        public string NossoNumeroImpressao { get; set; }
        public ESituacaoBoleto? SituacaoBletoValorID  { get; set; }
        public VisualizarEnderecoFiscalizacaoViewModel EnderecoAutuado { get; set; }
        public string Usuario { get; set; }
        public string  AreaModalidade { get; set; }
        public bool AcaoPodeSerDetalhada { get; set; }
    }
}
