namespace Wcf.DataContract.Mobile.Poco
{
    using System.Runtime.Serialization;

    [DataContract]
    public class ProfissionalPoco
    {
        [DataMember(Name = "Nome")]
        public string Nome { get; set; }
        [DataMember(Name = "Cpf")]
        public string Cpf { get; set; }
        [DataMember(Name = "NumeroRegistro")]
        public string NumeroRegistro { get; set; }
        [DataMember(Name = "NumeroVisto")]
        public string NumeroVisto { get; set; }
        [DataMember(Name = "Id")]
        public string Id { get; set; }
    }
}
