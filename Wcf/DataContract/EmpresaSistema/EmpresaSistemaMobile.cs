namespace Wcf.DataContract.EmpresaSistema
{
    using System.Runtime.Serialization;

    [DataContract]
    public class EmpresaSistemaMobile
    {
        [DataMember]
        public int PessoaID { get; set; }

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
        public int? TipoEmpresaSistemaValorID { get; set; }

        [DataMember]
        public string DataValidadeVisto { get; set; }

        [DataMember]
        public int? UFRegistroOrigemID { get; set; }

        [DataMember]
        public int? UfRegistroID { get; set; }
    }
}