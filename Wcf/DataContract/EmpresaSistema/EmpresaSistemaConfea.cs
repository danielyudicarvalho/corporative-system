namespace Wcf.DataContract.EmpresaSistema
{
    using System.Runtime.Serialization;

    [DataContract]
    public class EmpresaSistemaConfea
    {

        [DataMember]
        public string NumeroRegistro { get; set; }

        [DataMember]
        public string NumeroVisto { get; set; }

        [DataMember]
        public string Cnpj { get; set; }

        [DataMember]
        public string Nome { get; set; }

        [DataMember]
        public string RazaoSocial { get; set; }

        [DataMember]
        public string DataValidadeVisto { get; set; }

        [DataMember]
        public string UfRegistro { get; set; }

        //[DataMember]
        //public string SituacaoAnuidade { get; set; }

        [DataMember]
        public string TipoRegistro { get; set; }


    }
}