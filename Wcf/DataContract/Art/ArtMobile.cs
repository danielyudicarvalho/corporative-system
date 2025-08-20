namespace Wcf.DataContract.Art
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Wcf.DataContract.Architecture;

    [DataContract]
    public class ArtMobile : RetornoBase
    {
        public ArtMobile()
        {
            Contratantes = new List<ContratanteMobile>();
        }

        [DataMember]
        public int ArtID { get; set; }
        [DataMember]
        public int ProfissionalID { get; set; }
        [DataMember]
        public string CpfProfissional { get; set; }
        [DataMember]
        public string NomeProfissional { get; set; }
        [DataMember]
        public string NumeroRegistroProfissional { get; set; }
        [DataMember]
        public string NumeroVistoProfissional { get; set; }
        [DataMember]
        public EUF? UfRegistroID { get; set; }
        [DataMember]
        public int TipoArtValorID { get; set; }
        [DataMember]
        public string Numero { get; set; }
        [DataMember]
        public int? EmpresaContratadaID { get; set; }
        [DataMember]
        public string NomeContratada { get; set; }
        [DataMember]
        public string CnpjContratada { get; set; }
        [DataMember]
        public string DataConclusao { get; set; }
        [DataMember]
        public string Atividades { get; set; }
        [DataMember]
        public List<ContratanteMobile> Contratantes { get; set; } = new List<ContratanteMobile>();
    }
}