namespace Domain.Logic.Entities.Atendimento.Certidao.PJ
{
    using Architecture;
    using Cadastro;
    using Cadastro.PJ;
    using System;

    public class CertidaoPessoaJuridicaAtividadeEconomica : BaseEntity, IEquatable<CertidaoPessoaJuridicaAtividadeEconomica>
    {
        public CertidaoPessoaJuridicaAtividadeEconomica() { }

        public CertidaoPessoaJuridicaAtividadeEconomica(AtividadeEconomicaPessoaJuridica atividadeEconomica)
        {
            CnaeID = atividadeEconomica.CnaeID;
            AtividadePrimaria = atividadeEconomica.AtividadePrimaria;
        }

        public int AtividadeEconomicaID { get; set; }
        public int CertidaoPessoaJuridicaID { get; set; }
        public int CnaeID { get; set; }
        public bool AtividadePrimaria { get; set; }

        public virtual Cnae Cnae { get; set; }
        public virtual CertidaoPessoaJuridica CertidaoPessoaJuridica { get; set; }

        public override bool EstadoValido()
        {
            if (CnaeID <= 0)
                AdicionarQuebraDeRegra("Informe o CNAE!");

            return EhValido;
        }

        public override bool Equals(object certidaoPessoaJuridicaAtividadeEconomica)
        {
            return Equals(certidaoPessoaJuridicaAtividadeEconomica as CertidaoPessoaJuridicaAtividadeEconomica);
        }

        public bool Equals(CertidaoPessoaJuridicaAtividadeEconomica certidaoPessoaJuridicaAtividadeEconomica)
        {
            return certidaoPessoaJuridicaAtividadeEconomica != null 
                && CnaeID == certidaoPessoaJuridicaAtividadeEconomica.CnaeID 
                && AtividadePrimaria == certidaoPessoaJuridicaAtividadeEconomica.AtividadePrimaria;
        }
    }
}