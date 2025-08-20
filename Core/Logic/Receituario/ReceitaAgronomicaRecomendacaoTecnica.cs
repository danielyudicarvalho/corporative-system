namespace Core.Logic.Receituario
{
    public class ReceitaAgronomicaRecomendacaoTecnica
    {
        public int RecomendacaoTecnicaID { get; set; }
        public int ReceitaAgronomicaID { get; set; }

        public int?CodigoDiagnosticoIagroID { get; set; }
        public int? CodigoProdutoIagroID { get; set; }        
        public int? CodigoClasseIagroID { get; set; }
        public int? CodigoClasseToxicologicaIagroID { get; set; }
        public int? ModalidadeAplicacaoID { get; set; }

        public int? DiagnosticoIDIAGRO { get; set; }
        public string DiagnosticoDescricao { get; set; }
        public int? ProdutoIDIAGRO { get; set; }
        public string ProdutoDescricao { get; set; }
        public int? ClasseAgronomicaIDIAGRO { get; set; }
        public string ClasseAgronomicaDescricao { get; set; }
        public int? ClasseToxicologicaIDIAGRO { get; set; }
        public string ClasseToxicologicaDescricao { get; set; }
        public int? ModalidadeIDIAGRO { get; set; }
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

        public int UnidadeMedidaDoseID { get; set; }
        public int UnidadeMedidaVolumeCaladaID { get; set; }
        public int? UnidadeMedidaTotalID { get; set; }

        public virtual Diagnostico Diagnostico { get; set; }
        public virtual UnidadeMedidaAgrotoxico UnidadeMedidaDose { get; set; }
        public virtual UnidadeMedidaAgrotoxico UnidadeMedidaVolumeCalda { get; set; }
        public virtual UnidadeMedidaAgrotoxico UnidadeMedidaTotal { get; set; }

        public virtual ClasseAgronomica ClasseAgronomica { get; set; }
        public virtual ClasseToxicologica ClasseToxicologica { get; set; }
        public virtual ModalidadeAplicacao ModalidadeAplicacao { get; set; }
        public virtual ProdutoComercial ProdutoComercial { get; set; }
        public virtual ReceitaAgronomica ReceitaAgronomica { get; set; }
    }
}
