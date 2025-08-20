using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Atendimento
{
    using ConstantTypes;

    public class CertidaoPessoaJuridicaComponenteEmpresa
    {
        public int ComponenteID { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public string Formacao { get; set; }
        public EQualificacaoPJ? QualificaoPJID { get; set; }
        public long QuantidadeCotas { get; set; }
        public int CertidaoPessoaJuridicaID { get; set; }

        public virtual CertidaoPessoaJuridica CertidaoPessoaJuridica { get; set; }
    }
}
