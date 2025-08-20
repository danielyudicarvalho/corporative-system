namespace Wcf.DataContract.ProfissionalSistema
{
    using System.Runtime.Serialization;

    [DataContract]
    public class RetornoProfissionalTituloParaEmissaoDeReceita
    {
        [DataMember]
        public long CodigoConfea { get; set; }
        [DataMember]
        public string DescricaoTitulo { get; set; }
        [DataMember]
        public string ProvisorioOuDefinitivo { get; set; }
        [DataMember]
        public string DataValidadeProvisorio { get; set; }
        [DataMember]
        public bool HabilitadoParaEmissaoReceituario { get; set; }
    }
}