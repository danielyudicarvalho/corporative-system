using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Cadastro
{
    using ConstantTypes;

    public class Telefone
    {
        public int TelefoneID { get; set; }
        public int? PessoaID { get; set; }
        public ETipoTelefone TipoTelefoneValorID { get; set; }
        public string DDD { get; set; }
        public string Numero { get; set; }
        public EOperadora? OperadoraValorID { get; set; }
        public string Contato { get; set; }
        public virtual Pessoa Pessoa { get; set; }


        public Telefone Clone()
        {
            return new Telefone
            {
                PessoaID = PessoaID,
                TipoTelefoneValorID = TipoTelefoneValorID,
                DDD = DDD,
                Numero = Numero,
                OperadoraValorID = OperadoraValorID,
                Contato = Contato
            };
        }
    }
}
