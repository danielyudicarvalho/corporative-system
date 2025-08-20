namespace Application.ViewModel.Receituario.Visualizar
{
    public class VisualizarReceitaAgronomicaRecomendacaoTecnicaViewModel
    {
        public int ReceitaAgronomicaID { get; set; }
        public int RecomendacaoTecnicaID { get; set; }
        public string DiagnosticoDescricao { get; set; }
        public string ProdutoDescricao { get; set; }
        public string ClasseAgronomicaDescricao { get; set; }
        public string ClasseToxicologicaDescricao { get; set; }
        public string ModalidadeDescricao { get; set; }
        public decimal AreaTratar { get; set; }
        public short NumeroAplicacao { get; set; }
        public string EpocaAplicacao { get; set; }
        public decimal QuantidadeTotal { get; set; }
        public short IntervaloSeguranca { get; set; }
        public string Observacao { get; set; }
        public decimal Dose { get; set; }
        public decimal VolumeCalda { get; set; }
        public string NomePopularDiagnostico { get; set; }
        public string InstrucoesAplicacaoAerea { get; set; }
        public  string UnidadeMedidaDose { get; set; }
        public  string UnidadeMedidaVolumeCalda { get; set; }
        public  string UnidadeMedidaTotal { get; set; }

        //Não remover campos utlizidos pela IAGRO.
        public int? CodigoDiagnosticoIagroID { get; set; }
        public int? CodigoProdutoIagroID { get; set; }
        public int? CodigoClasseIagroID { get; set; }
        public int? CodigoClasseToxicologicaIagroID { get; set; }
        public int? ModalidadeAplicacaoID { get; set; }
        public int? DiagnosticoIDIAGRO { get; set; }
        public int? ProdutoIDIAGRO { get; set; }
        public int? ClasseAgronomicaIDIAGRO { get; set; }
        public int? ClasseToxicologicaIDIAGRO { get; set; }
        public int? ModalidadeIDIAGRO { get; set; }
        public int UnidadeMedidaDoseID { get; set; }
        public int UnidadeMedidaVolumeCaladaID { get; set; }
        public int? UnidadeMedidaTotalID { get; set; }

    }
}
