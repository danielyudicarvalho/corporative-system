namespace Wcf.DataContract.ReceituarioService
{
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class ConsultaReceita : RetornoBase
    {
        [Serializable]
        public struct RecomendacaoTecnica
        {
            public string Diagnostico { get; set; }
            public int? DiagnosticoIDIAGRO { get; set; }
            public string Classe { get; set; }
            public string Produto { get; set; }
            public int? ProdutoIDIAGRO { get; set; }
            public string ModalidadeAplicacao { get; set; }
            public int? ModalidadeIDIAGRO { get; set; }
            public string ClasseToxicologica { get; set; }
            public int? ClasseToxicologicaIDIAGRO { get; set; }
            public decimal AreaTratar { get; set; }
            public short NumeroAplicacao { get; set; }
            public string EpocaAplicacao { get; set; }
            public decimal QuantidadeTotal { get; set; }
            public short IntervaloSeguranca { get; set; }
            public string Observacao { get; set; }
            public string UnidadeDose { get; set; }
            public decimal Dose { get; set; }
            public string UnidadeVolumeCalda { get; set; }
            public decimal VolumeCalda { get; set; }
        }

        [DataMember]
        public DateTime DataEmissao { get; set; }

        [DataMember]
        public string NumeroReceita { get; set; }

        [DataMember]
        public string NomeProfissional { get; set; }

        [DataMember]
        public string CpfProfissional { get; set; }

        [DataMember]
        public string UFRegistro { get; set; }

        [DataMember]
        public string NumeroRegistro { get; set; }

        [DataMember]
        public string NumeroVisto { get; set; }

        [DataMember]
        public string TituloProfissional { get; set; }

        [DataMember]
        public string Produtor { get; set; }

        [DataMember]
        public string CpfCnpjProdutor { get; set; }

        [DataMember]
        public string InscricaoEstadual { get; set; }

        [DataMember]
        public string Propriedade { get; set; }

        [DataMember]
        public string Localizacao { get; set; }

        [DataMember]
        public string Municipio { get; set; }

        [DataMember]
        public string Cultura { get; set; }

        [DataMember]
        public int? CulturaIDIAGRO { get; set; }

        [DataMember]
        public string LocalDescarte { get; set; }

        [DataMember]
        public string LogradouroProfissional { get; set; }

        [DataMember]
        public string NumeroEnderecoProfissional { get; set; }

        [DataMember]
        public string CepProfissional { get; set; }

        [DataMember]
        public string BairroProfissional { get; set; }

        [DataMember]
        public string MunicipioProfissional { get; set; }

        [DataMember]
        public string NumeroArt { get; set; }

        [DataMember]
        public List<RecomendacaoTecnica> RecomendacoesTecnicas { get; set; } = new List<RecomendacaoTecnica>();
    }
}