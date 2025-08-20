using Application.ViewModel.Base;

namespace Application.ViewModel.Receituario.Externa.Visualizar
{
    public class VisualizarReceitaAgroExternaRecomendacaoTecnicaViewModel : BaseViewModel
    {
        public int ReceitaAgroExternaRecomendacaoTecnicaID { get; set; }
        public int ReceitaAgroExternaID { get; set; }
        public int DiagnosticoIDIAGRO { get; set; }
        public string NomePopularDiagnostico { get; set; }
        public int ProdutoIDIAGRO { get; set; }
        public decimal AreaTratar { get; set; }
        public decimal Dose { get; set; }
        public int UnidadeMedidaDoseID { get; set; }
        public short IntervaloSeguranca { get; set; }
        public decimal QuantidadeTotal { get; set; }
        public int UnidadeMedidaTotalID { get; set; }
        public decimal VolumeCalda { get; set; }
        public int UnidadeMedidaVolumeCaldaID { get; set; }
        public int ModalidadeIDIAGRO { get; set; }
        public short NumeroAplicacao { get; set; }
        public string EpocaAplicacao { get; set; }
        public string Observacao { get; set; }
        public int ClasseAgronomicaIDIAGRO { get; set; }
        public string InstrucoesAplicacaoAerea { get; set; }
        public string DiagnosticoDescricao { get; set; }
        public string ProdutoDescricao { get; set; }
        public string ClasseAgronomicaDescricao { get; set; }
        public string ClasseToxicologicaDescricao { get; set; }
        public int? ClasseToxicologicaIDIAGRO { get; set; }
        public string ModalidadeDescricao { get; set; }
        public int NumeroRecomendacao { get; set; }
    }
}