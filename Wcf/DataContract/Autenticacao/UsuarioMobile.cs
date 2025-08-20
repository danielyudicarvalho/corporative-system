namespace Wcf.DataContract.Autenticacao
{
    using System.Runtime.Serialization;

    [DataContract]
    public class UsuarioMobile
    {
        [DataMember]
        public string SysKey { get; set; }

        [DataMember]
        public int UsuarioID { get; set; }

        [DataMember]
        public int PessoaID { get; set; }

        [DataMember]
        public string Cpf { get; set; }

        [DataMember]
        public string Nome { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string Senha { get; set; }

        [DataMember]
        public string Img { get; set; }
    }
}