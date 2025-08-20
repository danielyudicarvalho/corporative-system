namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    public class VisualizarDividaAtivaNotificacaoInscricaoViewModel
    {
        public int? ProcessoAdmPostagemID { get; set; }
        public  string Numero { get; set; }
        public DateTime DataEmissao { get; set; }
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }
        public string NumeroAR { get; set; }
        public DateTime? DataRecebimentoAR { get; set; }
        public DateTime? DataPostagemAR { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        
    }
}
