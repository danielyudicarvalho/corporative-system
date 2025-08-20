namespace Core.Logic.Cadastro
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Fiscalizacao;

    public class Endereco : Auditor
    {
        public Endereco() {}

        public Endereco(EnderecoFiscalizacao enderecoFiscalizacao)
        {
            Cep = enderecoFiscalizacao.Cep;
            Complemento = enderecoFiscalizacao.Complemento;
            Numero = enderecoFiscalizacao.Numero;
            Bairro = enderecoFiscalizacao.Bairro;
            Logradouro = enderecoFiscalizacao.Logradouro;
            MunicipioID = enderecoFiscalizacao.MunicipioID ?? 0;
        }

        public int EnderecoID { get; set; }
        public ETipoEndereco TipoEnderecoValorID { get; set; }
        public int? PessoaID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public int? PaisID { get; set; }
        public string Bairro { get; set; }
        public int MunicipioID { get; set; }
        public string Complemento { get; set; }
        public ESituacao SituacaoValorID { get; set; }

        public virtual Municipio Municipio { get; set; }
        public virtual Pessoa Pessoa { get; set; }        
        public virtual Pais Pais { get; set; }

        public override string ToString()
        {
            return Logradouro + ", " + Numero + " " + Bairro +" "+ Municipio?.Nome + " - " + Municipio?.UnidadeFederativa?.UF;
        }
    }
}