namespace Wcf.DataContract.Mobile
{
    using System.Runtime.Serialization;
    using Architecture;
    using System;

    [Serializable, DataContract]
    public class Login : RetornoBase
    {
        [DataMember(Name = "Usuario")]
        public string Usuario { get; set; }
        [DataMember(Name = "Senha")]
        public string Senha { get; set; }
        [DataMember(Name = "Nome")]
        public string Nome { get; set; }
        [DataMember(Name = "PessoaID")]
        public int PessoaID { get; set; }
        [DataMember(Name = "ChaveAcesso")]
        public string ChaveAcesso { get; set; }
    }
}
