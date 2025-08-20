namespace Wcf.DataContract.Autenticacao
{
    using Architecture;
    using System.Runtime.Serialization;

    public class RetornoUsuarioMobile : RetornoBase
    {
        [DataMember]
        public UsuarioMobile Usuario { get; set; }
    }
}