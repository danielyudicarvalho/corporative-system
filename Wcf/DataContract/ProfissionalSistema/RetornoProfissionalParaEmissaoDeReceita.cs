namespace Wcf.DataContract.ProfissionalSistema
{
    using Architecture;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    [DataContract]
    public class RetornoProfissionalParaEmissaoDeReceita : RetornoBase
    {
        public RetornoProfissionalParaEmissaoDeReceita()
        {
            TitulosValidos = new List<RetornoProfissionalTituloParaEmissaoDeReceita>();
            EnderecosAtivos = new List<RetornoProfissionalEnderecoParaEmissaoDeReceita>();
            Telefones = new List<RetornoProfissionalTelefoneParaEmissaoDeReceita>();
        }

        [DataMember]
        public string Nome { get; set; }
        [DataMember]
        public string Cpf { get; set; }
        [DataMember]
        public string RG { get; set; }
        [DataMember]
        public string RGOrgaoExpeditor { get; set; }
        [DataMember]
        public string RGOrgaoExpeditorUF { get; set; }
        [DataMember]
        public string DataNascimento { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Nacionalidade { get; set; }
        [DataMember]
        public string RNP { get; set; }
        [DataMember]
        public bool HabilitadoEmissaoReceitaPorMandadoSeguranca { get; set; }
        [DataMember]
        public string UFCrea { get; set; }
        [DataMember]
        public string NumeroRegistro { get; set; }
        [DataMember]
        public string NumeroVisto { get; set; }
        [DataMember]
        public List<RetornoProfissionalTituloParaEmissaoDeReceita> TitulosValidos { get; set; }
        [DataMember]
        public List<RetornoProfissionalEnderecoParaEmissaoDeReceita> EnderecosAtivos { get; set; }
        [DataMember]
        public List<RetornoProfissionalTelefoneParaEmissaoDeReceita> Telefones { get; set; }
    }
}