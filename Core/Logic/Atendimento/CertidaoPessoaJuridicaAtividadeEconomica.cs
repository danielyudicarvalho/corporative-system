using Core.Logic.Cadastro;

namespace Core.Logic.Atendimento
{
    public class CertidaoPessoaJuridicaAtividadeEconomica
    {
        public int AtividadeEconomicaID { get; set; }
        public int CertidaoPessoaJuridicaID { get; set; }
        public int CnaeID { get; set; }
        public bool AtividadePrimaria { get; set; }

        public virtual Cnae Cnae { get; set; }
        public virtual CertidaoPessoaJuridica CertidaoPessoaJuridica { get; set; }
        
    }
}
