namespace Domain.Logic.Entities.Atendimento.Certidao.PJ
{
    using Architecture;
    using Entities.Cadastro.PJ.Empresa;
    using System;

    public class CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa : BaseEntity, IEquatable<CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa>
    {
        public CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa()
        {
        }

        public CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa(QuadroTecnico quadroTecnico)
        {
            Cnpj = quadroTecnico.EmpresaSistema.CpfCnpj;
            RazaoSocial = quadroTecnico.EmpresaSistema.RazaoSocial;
            QuadroTecnicoID = quadroTecnico.QuadroTecnicoID;
            QuadroTecnico = quadroTecnico;
        }

        public int CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresaID { get; set; }
        public int CertidaoPessoaJuridicaResponsavelTecnicoID { get; set; }
        public int QuadroTecnicoID { get; set; }
        public string Cnpj { get; set; }
        public string RazaoSocial { get; set; }

        public virtual QuadroTecnico QuadroTecnico { get; set; }
        public virtual CertidaoPessoaJuridicaResponsavelTecnico CertidaoResponsavelTecnico { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Cnpj))
                AdicionarQuebraDeRegra("Informe o Cnpj!");

            if (string.IsNullOrEmpty(RazaoSocial))
                AdicionarQuebraDeRegra("Informe a Razão Social!");

            if (QuadroTecnicoID <= 0)
                AdicionarQuebraDeRegra("Informe o Quadro técnico!");

            return EhValido;
        }

        public override bool Equals(object certidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa)
        {
            return Equals(certidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa as CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa);
        }

        public bool Equals(CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa certidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa)
        {
            return certidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa != null 
                && QuadroTecnicoID == certidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa.QuadroTecnicoID 
                && Cnpj == certidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa.Cnpj 
                && RazaoSocial == certidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa.RazaoSocial;
        }
    }
}