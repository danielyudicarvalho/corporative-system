namespace Wcf.DataContract.Mobile.Poco
{
    using System;
    using System.Runtime.Serialization;

    [Serializable, DataContract]
    public class PessoaPoco
    {
        [DataMember(Name = "Nome")]
        public string Nome { get; set; }
        [DataMember(Name = "CpfCnpj")]
        public string CpfCnpj { get; set; }
        [DataMember(Name = "PessoaID")]
        public int PessoaID { get; set; }
    }
}
