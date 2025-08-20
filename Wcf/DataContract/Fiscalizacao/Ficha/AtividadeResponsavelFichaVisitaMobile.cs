namespace Wcf.DataContract.Fiscalizacao.Ficha
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class AtividadeResponsavelFichaVisitaMobile
    {
        [DataMember]
        public int ResponsavelFichaVisitaID { get; set; }

        [DataMember]
        public int? AtividadeFiscalizadaID { get; set; }

        [DataMember]
        public string DescricaoAtividadeFiscalizada { get; set; }

        [DataMember]
        public ETipoExecucao? TipoExecucaoValorID { get; set; }

        [DataMember]
        public int? FaseExecucaoFiscalizacaoID { get; set; }

        [DataMember]
        public string DescricaoFaseExecucaoFiscalizacao { get; set; }

        [DataMember]
        public double? Area { get; set; }

        [DataMember]
        public int? UnidadeMedidaAreaID { get; set; }

        [DataMember]
        public int? NumeroPavimentos { get; set; }

        [DataMember]
        public EModalidadeCurso? ModalidadeValorID { get; set; }

        [DataMember]
        public List<IrregularidadeAtividadeResponsavelFichaVisitaMobile> IrregularidadesFiscalizadas { get; set; } = new List<IrregularidadeAtividadeResponsavelFichaVisitaMobile>();

        [DataMember]
        public List<ArtRrtAtividadeResponsavelFichaVisitaMobile> ArtsRrtsAtividadeResponsavelFichaVisita { get; set; } = new List<ArtRrtAtividadeResponsavelFichaVisitaMobile>();

        [DataMember]
        public List<ModalidadeAtividadeResponsavelFichaVisitaMobile> AreasModalidade { get; set; } = new List<ModalidadeAtividadeResponsavelFichaVisitaMobile>();
    }
}