namespace Application.ViewModel.Receituario.Externa
{
    using System.Runtime.Serialization;

    [DataContract]
    public class ReceitaAgroExternaRecomendacaoTecnicaRecebimentoViewModel
    {
        [DataMember]
        public int DiagnosticoIDIAGRO { get; set; }

        [DataMember]
        public string NomePopularDiagnostico { get; set; }

        [DataMember]
        public int ProdutoIDIAGRO { get; set; }

        [DataMember]
        public decimal AreaTratar { get; set; }

        [DataMember]
        public decimal Dose { get; set; }

        [DataMember]
        public int UnidadeMedidaDoseID { get; set; }

        [DataMember]
        public short IntervaloSeguranca { get; set; }

        [DataMember]
        public decimal QuantidadeTotal { get; set; }

        [DataMember]
        public int UnidadeMedidaTotalID { get; set; }

        [DataMember]
        public decimal VolumeCalda { get; set; }

        [DataMember]
        public int UnidadeMedidaVolumeCaldaID { get; set; }

        [DataMember]
        public int ModalidadeIDIAGRO { get; set; }

        [DataMember]
        public short NumeroAplicacao { get; set; }

        [DataMember]
        public string EpocaAplicacao { get; set; }

        [DataMember]
        public string Observacao { get; set; }

        [DataMember]
        public int ClasseAgronomicaIDIAGRO { get; set; }

        [DataMember]
        public string InstrucoesAplicacaoAerea { get; set; }
    }
}